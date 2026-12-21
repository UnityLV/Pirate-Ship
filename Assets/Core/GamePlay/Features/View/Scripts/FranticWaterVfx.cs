using UnityEngine;

/// <summary>
/// Lightweight procedural ocean wake foam and cannon muzzle smoke FX matching Frantic Frigates'
/// visual feedback without requiring extra art assets or scene wiring.
/// </summary>
public class FranticWaterVfx : MonoBehaviour
{
    [SerializeField] private float emissionRateBase = 10f;
    [SerializeField] private float startSize = 0.55f;
    [SerializeField] private Vector3 localOffset = new Vector3(0f, -0.45f, 0f);
    [SerializeField] private bool isPlayer;

    private static Material sharedSoftParticleMat;
    private static ParticleSystem sharedSmokeSystem;

    private ParticleSystem wakeSystem;
    private Vector3 lastPos;
    private bool initialized;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        sharedSoftParticleMat = null;
        sharedSmokeSystem = null;
    }

    private void OnEnable()
    {
        EnsureWakeSystem();
        lastPos = transform.position;
    }

    private void Update()
    {
        if (wakeSystem == null) return;
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        float speed = (transform.position - lastPos).magnitude / dt;
        lastPos = transform.position;

        var em = wakeSystem.emission;
        float targetRate = isPlayer
            ? Mathf.Lerp(emissionRateBase * 0.6f, emissionRateBase * 2.2f, Mathf.Clamp01(speed / 8f))
            : Mathf.Clamp(speed * 2.5f, emissionRateBase * 0.4f, emissionRateBase * 1.4f);
        em.rateOverTime = targetRate;
    }

    private void EnsureWakeSystem()
    {
        if (initialized && wakeSystem != null) return;
        initialized = true;

        var go = new GameObject("WakeFoamFX");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = localOffset;

        wakeSystem = go.AddComponent<ParticleSystem>();
        var main = wakeSystem.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.85f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.75f);
        main.startSize = new ParticleSystem.MinMaxCurve(startSize * 0.65f, startSize * 1.15f);
        main.startColor = new Color(0.86f, 0.97f, 1f, 0.75f);
        main.maxParticles = 64;
        main.loop = true;

        var emission = wakeSystem.emission;
        emission.rateOverTime = emissionRateBase;

        var shape = wakeSystem.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = isPlayer ? 0.42f : 0.3f;

        var sizeOverLifetime = wakeSystem.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var curve = new AnimationCurve(
            new Keyframe(0f, 0.7f),
            new Keyframe(0.35f, 1.0f),
            new Keyframe(1f, 0.1f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

        var colorOverLifetime = wakeSystem.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.68f, 0.92f, 1f), 1f) },
            new[] { new GradientAlphaKey(0.75f, 0f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = grad;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = GetSoftParticleMaterial();
        renderer.sortingOrder = -1;
    }

    public static void SpawnCannonSmoke(Vector3 worldPos, int puffCount = 5)
    {
        if (sharedSmokeSystem == null)
        {
            var go = new GameObject("[FX] CannonSmoke");
            sharedSmokeSystem = go.AddComponent<ParticleSystem>();
            var main = sharedSmokeSystem.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.28f, 0.55f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 0.9f);
            main.startColor = new Color(0.88f, 0.88f, 0.86f, 0.85f);
            main.maxParticles = 128;

            var em = sharedSmokeSystem.emission;
            em.enabled = false;

            var sizeOverLifetime = sharedSmokeSystem.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0.6f),
                new Keyframe(0.3f, 1.15f),
                new Keyframe(1f, 1.45f)));

            var colorOverLifetime = sharedSmokeSystem.colorOverLifetime;
            colorOverLifetime.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(new Color(0.95f, 0.93f, 0.88f), 0f), new GradientColorKey(new Color(0.65f, 0.65f, 0.65f), 1f) },
                new[] { new GradientAlphaKey(0.82f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLifetime.color = grad;

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = GetSoftParticleMaterial();
            renderer.sortingOrder = 12;
        }

        var emitParams = new ParticleSystem.EmitParams
        {
            position = worldPos,
            applyShapeToPosition = true
        };
        sharedSmokeSystem.Emit(emitParams, puffCount);
    }

    private static Material GetSoftParticleMaterial()
    {
        if (sharedSoftParticleMat != null) return sharedSoftParticleMat;

        const int size = 32;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color[size * size];
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - Mathf.SmoothStep(0.35f, 1f, d));
                pixels[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Transparent");
        sharedSoftParticleMat = new Material(shader) { mainTexture = tex };
        return sharedSoftParticleMat;
    }

    public static void AttachIfMissing(GameObject target, bool isPlayerShip, float size, float rate, Vector3 offset)
    {
        if (target == null) return;
        var existing = target.GetComponent<FranticWaterVfx>();
        if (existing == null) existing = target.AddComponent<FranticWaterVfx>();
        existing.isPlayer = isPlayerShip;
        existing.startSize = size;
        existing.emissionRateBase = rate;
        existing.localOffset = offset;
    }
}
