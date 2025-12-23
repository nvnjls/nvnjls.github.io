/*
 * FancyScrollView (https://github.com/setchi/FancyScrollView)
 * Copyright (c) 2020 setchi
 * Licensed under MIT (https://github.com/setchi/FancyScrollView/blob/master/LICENSE)
 */

Shader "FancyScrollViewGallery/Voronoi"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _StoryTexCount ("Story Texture Count", Float) = 0
        _StoryTexScale ("Story Texture Scale", Float) = 0.5
        _OverlayEnabled ("Overlay Enabled", Float) = 1
        [Enum(None,0,Linework,1,Glow,2,Grain,3,Stripes,4,Dots,5)] _OverlayMode ("Overlay Mode", Float) = 1
        _OverlayStrength ("Overlay Strength", Range(0, 1)) = 1
        _OverlayScale ("Overlay Scale", Range(0.1, 4)) = 1
        _OverlayColor ("Overlay Color", Color) = (0, 0, 0, 1)
        _PaletteColorA ("Gradient Color 1", Color) = (0.10, 0.25, 0.45, 1)
        _PaletteColorB ("Gradient Color 2", Color) = (0.10, 0.45, 0.35, 1)
        _PaletteColorC ("Highlight Mix", Color) = (0.78, 0.90, 0.98, 1)
        [NoScaleOffset] _StoryTex0 ("Story Tex 0", 2D) = "white" {}
        [NoScaleOffset] _StoryTex1 ("Story Tex 1", 2D) = "white" {}
        [NoScaleOffset] _StoryTex2 ("Story Tex 2", 2D) = "white" {}
        [NoScaleOffset] _StoryTex3 ("Story Tex 3", 2D) = "white" {}
        [NoScaleOffset] _StoryTex4 ("Story Tex 4", 2D) = "white" {}
        [NoScaleOffset] _StoryTex5 ("Story Tex 5", 2D) = "white" {}
        [NoScaleOffset] _StoryTex6 ("Story Tex 6", 2D) = "white" {}
        [NoScaleOffset] _StoryTex7 ("Story Tex 7", 2D) = "white" {}

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    CGINCLUDE
    #include "UnityCG.cginc"
    #include "UnityUI.cginc"
    #include "../Common/Common.cginc"
    #include "Voronoi.hlsl"

    #pragma multi_compile __ UNITY_UI_CLIP_RECT
    #pragma multi_compile __ UNITY_UI_ALPHACLIP

    struct appdata_t
    {
        float4 vertex   : POSITION;
        float4 color    : COLOR;
        float2 texcoord : TEXCOORD0;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct v2f
    {
        float4 vertex   : SV_POSITION;
        fixed4 color    : COLOR;
        float2 uiCoord  : TEXCOORD0;
        float4 worldPosition : TEXCOORD1;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    sampler2D _MainTex;
    fixed4 _Color;
    fixed4 _TextureSampleAdd;
    float4 _ClipRect;
    float4 _MainTex_ST;

    v2f vert(appdata_t v)
    {
        v2f OUT;
        UNITY_SETUP_INSTANCE_ID(v);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
        OUT.worldPosition = v.vertex;
        OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);

        OUT.uiCoord = ui_coord(TRANSFORM_TEX(v.texcoord, _MainTex));

        OUT.color = v.color * _Color;
        return OUT;
    }

    fixed4 frag(v2f i) : SV_Target
    {
        half4 color = voronoi(i.uiCoord);

        color += _TextureSampleAdd;
        color *= i.color;

        #ifdef UNITY_UI_CLIP_RECT
        color.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
        #endif

        #ifdef UNITY_UI_ALPHACLIP
        clip(color.a - 0.001);
        #endif

        return color;
    }

    ENDCG

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            ENDCG
        }
    }
}
