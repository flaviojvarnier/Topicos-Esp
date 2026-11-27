#ifndef CHROMO_DESATURATE_INCLUDED
#define CHROMO_DESATURATE_INCLUDED
// Shared desaturation helper (globals are outside the SRP-batcher CBUFFER on purpose).
TEXTURE2D(_ChromoMaskTex);
SAMPLER(sampler_ChromoMaskTex);
float4 _ChromoMaskRect;
float _ChromoGlobalColor;
float4 _ChromoGreyTint;

half3 ChromoApply(half3 rgb, float2 worldXY)
{
    half m = 0;
    if (_ChromoMaskRect.z > 0)
    {
        float2 muv = (worldXY - _ChromoMaskRect.xy) * _ChromoMaskRect.zw;
        if (all(muv >= 0) && all(muv <= 1))
            m = SAMPLE_TEXTURE2D_LOD(_ChromoMaskTex, sampler_ChromoMaskTex, muv, 0).r;
    }
    half sat = saturate(max(m, (half)_ChromoGlobalColor));
    half lum = dot(rgb, half3(0.299h, 0.587h, 0.114h));
    half3 tint = _ChromoGreyTint.a > 0 ? (half3)_ChromoGreyTint.rgb : half3(1, 1, 1);
    return lerp(lum * tint, rgb, sat);
}

#endif
