using System;
using System.Runtime.InteropServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Sprites;

/// <summary>
/// Mobile-optimized bullet-hell enemy projectile system:
/// - 16-byte packed GPU ring buffer (1 uint4 vector load: float2 origin + half2 vel + signed float spawnTime)
///   -> 65,536 bullets fit in exactly 1.0 MB VRAM (friendly to low-end Mali / Adreno L2 cache & LPDDR4)
/// - True Structure-of-Arrays (SoA) CPU layout for SIMD auto-vectorization (ARM NEON / x86 AVX2)
/// - Read-only hot path in Burst job for live bullets (zero dirty cache lines)
/// - Zero per-frame GPU upload (only newly spawned slots & rare player hits are uploaded)
/// - Single draw call via Graphics.RenderPrimitives + SV_VertexID (tight 18-vert octagon cuts 17.2% overdraw!)
/// - Zero fragment discard/clip (TBDR-friendly on Mali / PowerVR / Adreno) + half4 precision
/// - Automatic OpenGL ES 3.0 fallback (RGBAFloat + RGBAHalf data textures)
/// - Batch Spawn API (BeginBatch / AddToBatch) for zero-overhead volley emission
/// - Sprite-driven visuals (sheets, SpriteAtlas & rotated packing supported)
/// </summary>
public class EnemyBulletSystem : MonoBehaviour
{
    [StructLayout(LayoutKind.Sequential)]
    public struct BulletGpuData
    {
        public float originX;
        public float originY;
        public uint packedVel;       // half2 (f32tof16(vx) | (f32tof16(vy) << 16))
        public float signedSpawnTime; // >= 0 alive, < 0 killed/dead
    }

    private struct HitEvent
    {
        public int slot;
        public int damage;
    }

    public const int Capacity = 65536; // Power of two
    private const int RingMask = Capacity - 1;
    private const int DataTexWidth = 256;
    private const int DataTexHeight = Capacity / DataTexWidth; // 256 -> 65,536 texels
    private const int StrideBytes = 16; // 1 * uint4
    private const int JobBatchSize = 512;
    private const int ThreadCounterStride = 16; // 64-byte cache line padding per worker thread
    private const float DefaultMaxLifetime = 16f;
    private const float CullMargin = 2.5f;
    private const string ShaderName = "Hidden/FranticBulletInstanced";

    private static readonly int BulletsId = Shader.PropertyToID("_Bullets");
    private static readonly int DataTexAId = Shader.PropertyToID("_DataTexA");
    private static readonly int DataTexBId = Shader.PropertyToID("_DataTexB");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int SimTimeId = Shader.PropertyToID("_SimTime");
    private static readonly int MaxLifetimeId = Shader.PropertyToID("_MaxLifetime");
    private static readonly int RenderZId = Shader.PropertyToID("_RenderZ");
    private static readonly int BulletScaleId = Shader.PropertyToID("_BulletScale");
    private static readonly int RingTailId = Shader.PropertyToID("_RingTail");
    private static readonly int RingMaskId = Shader.PropertyToID("_RingMask");
    private static readonly int UseOctagonId = Shader.PropertyToID("_UseOctagon");
    private static readonly int RingTailFId = Shader.PropertyToID("_RingTailF");
    private static readonly int RingCapacityFId = Shader.PropertyToID("_RingCapacityF");
    private static readonly int UseOctagonFId = Shader.PropertyToID("_UseOctagonF");
    private static readonly int QuadBoundsId = Shader.PropertyToID("_QuadBounds");
    private static readonly int SpriteUV01Id = Shader.PropertyToID("_SpriteUV01");
    private static readonly int SpriteUV23Id = Shader.PropertyToID("_SpriteUV23");

    [Header("Bullet Visual (optional override; otherwise reads Enemy Ball prefab)")]
    [SerializeField] private Sprite bulletSprite;
    [SerializeField] private Color bulletColor = Color.white;
    [SerializeField] private float visualScale = 1f;
    [SerializeField] private bool matchSpriteWorldSize = true;
    [SerializeField] private bool useTightOctagon = true;
    [SerializeField] private float renderZ = -0.1f;

    [Header("Simulation")]
    [SerializeField] private float maxBulletLifetime = DefaultMaxLifetime;
    [SerializeField] private float sharedHitRadius = 0.33f;
    [SerializeField] private int sharedDamage = 1;

    private static EnemyBulletSystem instance;

