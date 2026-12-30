Shader "UGizmo/Text"
{
    Properties
    {
        _MainTex ("Font", 2D) = "white" {}
        _PxRange ("PxRange", Float) = 4
        // Greater by default, which is the long-standing look: occluded parts show through faintly.
        // UGizmos.depthTest switches this to Never so they are hidden instead.
        [HideInInspector] _ZTestOccluded ("ZTestOccluded", Float) = 5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent" "Queue" = "Transparent"
        }

        Pass
        {
            Cull Off
            ZTest LEqual
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Offset -1, -1

            Lighting Off
            Fog
            {
                Mode Off
            }

            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "UGizmoText.cginc"

            Varyings vert(Attributes IN, uint instanceID : SV_InstanceID)
            {
                return TextVert(IN, instanceID);
            }

            half4 frag(Varyings v) : SV_Target
            {
                return TextFrag(v, 1);
            }
            ENDCG
        }

        Pass
        {
            Cull Off
            ZTest [_ZTestOccluded]
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Offset -1, -1

            Lighting Off
            Fog
            {
                Mode Off
            }

            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "UGizmoText.cginc"

            Varyings vert(Attributes IN, uint instanceID : SV_InstanceID)
            {
                return TextVert(IN, instanceID);
            }

            half4 frag(Varyings v) : SV_Target
            {
                return TextFrag(v, 0.3);
            }
            ENDCG
        }
    }
}
