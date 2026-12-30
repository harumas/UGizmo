#ifndef UGIZMO_TEXT_INCLUDED
#define UGIZMO_TEXT_INCLUDED

// Same 52-byte layout as UGizmo/Mesh DrawData. The twelve floats are a glyph quad, not a matrix.
struct TextDrawData
{
    float m00, m10, m20;
    float m01, m11, m21;
    float m02, m12, m22;
    float m03, m13, m23;
    uint color;
};

StructuredBuffer<TextDrawData> _DrawBuffer;
sampler2D _MainTex;
float4 _MainTex_TexelSize;
float _PxRange;

struct Attributes
{
    float4 positionOS : POSITION;
    float2 uv : TEXCOORD0;
};

struct Varyings
{
    float4 positionHCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float4 color : COLOR;
};

float2 UnpackUv(float packed)
{
    uint bits = asuint(packed);
    return float2(bits & 65535u, bits >> 16) * (1.0 / 65535.0);
}

float Median(float a, float b, float c)
{
    return max(min(a, b), min(max(a, b), c));
}

Varyings TextVert(Attributes IN, uint instanceID)
{
    Varyings o;
    TextDrawData raw = _DrawBuffer[instanceID];

    float3 center = float3(raw.m00, raw.m10, raw.m20);
    float3 axisX = float3(raw.m01, raw.m11, raw.m21);
    float3 axisZ = float3(raw.m02, raw.m12, raw.m22);
    float3 pos = center + axisX * IN.positionOS.x + axisZ * IN.positionOS.z;
    o.positionHCS = UnityObjectToClipPos(pos);

    float2 uvMin = UnpackUv(raw.m03);
    float2 uvMax = UnpackUv(raw.m13);
    // Plane UVs increase toward -X and -Z. The glyph axes point along +X and +Z.
    o.uv = lerp(uvMin, uvMax, 1.0 - IN.uv);

    o.color = float4(
        (raw.color & 0xFF) / 255.0,
        ((raw.color >> 8) & 0xFF) / 255.0,
        ((raw.color >> 16) & 0xFF) / 255.0,
        ((raw.color >> 24) & 0xFF) / 255.0);
    return o;
}

float4 TextFrag(Varyings v, float alphaScale)
{
    float3 sample = tex2D(_MainTex, v.uv).rgb;
    float sd = Median(sample.r, sample.g, sample.b);
    float2 unitRange = _PxRange * _MainTex_TexelSize.xy;
    float2 screenTexSize = 1.0 / fwidth(v.uv);
    float screenPxRange = max(0.5 * dot(unitRange, screenTexSize), 1.0);
    float opacity = saturate(screenPxRange * (sd - 0.5) + 0.5);
    return float4(v.color.rgb, v.color.a * opacity * alphaScale);
}

#endif