    // True SoA CPU ring buffer (contiguous float arrays -> ARM NEON / x86 AVX2 SIMD friendly)
    private static NativeArray<float> originX;
    private static NativeArray<float> originY;
    private static NativeArray<float> velX;
    private static NativeArray<float> velY;
    private static NativeArray<float> signedSpawnTime; // >= 0 alive, < 0 dead/culled
    private static NativeArray<int> cpuDamages;

    // Compact 16-byte GPU mirror (only written on spawn & rare player hit!)
    private static NativeArray<BulletGpuData> gpuBullets;
    private static NativeQueue<HitEvent> hitQueue;
    private static NativeArray<int> perThreadCulled;
    private static int threadSlotCount;
    private static bool nativeAllocated;

    // Ring indices (monotonic ulongs, masked only when indexing Capacity)
    private static ulong head;
    private static ulong tail;
    private static ulong lastUploadedHead;
    private static int aliveCount;
    private static float simTime;
    private static float prevSimTime;
    private static int lastClockFrame = -1;

    // Shared bullet config (all enemy bullets are identical!)
    private static float activeHitRadius = 0.33f;
    private static int activeDamage = 1;
    private static float activeMaxLifetime = DefaultMaxLifetime;
    private static float activeVisualScale = 1f;
    private static bool activeUseOctagon = true;

    // GPU rendering resources
    private static GraphicsBuffer gpuBulletBuffer;
    private static Texture2D dataTexA; // RGBAFloat: originX, originY, signedSpawnTime, 0
    private static Texture2D dataTexB; // RGBAHalf:  velX, velY, 0, 0
    private static NativeArray<Color> dataTexPixelsA;
    private static NativeArray<ushort> dataTexPixelsB; // 4 * fp16 per texel
    private static bool dataTexDirty;
    private static bool useStructuredBuffer;
    private static bool renderReady;
    private static Material bulletMaterial;
    private static Texture2D fallbackProceduralTex;
    private static RenderParams renderParams;

    // Sprite visual state
    private static Sprite activeSprite;
    private static Sprite prefabSprite;
    private static Color prefabColor = Color.white;
    private static float prefabScale = 1f;
    private static bool visualDirty = true;
    private static Vector4 quadBounds = new Vector4(-0.5f, -0.5f, 0.5f, 0.5f);
    private static Vector4 spriteUV01 = new Vector4(0f, 0f, 1f, 1f);
    private static Vector4 spriteUV23 = new Vector4(1f, 0f, 0f, 1f);
    private static float spriteReferenceSize = 1f;

    // Cached scene references
    private static Camera cachedCamera;
    private static Collider2D cachedPlayerCollider;
    private static PlayerHealth cachedPlayerHealth;
    private static float cachedPlayerRadius = 0.7f;
    private static Vector2 cachedPlayerOffset;

