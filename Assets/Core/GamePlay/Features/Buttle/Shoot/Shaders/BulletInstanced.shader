Shader "Hidden/FranticBulletInstanced"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
    }

    // SubShader 1: Mobile-optimized 16-byte Analytic Ring Buffer (Vulkan / DX11 / DX12 / Metal / OpenGL ES 3.1+)
    // - 1 single uint4 (16 bytes) vector load per vertex (half the VRAM & LPDDR bandwidth vs 32B)
    // - Tight circumscribed octagon (18 verts, 17.2% less overdraw) OR standard quad (6 verts)
    // - Zero discard/clip in fragment shader (TBDR-friendly on Mali / Adreno / PowerVR)
    // - half precision fragment math
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 200
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"

            struct v2f
            {
                float4 pos : SV_POSITION;
                half2 uv : TEXCOORD0;
            };

            // Packed 16 bytes/bullet:
            //   x = asuint(origin.x)
            //   y = asuint(origin.y)
            //   z = f32tof16(vel.x) | (f32tof16(vel.y) << 16)
            //   w = asuint(signedSpawnTime)  (< 0 means killed/dead)
            StructuredBuffer<uint4> _Bullets;

            sampler2D _MainTex;
            half4 _Color;
            float _SimTime;
            float _MaxLifetime;
            float _RenderZ;
            float _BulletScale;
            uint _RingTail;
            uint _RingMask;
            uint _UseOctagon;
            float4 _QuadBounds; // minX, minY, maxX, maxY
            float4 _SpriteUV01; // bl.u, bl.v, tr.u, tr.v
            float4 _SpriteUV23; // br.u, br.v, tl.u, tl.v

            // Circumscribed regular octagon in [0,1]^2 (s = 0.5 * (sqrt(2)-1) = 0.20710678)
            // 17.2% smaller area than a square; circular sprites fit 100% unclipped inside.
            static const float2 kOctCorners[18] = {
                float2(0.2928932, 0.0), float2(0.7071068, 0.0), float2(1.0, 0.2928932),
                float2(0.2928932, 0.0), float2(1.0, 0.2928932), float2(1.0, 0.7071068),
                float2(0.2928932, 0.0), float2(1.0, 0.7071068), float2(0.7071068, 1.0),
                float2(0.2928932, 0.0), float2(0.7071068, 1.0), float2(0.2928932, 1.0),
                float2(0.2928932, 0.0), float2(0.2928932, 1.0), float2(0.0, 0.7071068),
                float2(0.2928932, 0.0), float2(0.0, 0.7071068), float2(0.0, 0.2928932)
            };

            static const float2 kQuadCorners[6] = {
                float2(0.0, 0.0), float2(1.0, 1.0), float2(0.0, 1.0),
                float2(0.0, 0.0), float2(1.0, 0.0), float2(1.0, 1.0)
            };

            v2f vert(uint vertexID : SV_VertexID)
            {
                v2f o;
                uint vertsPerBullet = _UseOctagon != 0u ? 18u : 6u;
                uint localID = vertexID / vertsPerBullet;
                uint vIdx = vertexID - localID * vertsPerBullet;
                uint slot = (_RingTail + localID) & _RingMask;

                uint4 raw = _Bullets[slot];
                float spawnTime = asfloat(raw.w);
                float age = _SimTime - spawnTime;

                if (spawnTime < 0.0 || age < 0.0 || age >= _MaxLifetime)
                {
                    o.pos = float4(2.0, 2.0, 2.0, 1.0);
                    o.uv = half2(0.0, 0.0);
                    return o;
                }

                float2 origin = float2(asfloat(raw.x), asfloat(raw.y));
                float2 vel = float2(f16tof32(raw.z), f16tof32(raw.z >> 16));
                float2 center = origin + vel * age;

                float2 corner = _UseOctagon != 0u ? kOctCorners[vIdx] : kQuadCorners[vIdx];
                float2 offset = lerp(_QuadBounds.xy, _QuadBounds.zw, corner) * _BulletScale;
                float2 worldPos = center + offset;

                // Bilinear corner UV lerp supports sheets, SpriteAtlas & rotated atlas packing
                float2 uvBottom = lerp(_SpriteUV01.xy, _SpriteUV23.xy, corner.x);
                float2 uvTop = lerp(_SpriteUV23.zw, _SpriteUV01.zw, corner.x);
                o.uv = (half2)lerp(uvBottom, uvTop, corner.y);
                o.pos = mul(UNITY_MATRIX_VP, float4(worldPos.x, worldPos.y, _RenderZ, 1.0));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                return (half4)tex2D(_MainTex, i.uv) * _Color;
            }
            ENDCG
        }
    }

    // SubShader 2: Budget Android OpenGL ES 3.0 Data-Texture fallback (no vertex-stage StructuredBuffer)
    // _DataTexA = RGBAFloat (origin.x, origin.y, signedSpawnTime, 0)
    // _DataTexB = RGBAHalf  (vel.x, vel.y, 0, 0)
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        LOD 100
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct v2f
            {
                float4 pos : SV_POSITION;
                half2 uv : TEXCOORD0;
            };

            sampler2D _DataTexA;
            sampler2D _DataTexB;
            float4 _DataTexA_TexelSize;

            sampler2D _MainTex;
            half4 _Color;
            float _SimTime;
            float _MaxLifetime;
            float _RenderZ;
            float _BulletScale;
            float _RingTailF;
            float _RingCapacityF;
            float _UseOctagonF;
            float4 _QuadBounds;
            float4 _SpriteUV01;
            float4 _SpriteUV23;

            float2 OctCornerAt(float vIdx)
            {
                if (vIdx < 0.5)  return float2(0.2928932, 0.0);
                if (vIdx < 1.5)  return float2(0.7071068, 0.0);
                if (vIdx < 2.5)  return float2(1.0, 0.2928932);
                if (vIdx < 3.5)  return float2(0.2928932, 0.0);
                if (vIdx < 4.5)  return float2(1.0, 0.2928932);
                if (vIdx < 5.5)  return float2(1.0, 0.7071068);
                if (vIdx < 6.5)  return float2(0.2928932, 0.0);
                if (vIdx < 7.5)  return float2(1.0, 0.7071068);
                if (vIdx < 8.5)  return float2(0.7071068, 1.0);
                if (vIdx < 9.5)  return float2(0.2928932, 0.0);
                if (vIdx < 10.5) return float2(0.7071068, 1.0);
                if (vIdx < 11.5) return float2(0.2928932, 1.0);
                if (vIdx < 12.5) return float2(0.2928932, 0.0);
                if (vIdx < 13.5) return float2(0.2928932, 1.0);
                if (vIdx < 14.5) return float2(0.0, 0.7071068);
                if (vIdx < 15.5) return float2(0.2928932, 0.0);
                if (vIdx < 16.5) return float2(0.0, 0.7071068);
                return float2(0.0, 0.2928932);
            }

            float2 QuadCornerAt(float vIdx)
            {
                if (vIdx < 0.5) return float2(0.0, 0.0);
                if (vIdx < 1.5) return float2(1.0, 1.0);
                if (vIdx < 2.5) return float2(0.0, 1.0);
                if (vIdx < 3.5) return float2(0.0, 0.0);
                if (vIdx < 4.5) return float2(1.0, 0.0);
                return float2(1.0, 1.0);
            }

            v2f vert(uint vertexID : SV_VertexID)
            {
                v2f o;
                float vpb = _UseOctagonF > 0.5 ? 18.0 : 6.0;
                float vIdF = (float)vertexID;
                float localID = floor(vIdF / vpb);
                float vIdx = vIdF - localID * vpb;

                float slot = fmod(_RingTailF + localID, _RingCapacityF);
                float texW = _DataTexA_TexelSize.z;
                float row = floor(slot * _DataTexA_TexelSize.x);
                float col = slot - row * texW;
                float4 dataUV = float4((col + 0.5) * _DataTexA_TexelSize.x, (row + 0.5) * _DataTexA_TexelSize.y, 0.0, 0.0);

                float4 a = tex2Dlod(_DataTexA, dataUV); // xy = origin, z = signedSpawnTime
                float spawnTime = a.z;
                float age = _SimTime - spawnTime;

                if (spawnTime < 0.0 || age < 0.0 || age >= _MaxLifetime)
                {
                    o.pos = float4(2.0, 2.0, 2.0, 1.0);
                    o.uv = half2(0.0, 0.0);
                    return o;
                }

                float2 vel = tex2Dlod(_DataTexB, dataUV).xy;
                float2 center = a.xy + vel * age;
                float2 corner = _UseOctagonF > 0.5 ? OctCornerAt(vIdx) : QuadCornerAt(vIdx);
                float2 offset = lerp(_QuadBounds.xy, _QuadBounds.zw, corner) * _BulletScale;
                float2 worldPos = center + offset;

                float2 uvBottom = lerp(_SpriteUV01.xy, _SpriteUV23.xy, corner.x);
                float2 uvTop = lerp(_SpriteUV23.zw, _SpriteUV01.zw, corner.x);
                o.uv = (half2)lerp(uvBottom, uvTop, corner.y);
                o.pos = mul(UNITY_MATRIX_VP, float4(worldPos.x, worldPos.y, _RenderZ, 1.0));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                return (half4)tex2D(_MainTex, i.uv) * _Color;
            }
            ENDCG
        }
    }

    Fallback Off
}
