/*
 * FancyScrollView (https://github.com/setchi/FancyScrollView)
 * Copyright (c) 2020 setchi
 * Licensed under MIT (https://github.com/setchi/FancyScrollView/blob/master/LICENSE)
 */

#ifndef GALLERY_VORONOI_HLSL_INCLUDED
#define GALLERY_VORONOI_HLSL_INCLUDED

#define CELL_COUNT  7 // CeilToInt(1f / cellInterval)
#define DATA_COUNT 11 // CELL_COUNT + 4(four corners)

// xy = cell position, z = data index, w = select animation
float4 _CellState[DATA_COUNT];
float _StoryTexCount;
float _StoryTexScale;
float _OverlayEnabled;
float _OverlayMode;
float _OverlayStrength;
float _OverlayScale;
float4 _OverlayColor;
float4 _PaletteColorA;
float4 _PaletteColorB;
float4 _PaletteColorC;
sampler2D _StoryTex0;
sampler2D _StoryTex1;
sampler2D _StoryTex2;
sampler2D _StoryTex3;
sampler2D _StoryTex4;
sampler2D _StoryTex5;
sampler2D _StoryTex6;
sampler2D _StoryTex7;

float3 hue_to_rgb(float h)
{
    h = frac(h) * 6 - 2;
    return saturate(float3(abs(h - 1) - 1, 2 - abs(h), 2 - abs(h - 2)));
}

float3 formal_palette(float t)
{
    float3 colorA = _PaletteColorA.rgb;
    float3 colorB = _PaletteColorB.rgb;
    float3 colorC = _PaletteColorC.rgb;
    float3 baseColor = lerp(colorA, colorB, saturate(t));
    return lerp(baseColor, colorC, 0.25);
}

float4 sample_story_tex(int idx, float2 uv)
{
    if (idx == 0) return tex2D(_StoryTex0, uv);
    if (idx == 1) return tex2D(_StoryTex1, uv);
    if (idx == 2) return tex2D(_StoryTex2, uv);
    if (idx == 3) return tex2D(_StoryTex3, uv);
    if (idx == 4) return tex2D(_StoryTex4, uv);
    if (idx == 5) return tex2D(_StoryTex5, uv);
    if (idx == 6) return tex2D(_StoryTex6, uv);
    if (idx == 7) return tex2D(_StoryTex7, uv);
    return float4(0, 0, 0, 0);
}

float hash(float2 st)
{
    float3 p3  = frac(float3(st.xyx) * .1031);
    p3 += dot(p3, p3.yzx + 19.19);
    return frac((p3.x + p3.y) * p3.z);
}

float noise(float2 st)
{
    float2 i = floor(st);
    float2 f = frac(st);

    float a = hash(i);
    float b = hash(i + float2(1.0, 0.0));
    float c = hash(i + float2(0.0, 1.0));
    float d = hash(i + float2(1.0, 1.0));

    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(a, b, u.x) +
        (c - a)* u.y * (1.0 - u.x) +
        (d - b) * u.x * u.y;
}

float linework(float2 st)
{
    float a = atan2(st.y, st.x);
    float d = noise(float2(a * 120, 0)) + smoothstep(300, 50, length(st));
    return 1. - saturate(d);
}

float overlay_mask(float2 st, float2 cellPos, float selection)
{
    float mode = round(_OverlayMode);
    float scale = max(_OverlayScale, 0.01);

    if (mode < 0.5) return 0;
    if (mode < 1.5)
    {
        return linework(st - cellPos) * selection;
    }
    if (mode < 2.5)
    {
        float radius = 120 * scale;
        float dist = length(st - cellPos);
        return smoothstep(radius, radius * 0.3, dist) * selection;
    }
    if (mode < 3.5)
    {
        float n = noise(st * (0.02 * scale));
        return n * selection;
    }
    if (mode < 4.5)
    {
        float freq = 0.02 * scale;
        float s = abs(sin((st.x + st.y) * freq));
        return smoothstep(0.3, 0.7, s) * selection;
    }

    float freq = 0.015 * scale;
    float2 gv = frac(st * freq);
    float d = distance(gv, float2(0.5, 0.5));
    return smoothstep(0.35, 0.25, d) * selection;
}

float4 voronoi(float2 st)
{
    float cellIndex = 0, dist = 1e+9;
    float2 cellPos = 1e+5;

    [unroll]
    for (int i = 0; i < DATA_COUNT; i++)
    {
        float2 p = _CellState[i].xy;
        float2 q = st - p;
        float d = q.x * q.x + q.y * q.y;
        if (d < dist)
        {
            dist = d; cellPos = p; cellIndex = i;
        }
    }

    dist = 1e+5;

    [unroll]
    for (int j = 0; j < DATA_COUNT; j++)
    {
        if (cellIndex == j) continue;

        float2 p = _CellState[j].xy;
        float d = dot(st - (cellPos + p) * 0.5, normalize(cellPos - p));
        dist = min(dist, d);
    }

    float dataIndex = _CellState[cellIndex].z;
    float3 paletteColor = formal_palette(frac(dataIndex * 0.17));
    float3 color = paletteColor;

    float count = max(_StoryTexCount, 0);
    float useImage = step(0.0, dataIndex) * step(dataIndex, count - 0.5);
    int imageIndex = (int)clamp(floor(dataIndex + 0.5), 0, 7);
    float scale = max(_StoryTexScale, 1e-3);
    float2 uv = (st - cellPos) / (_Resolution * scale) + 0.5;
    float4 tex = sample_story_tex(imageIndex, uv);
    float3 imageColor = lerp(paletteColor, tex.rgb, tex.a);
    color = lerp(color, imageColor, useImage);
    float overlay = overlay_mask(st, cellPos, _CellState[cellIndex].w);
    overlay = saturate(overlay * _OverlayStrength * _OverlayEnabled);
    color = lerp(color, _OverlayColor.rgb, overlay);
    color = lerp(color, formal_palette(0.65), step(CELL_COUNT, cellIndex));

    float border = smoothstep(0, 13, dist);
    color = lerp(0.1, color, smoothstep(0.8 - 0.07, 0.8, border));
    color = lerp(1.0, color, smoothstep(0.5 - 0.07, 0.5, border));
    return float4(color, 1);
}

#endif