    public static int ActiveCount => aliveCount;
    public static int BufferSpanCount => (int)(head - tail);
    public static bool UsingStructuredBuffer => useStructuredBuffer;
    public static int GpuBytesPerBullet => StrideBytes;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        DisposeNativeState();
        instance = null;
        head = 0;
        tail = 0;
        lastUploadedHead = 0;
        aliveCount = 0;
        simTime = 0f;
        prevSimTime = 0f;
        lastClockFrame = -1;
        activeHitRadius = 0.33f;
        activeDamage = 1;
        activeMaxLifetime = DefaultMaxLifetime;
        activeVisualScale = 1f;
        activeUseOctagon = true;
        dataTexDirty = false;
        renderReady = false;
        activeSprite = null;
        prefabSprite = null;
        prefabColor = Color.white;
        prefabScale = 1f;
        visualDirty = true;
        cachedCamera = null;
        cachedPlayerCollider = null;
        cachedPlayerHealth = null;
        cachedPlayerRadius = 0.7f;
        cachedPlayerOffset = Vector2.zero;
    }

    public static void ConfigureFromPrefab(Sprite sprite, Color color, float scale)
    {
        if (sprite == null) return;
        bool changed = prefabSprite != sprite || prefabColor != color || !Mathf.Approximately(prefabScale, scale);
        prefabSprite = sprite;
        prefabColor = color;
        prefabScale = scale > 0.0001f ? scale : 1f;
        if (changed && (instance == null || instance.bulletSprite == null))
        {
            visualDirty = true;
        }
    }

    public static void ConfigureSharedGameplay(float hitRadius, int damage)
    {
        activeHitRadius = Mathf.Max(0.05f, hitRadius);
        activeDamage = Mathf.Max(1, damage);
        if (instance != null)
        {
            instance.sharedHitRadius = activeHitRadius;
            instance.sharedDamage = activeDamage;
        }
    }

    public static void SetBulletSprite(Sprite sprite, Color? color = null)
    {
        EnsureInstance();
        instance.bulletSprite = sprite;
        if (color.HasValue) instance.bulletColor = color.Value;
        visualDirty = true;
    }

    /// <summary>
    /// Advances simTime once per frame so bullets spawned during Update() use the exact
    /// same frame clock as LateUpdate() (fixes sub-frame timestamp jitter across dt spikes).
    /// </summary>
    private static void SyncSimClock()
    {
        int frame = Time.frameCount;
        if (lastClockFrame == frame) return;
        lastClockFrame = frame;
        prevSimTime = simTime;
        float dt = Time.deltaTime;
        if (dt > 0f)
        {
            simTime += dt;
        }
    }

    /// <summary>
    /// Fast single-bullet spawn (backwards-compatible with Shooting.cs).
    /// For large volleys, prefer BeginBatch() + AddToBatch() to avoid per-bullet checks.
    /// </summary>
    public static void Spawn(Vector2 position, Vector2 velocity, float hitRadius = 0.33f, int damage = 1)
    {
        if (!nativeAllocated || instance == null)
        {
            EnsureInstance();
        }
        SyncSimClock();
        WriteSlotInternal(position.x, position.y, velocity.x, velocity.y, damage);
        if (hitRadius > 0.05f && !Mathf.Approximately(hitRadius, activeHitRadius))
        {
            activeHitRadius = hitRadius;
            visualDirty = true;
        }
    }

    /// <summary>
    /// Ensures system is initialized once before emitting a volley with AddToBatch().
    /// </summary>
    public static void BeginBatch()
    {
        if (!nativeAllocated || instance == null)
        {
            EnsureInstance();
        }
        SyncSimClock();
    }

    /// <summary>
    /// Ultra-fast zero-overhead spawn into the ring buffer (call BeginBatch() once per volley).
    /// Optional spawnTimeOffset (<= 0) back-dates the bullet inside the current frame for
    /// mathematically gap-free analytic spirals even across frame-rate stutters.
    /// </summary>
    public static void AddToBatch(float px, float py, float vx, float vy, int damage = 1, float spawnTimeOffset = 0f)
    {
        WriteSlotInternal(px, py, vx, vy, damage, spawnTimeOffset);
    }

    private static void WriteSlotInternal(float px, float py, float vx, float vy, int damage, float spawnTimeOffset = 0f)
    {
        if (head - tail >= Capacity)
        {
            int oldestSlot = (int)(tail & RingMask);
            if (signedSpawnTime[oldestSlot] >= 0f)
            {
                aliveCount = Math.Max(0, aliveCount - 1);
            }
            tail++;
            if (lastUploadedHead < tail)
            {
                lastUploadedHead = tail;
            }
        }

        int slot = (int)(head & RingMask);
        float st = Mathf.Max(0f, simTime + spawnTimeOffset); // always >= 0; supports exact sub-frame timing

        originX[slot] = px;
        originY[slot] = py;
        velX[slot] = vx;
        velY[slot] = vy;
        signedSpawnTime[slot] = st;
        cpuDamages[slot] = damage;

        gpuBullets[slot] = new BulletGpuData
        {
            originX = px,
            originY = py,
            packedVel = math.f32tof16(vx) | (math.f32tof16(vy) << 16),
            signedSpawnTime = st
        };

        head++;
        aliveCount++;
    }

    public static void ClearAll()
    {
        head = 0;
        tail = 0;
        lastUploadedHead = 0;
        aliveCount = 0;
        dataTexDirty = false;
        if (nativeAllocated && hitQueue.IsCreated)
        {
            hitQueue.Clear();
        }
    }

    public static void EnsureInstance()
    {
        if (instance != null) return;
        instance = FindAnyObjectByType<EnemyBulletSystem>();
        if (instance == null)
        {
            var go = new GameObject("[Runtime] EnemyBulletSystem");
            instance = go.AddComponent<EnemyBulletSystem>();
        }
        EnsureNativeState();
        instance.EnsureRenderResources();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        activeHitRadius = Mathf.Max(0.05f, sharedHitRadius);
        activeDamage = Mathf.Max(1, sharedDamage);
        activeMaxLifetime = Mathf.Max(1f, maxBulletLifetime);
        activeUseOctagon = useTightOctagon;
        EnsureNativeState();
        EnsureRenderResources();
    }

    private void OnValidate()
    {
        if (visualScale < 0.01f) visualScale = 0.01f;
        if (maxBulletLifetime < 1f) maxBulletLifetime = 1f;
        activeHitRadius = Mathf.Max(0.05f, sharedHitRadius);
        activeDamage = Mathf.Max(1, sharedDamage);
        activeMaxLifetime = maxBulletLifetime;
        activeUseOctagon = useTightOctagon;
        visualDirty = true;
    }

    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        Event.PlayerDead += OnPlayerDead;
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        Event.PlayerDead -= OnPlayerDead;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            ClearAll();
            DisposeNativeState();
            DestroyRenderResources();
            instance = null;
        }
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene == gameObject.scene)
        {
            ClearAll();
            cachedCamera = null;
            cachedPlayerCollider = null;
            cachedPlayerHealth = null;
        }
    }

    private void OnPlayerDead()
    {
        cachedPlayerHealth = null;
    }

    private static void EnsureNativeState()
    {
        if (nativeAllocated) return;
        originX = new NativeArray<float>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        originY = new NativeArray<float>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        velX = new NativeArray<float>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        velY = new NativeArray<float>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        signedSpawnTime = new NativeArray<float>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        cpuDamages = new NativeArray<int>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        gpuBullets = new NativeArray<BulletGpuData>(Capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        hitQueue = new NativeQueue<HitEvent>(Allocator.Persistent);
        threadSlotCount = Math.Max(1, JobsUtility.ThreadIndexCount);
        perThreadCulled = new NativeArray<int>(threadSlotCount * ThreadCounterStride, Allocator.Persistent, NativeArrayOptions.ClearMemory);
        nativeAllocated = true;
    }

    private static void DisposeNativeState()
    {
        if (!nativeAllocated) return;
        if (originX.IsCreated) originX.Dispose();
        if (originY.IsCreated) originY.Dispose();
        if (velX.IsCreated) velX.Dispose();
        if (velY.IsCreated) velY.Dispose();
        if (signedSpawnTime.IsCreated) signedSpawnTime.Dispose();
        if (cpuDamages.IsCreated) cpuDamages.Dispose();
        if (gpuBullets.IsCreated) gpuBullets.Dispose();
        if (hitQueue.IsCreated) hitQueue.Dispose();
        if (perThreadCulled.IsCreated) perThreadCulled.Dispose();
        nativeAllocated = false;
    }

    private void EnsureRenderResources()
    {
        if (renderReady && bulletMaterial != null &&
            (useStructuredBuffer ? (gpuBulletBuffer != null && gpuBulletBuffer.IsValid()) : (dataTexA != null && dataTexB != null)))
        {
            return;
        }

        useStructuredBuffer = SystemInfo.graphicsShaderLevel >= 45 &&
                              SystemInfo.maxComputeBufferInputsVertex >= 1 &&
                              SystemInfo.supportsComputeShaders;

        if (bulletMaterial == null)
        {
            Shader shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogError($"[EnemyBulletSystem] Missing shader '{ShaderName}'.");
                return;
            }
            bulletMaterial = new Material(shader)
            {
                name = "EnemyBulletAnalyticMat"
            };
            bulletMaterial.SetInteger(RingMaskId, RingMask);
            bulletMaterial.SetFloat(RingCapacityFId, Capacity);
        }

        if (useStructuredBuffer)
        {
            if (gpuBulletBuffer == null || !gpuBulletBuffer.IsValid())
            {
                gpuBulletBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Capacity, StrideBytes);
                bulletMaterial.SetBuffer(BulletsId, gpuBulletBuffer);
            }
        }
        else
        {
            if (dataTexA == null)
            {
                dataTexA = new Texture2D(DataTexWidth, DataTexHeight, TextureFormat.RGBAFloat, false, true)
                {
                    name = "EnemyBulletDataTexA",
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };
                dataTexB = new Texture2D(DataTexWidth, DataTexHeight, TextureFormat.RGBAHalf, false, true)
                {
                    name = "EnemyBulletDataTexB",
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };
                dataTexPixelsA = dataTexA.GetPixelData<Color>(0);
                dataTexPixelsB = dataTexB.GetPixelData<ushort>(0);
                bulletMaterial.SetTexture(DataTexAId, dataTexA);
                bulletMaterial.SetTexture(DataTexBId, dataTexB);
            }
        }

        renderParams = new RenderParams(bulletMaterial)
        {
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = false,
            worldBounds = new Bounds(Vector3.zero, Vector3.one * 1000f)
        };

        renderReady = true;
        visualDirty = true;
        ApplyVisualIfDirty();
    }

    private void ApplyVisualIfDirty()
    {
        if (!visualDirty || bulletMaterial == null) return;
        visualDirty = false;

        Sprite targetSprite = bulletSprite != null ? bulletSprite : prefabSprite;
        Color targetColor = bulletSprite != null ? bulletColor : (prefabSprite != null ? prefabColor * bulletColor : bulletColor);
        activeSprite = targetSprite;

        if (activeSprite != null && activeSprite.texture != null)
        {
            bulletMaterial.SetTexture(MainTexId, activeSprite.texture);
            bulletMaterial.SetColor(ColorId, targetColor);
            Bounds sb = activeSprite.bounds;
            quadBounds = new Vector4(sb.min.x, sb.min.y, sb.max.x, sb.max.y);
            spriteReferenceSize = Mathf.Max(0.0001f, Mathf.Max(sb.size.x, sb.size.y));
            ComputeSpriteCornerUVs(activeSprite, out spriteUV01, out spriteUV23);
        }
        else
        {
            if (fallbackProceduralTex == null)
            {
                fallbackProceduralTex = CreateFallbackBulletTexture(64);
            }
            bulletMaterial.SetTexture(MainTexId, fallbackProceduralTex);
            bulletMaterial.SetColor(ColorId, bulletColor);
            quadBounds = new Vector4(-0.5f, -0.5f, 0.5f, 0.5f);
            spriteUV01 = new Vector4(0f, 0f, 1f, 1f);
            spriteUV23 = new Vector4(1f, 0f, 0f, 1f);
            spriteReferenceSize = 1f;
        }

        activeVisualScale = matchSpriteWorldSize
            ? visualScale * prefabScale
            : visualScale * (activeHitRadius * 3.0f) / Mathf.Max(0.0001f, spriteReferenceSize);
        activeUseOctagon = useTightOctagon;
        activeMaxLifetime = Mathf.Max(1f, maxBulletLifetime);

        bulletMaterial.SetVector(QuadBoundsId, quadBounds);
        bulletMaterial.SetVector(SpriteUV01Id, spriteUV01);
        bulletMaterial.SetVector(SpriteUV23Id, spriteUV23);
        bulletMaterial.SetFloat(BulletScaleId, activeVisualScale);
        bulletMaterial.SetFloat(MaxLifetimeId, activeMaxLifetime);
        bulletMaterial.SetFloat(RenderZId, renderZ);
        if (useStructuredBuffer)
        {
            bulletMaterial.SetInteger(UseOctagonId, activeUseOctagon ? 1 : 0);
        }
        else
        {
            bulletMaterial.SetFloat(UseOctagonFId, activeUseOctagon ? 1f : 0f);
        }
    }

    private static void ComputeSpriteCornerUVs(Sprite sprite, out Vector4 uv01, out Vector4 uv23)
    {
        if (sprite.packed && sprite.packingRotation != SpritePackingRotation.None)
        {
            Vector2[] verts = sprite.vertices;
            Vector2[] uvs = sprite.uv;
            Vector2 minV = sprite.bounds.min;
            Vector2 maxV = sprite.bounds.max;
            Vector2 bl = uvs[0], tr = uvs[0], br = uvs[0], tl = uvs[0];
            float dBL = float.MaxValue, dTR = float.MaxValue, dBR = float.MaxValue, dTL = float.MaxValue;

            for (int i = 0; i < verts.Length && i < uvs.Length; i++)
            {
                Vector2 v = verts[i];
                float cBL = (v - new Vector2(minV.x, minV.y)).sqrMagnitude;
                float cTR = (v - new Vector2(maxV.x, maxV.y)).sqrMagnitude;
                float cBR = (v - new Vector2(maxV.x, minV.y)).sqrMagnitude;
                float cTL = (v - new Vector2(minV.x, maxV.y)).sqrMagnitude;
                if (cBL < dBL) { dBL = cBL; bl = uvs[i]; }
                if (cTR < dTR) { dTR = cTR; tr = uvs[i]; }
                if (cBR < dBR) { dBR = cBR; br = uvs[i]; }
                if (cTL < dTL) { dTL = cTL; tl = uvs[i]; }
            }

            uv01 = new Vector4(bl.x, bl.y, tr.x, tr.y);
            uv23 = new Vector4(br.x, br.y, tl.x, tl.y);
            return;
        }

        Vector4 outer = DataUtility.GetOuterUV(sprite);
        uv01 = new Vector4(outer.x, outer.y, outer.z, outer.w);
        uv23 = new Vector4(outer.z, outer.y, outer.x, outer.w);
    }

    private static void DestroyRenderResources()
    {
        renderReady = false;
        if (gpuBulletBuffer != null)
        {
            gpuBulletBuffer.Release();
            gpuBulletBuffer = null;
        }
        if (dataTexA != null) { Destroy(dataTexA); dataTexA = null; }
        if (dataTexB != null) { Destroy(dataTexB); dataTexB = null; }
        if (fallbackProceduralTex != null) { Destroy(fallbackProceduralTex); fallbackProceduralTex = null; }
        if (bulletMaterial != null) { Destroy(bulletMaterial); bulletMaterial = null; }
    }

    private void LateUpdate()
    {
        if (head == tail)
        {
            aliveCount = 0;
            return;
        }

        EnsureNativeState();
        EnsureRenderResources();
        if (bulletMaterial == null) return;
        ApplyVisualIfDirty();

        SyncSimClock();
        bool simStep = simTime > prevSimTime;

        RefreshCameraCache();
        bool hasCam = cachedCamera != null;
        float minX = 0f, maxX = 0f, minY = 0f, maxY = 0f;
        Vector3 camPos = Vector3.zero;
        float camHalfW = 100f, camHalfH = 100f;
        if (hasCam)
        {
            camPos = cachedCamera.transform.position;
            camHalfH = cachedCamera.orthographicSize;
            camHalfW = camHalfH * cachedCamera.aspect;
            minX = camPos.x - camHalfW - CullMargin;
            maxX = camPos.x + camHalfW + CullMargin;
            minY = camPos.y - camHalfH - CullMargin;
            maxY = camPos.y + camHalfH + CullMargin;
        }

        int spanCount = (int)(head - tail);
        if (simStep && spanCount > 0)
        {
            RefreshPlayerCache();
            bool checkPlayer = cachedPlayerHealth != null && cachedPlayerHealth.enabled && cachedPlayerHealth.Alive &&
                               Linker.player != null && Linker.player.gameObject.activeInHierarchy;
            float2 playerPos = float2.zero;
            if (checkPlayer)
            {
                Vector3 pp = Linker.player.position;
                playerPos = new float2(pp.x + cachedPlayerOffset.x, pp.y + cachedPlayerOffset.y);
            }

            hitQueue.Clear();
            for (int t = 0; t < threadSlotCount; t++)
            {
                perThreadCulled[t * ThreadCounterStride] = 0;
            }

            float hitDist = cachedPlayerRadius + activeHitRadius;
            var job = new BulletSoASimJob
            {
                originX = originX,
                originY = originY,
                velX = velX,
                velY = velY,
                signedSpawnTime = signedSpawnTime,
                damages = cpuDamages,
                tail = tail,
                prevSimTime = prevSimTime,
                simTime = simTime,
                maxLifetime = activeMaxLifetime,
                hasCam = hasCam,
                minX = minX,
                maxX = maxX,
                minY = minY,
                maxY = maxY,
                checkPlayer = checkPlayer,
                playerX = playerPos.x,
                playerY = playerPos.y,
                hitDistSq = hitDist * hitDist,
                hitWriter = hitQueue.AsParallelWriter(),
                perThreadCulled = perThreadCulled,
                threadSlotCount = threadSlotCount
            };

            job.Schedule(spanCount, JobBatchSize).Complete();

            int culled = 0;
            for (int t = 0; t < threadSlotCount; t++)
            {
                culled += perThreadCulled[t * ThreadCounterStride];
            }
            if (culled > 0)
            {
                aliveCount = Math.Max(0, aliveCount - culled);
            }

            // Drain hits: all contacting bullets disappear (including during PlayerHealth.IsInvulnerable)
            int maxDamage = 0;
            bool anyHit = false;
            while (hitQueue.TryDequeue(out HitEvent hit))
            {
                anyHit = true;
                if (hit.damage > maxDamage) maxDamage = hit.damage;
                BulletGpuData dead = gpuBullets[hit.slot];
                dead.signedSpawnTime = -1f;
                gpuBullets[hit.slot] = dead;
                UploadSingleKill(hit.slot);
                aliveCount = Math.Max(0, aliveCount - 1);
            }

            if (anyHit && checkPlayer && cachedPlayerHealth != null)
            {
                cachedPlayerHealth.TakeDamage(maxDamage);
            }
        }

        // O(1) ring tail trim (zero compaction, zero GPU upload)
        float expireCutoff = simTime - activeMaxLifetime;
        while (tail < head)
        {
            float st = signedSpawnTime[(int)(tail & RingMask)];
            if (st < 0f || st <= expireCutoff) tail++;
            else break;
        }

        if (lastUploadedHead < tail)
        {
            lastUploadedHead = tail;
        }

        spanCount = (int)(head - tail);
        if (spanCount <= 0)
        {
            aliveCount = 0;
            return;
        }

        // Zero per-frame upload when nothing spawned
        UploadNewSpawns();

        bulletMaterial.SetFloat(SimTimeId, simTime);
        int tailSlot = (int)(tail & RingMask);
        if (useStructuredBuffer)
        {
            bulletMaterial.SetInteger(RingTailId, tailSlot);
        }
        else
        {
            bulletMaterial.SetFloat(RingTailFId, tailSlot);
            if (dataTexDirty)
            {
                dataTexA.Apply(false, false);
                dataTexB.Apply(false, false);
                dataTexDirty = false;
            }
        }

        renderParams.worldBounds = hasCam
            ? new Bounds(new Vector3(camPos.x, camPos.y, renderZ), new Vector3(camHalfW * 2.5f + CullMargin * 2f, camHalfH * 2.5f + CullMargin * 2f, 20f))
            : new Bounds(Vector3.zero, Vector3.one * 1000f);

        int vertsPerBullet = activeUseOctagon ? 18 : 6;
        Graphics.RenderPrimitives(renderParams, MeshTopology.Triangles, spanCount * vertsPerBullet, 1);
    }

    private void UploadNewSpawns()
    {
        if (head <= lastUploadedHead) return;

        ulong newCountU = head - lastUploadedHead;
        if (newCountU >= Capacity)
        {
            if (useStructuredBuffer) gpuBulletBuffer.SetData(gpuBullets, 0, 0, Capacity);
            else CopyRangeToDataTex(0, Capacity);
        }
        else
        {
            int start = (int)(lastUploadedHead & RingMask);
            int count = (int)newCountU;
            int firstChunk = Math.Min(count, Capacity - start);

            if (useStructuredBuffer)
            {
                gpuBulletBuffer.SetData(gpuBullets, start, start, firstChunk);
                if (count > firstChunk)
                {
                    gpuBulletBuffer.SetData(gpuBullets, 0, 0, count - firstChunk);
                }
            }
            else
            {
                CopyRangeToDataTex(start, firstChunk);
                if (count > firstChunk)
                {
                    CopyRangeToDataTex(0, count - firstChunk);
                }
            }
        }

        lastUploadedHead = head;
    }

    private void UploadSingleKill(int slot)
    {
        if (useStructuredBuffer)
        {
            gpuBulletBuffer.SetData(gpuBullets, slot, slot, 1);
        }
        else
        {
            WriteSlotToDataTex(slot);
        }
    }

    private static void CopyRangeToDataTex(int start, int count)
    {
        int end = start + count;
        for (int i = start; i < end; i++)
        {
            WriteSlotToDataTex(i);
        }
    }

    private static void WriteSlotToDataTex(int slot)
    {
        dataTexPixelsA[slot] = new Color(originX[slot], originY[slot], signedSpawnTime[slot], 0f);
        int baseH = slot * 4;
        dataTexPixelsB[baseH] = (ushort)math.f32tof16(velX[slot]);
        dataTexPixelsB[baseH + 1] = (ushort)math.f32tof16(velY[slot]);
        dataTexDirty = true;
    }

    private static void RefreshCameraCache()
    {
        if (cachedCamera == null || !cachedCamera.isActiveAndEnabled)
        {
            cachedCamera = Camera.main;
        }
    }

    private static void RefreshPlayerCache()
    {
        if (cachedPlayerHealth == null && Linker.playerHelath != null)
        {
            cachedPlayerHealth = Linker.playerHelath;
        }
        if (cachedPlayerCollider == null && Linker.player != null)
        {
            if (Linker.player.TryGetComponent(out Collider2D col))
            {
                cachedPlayerCollider = col;
                if (col is CircleCollider2D cc)
                {
                    Vector3 lossy = Linker.player.lossyScale;
                    float sx = Mathf.Abs(lossy.x);
                    float sy = Mathf.Abs(lossy.y);
                    cachedPlayerRadius = cc.radius * Mathf.Max(sx, sy);
                    cachedPlayerOffset = new Vector2(cc.offset.x * lossy.x, cc.offset.y * lossy.y);
                }
            }
        }
    }

    private static Texture2D CreateFallbackBulletTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "ProceduralEnemyBulletFallback",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[size * size];
        float invHalf = 2f / (size - 1);
        for (int y = 0; y < size; y++)
        {
            float dy = y * invHalf - 1f;
            for (int x = 0; x < size; x++)
            {
                float dx = x * invHalf - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r >= 0.98f) { pixels[y * size + x] = new Color32(0, 0, 0, 0); continue; }
                Color c;
                float a = 1f;
                if (r < 0.34f) c = Color.Lerp(Color.white, new Color(1f, 0.92f, 0.45f), r / 0.34f);
                else if (r < 0.68f) c = Color.Lerp(new Color(1f, 0.33f, 0.14f), new Color(0.90f, 0.06f, 0.08f), (r - 0.34f) / 0.34f);
                else if (r < 0.84f) c = new Color(0.45f, 0.03f, 0.06f);
                else { c = new Color(0.70f, 0.06f, 0.09f); a = Mathf.Clamp01(1f - (r - 0.84f) / 0.14f); }
                pixels[y * size + x] = new Color32(
                    (byte)Mathf.RoundToInt(c.r * 255f),
                    (byte)Mathf.RoundToInt(c.g * 255f),
                    (byte)Mathf.RoundToInt(c.b * 255f),
                    (byte)Mathf.RoundToInt(a * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, true);
        return tex;
    }

    /// <summary>
    /// True SoA Burst job: read-only on all surviving on-screen bullets (zero dirty cache lines),
    /// auto-vectorizes cleanly to ARM NEON (4-wide) on mobile and AVX2 (8-wide) on PC.
    /// </summary>
    [BurstCompile(CompileSynchronously = true, FloatMode = FloatMode.Fast)]
    private struct BulletSoASimJob : IJobParallelForBatch
    {
        [ReadOnly] public NativeArray<float> originX;
        [ReadOnly] public NativeArray<float> originY;
        [ReadOnly] public NativeArray<float> velX;
        [ReadOnly] public NativeArray<float> velY;
        [NativeDisableParallelForRestriction] public NativeArray<float> signedSpawnTime;
        [ReadOnly] public NativeArray<int> damages;

        public ulong tail;
        public float prevSimTime;
        public float simTime;
        public float maxLifetime;
        public bool hasCam;
        public float minX;
        public float maxX;
        public float minY;
        public float maxY;
        public bool checkPlayer;
        public float playerX;
        public float playerY;
        public float hitDistSq;
        public NativeQueue<HitEvent>.ParallelWriter hitWriter;
        [NativeDisableParallelForRestriction] public NativeArray<int> perThreadCulled;
        public int threadSlotCount;
        [NativeSetThreadIndex] private int threadIndex;

        public void Execute(int startIndex, int count)
        {
            int localCulled = 0;
            int end = startIndex + count;
            float expireCutoff = simTime - maxLifetime;

            for (int i = startIndex; i < end; i++)
            {
                int slot = (int)((tail + (ulong)i) & RingMask);
                float st = signedSpawnTime[slot];
                if (st < 0f) continue;

                if (st <= expireCutoff)
                {
                    signedSpawnTime[slot] = -1f;
                    localCulled++;
                    continue;
                }

                float age1 = simTime - st;
                if (age1 < 0f) continue;

                float ox = originX[slot];
                float oy = originY[slot];
                float vx = velX[slot];
                float vy = velY[slot];
                float p1x = ox + vx * age1;
                float p1y = oy + vy * age1;

                // CPU-only off-screen cull (GPU frustum-clips off-screen quads for free)
                if (hasCam && (p1x < minX || p1x > maxX || p1y < minY || p1y > maxY))
                {
                    signedSpawnTime[slot] = -1f;
                    localCulled++;
                    continue;
                }

                if (checkPlayer)
                {
                    float age0 = math.max(0f, prevSimTime - st);
                    float p0x = ox + vx * age0;
                    float p0y = oy + vy * age0;
                    float dx = p1x - p0x;
                    float dy = p1y - p0y;
                    float fx = p0x - playerX;
                    float fy = p0y - playerY;
                    float lenSq = dx * dx + dy * dy;
                    float t = lenSq > 1e-8f ? math.saturate(-(fx * dx + fy * dy) / lenSq) : 0f;
                    float cx = fx + dx * t;
                    float cy = fy + dy * t;

                    if (cx * cx + cy * cy <= hitDistSq)
                    {
                        signedSpawnTime[slot] = -1f;
                        hitWriter.Enqueue(new HitEvent
                        {
                            slot = slot,
                            damage = damages[slot]
                        });
                    }
                }
            }

            if (localCulled > 0)
            {
                int idx = math.clamp(threadIndex, 0, threadSlotCount - 1) * ThreadCounterStride;
                perThreadCulled[idx] += localCulled;
            }
        }
    }
}
