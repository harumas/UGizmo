using Unity.Burst;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace UGizmo.Internal.Extension.Jobs
{
    [BurstCompile]
    internal unsafe struct CreateTextJob : IJobParallelFor
    {
        [NativeDisableUnsafePtrRestriction]
        [ReadOnly]
        public TextGlyphData* GizmoDataPtr;

        [NativeDisableUnsafePtrRestriction]
        [WriteOnly]
        public DrawData* Result;

        [BurstCompile]
        public void Execute([AssumeRange(0, int.MaxValue)] int index)
        {
            TextGlyphData* glyph = GizmoDataPtr + index;

            // DrawData stays a 3x4 matrix plus a color. These columns are the glyph center,
            // its scaled X axis, its scaled Z axis, and the packed atlas UVs.
            float4x4 matrix = new float4x4(
                new float4(glyph->Center, 0f),
                new float4(glyph->AxisX, 0f),
                new float4(glyph->AxisZ, 0f),
                new float4(glyph->PackedUvMin, glyph->PackedUvMax, 0f, 0f));

            Result[index] = new DrawData(matrix, glyph->Color);
        }
    }

    public readonly struct TextGlyphData
    {
        public readonly float3 Center;
        public readonly float3 AxisX;
        public readonly float3 AxisZ;
        public readonly float PackedUvMin;
        public readonly float PackedUvMax;
        public readonly Color Color;

        public TextGlyphData(float3 center, float3 axisX, float3 axisZ, float packedUvMin, float packedUvMax, Color color)
        {
            Center = center;
            AxisX = axisX;
            AxisZ = axisZ;
            PackedUvMin = packedUvMin;
            PackedUvMax = packedUvMax;
            Color = color;
        }

        public static float PackUv(float u, float v)
        {
            uint x = (uint)math.clamp(math.round(u * 65535f), 0f, 65535f);
            uint y = (uint)math.clamp(math.round(v * 65535f), 0f, 65535f);
            return math.asfloat(x | (y << 16));
        }
    }
}
