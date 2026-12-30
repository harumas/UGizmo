using System.Runtime.CompilerServices;
using UGizmo.Internal;
using UGizmo.Internal.Extension;
using UGizmo.Internal.Extension.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Plane = UGizmo.Internal.Extension.Plane;

namespace UGizmo
{
    public static partial class UGizmos
    {
        private static readonly LineData[] wireLineBuffer = new LineData[2049];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawPlaneCore(float3 position, quaternion rotation, float2 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new float3(size.x, 1f, size.y), color);
            Gizmo<Plane, PrimitiveData>.AddData(data, duration);
        }

        private static void DrawTextCore(float3 position, quaternion rotation, float size, string text, Color color, float duration)
        {
            if (string.IsNullOrEmpty(text) || size <= 0f)
            {
                return;
            }

            float3 right = math.mul(rotation, new float3(1f, 0f, 0f));
            float3 up = math.mul(rotation, new float3(0f, 1f, 0f));
            float3 lineOrigin = position;
            float3 pen = position;
            float lineHeight = TextGlyphTable.LineHeight * size;

            for (int i = 0; i < text.Length; i++)
            {
                char character = text[i];
                if (character == '\n')
                {
                    lineOrigin -= up * lineHeight;
                    pen = lineOrigin;
                    continue;
                }

                if (character == '\r')
                {
                    continue;
                }

                GlyphInfo glyph = TextGlyphTable.GetGlyph(character);
                if (!glyph.Present)
                {
                    continue;
                }

                if (glyph.Visible)
                {
                    float left = glyph.PlaneLeft * size;
                    float rightEdge = glyph.PlaneRight * size;
                    float bottom = glyph.PlaneBottom * size;
                    float top = glyph.PlaneTop * size;
                    float3 center = pen + right * ((left + rightEdge) * 0.5f) + up * ((bottom + top) * 0.5f);
                    var data = new TextGlyphData(
                        center,
                        right * (rightEdge - left),
                        up * (top - bottom),
                        TextGlyphData.PackUv(glyph.UvMinX, glyph.UvMinY),
                        TextGlyphData.PackUv(glyph.UvMaxX, glyph.UvMaxY),
                        color);
                    Gizmo<Text, TextGlyphData>.AddData(data, duration);
                }

                pen += right * (glyph.Advance * size);
            }
        }

        private static void DrawCameraFacingText(Camera camera, float3 anchor, string text, Color color, float duration)
        {
            float textSize = FacingTextSize(camera, anchor);
            if (textSize <= 0f)
            {
                return;
            }

            quaternion rotation = quaternion.LookRotationSafe(camera.transform.forward, camera.transform.up);
            float width = 0f;
            float bottom = 0f;
            float top = 0f;
            bool anyVisible = false;
            for (int i = 0; i < text.Length; i++)
            {
                char character = text[i];
                if (character == '\n' || character == '\r')
                {
                    continue;
                }

                GlyphInfo glyph = TextGlyphTable.GetGlyph(character);
                if (!glyph.Present)
                {
                    continue;
                }

                width += glyph.Advance;
                if (!glyph.Visible)
                {
                    continue;
                }

                if (!anyVisible || glyph.PlaneBottom < bottom)
                {
                    bottom = glyph.PlaneBottom;
                }

                if (!anyVisible || glyph.PlaneTop > top)
                {
                    top = glyph.PlaneTop;
                }

                anyVisible = true;
            }

            float mid = anyVisible ? (bottom + top) * 0.5f : 0f;
            float3 right = math.mul(rotation, new float3(1f, 0f, 0f));
            float3 up = math.mul(rotation, new float3(0f, 1f, 0f));
            float3 origin = anchor - right * (width * textSize * 0.5f) - up * (mid * textSize);
            DrawTextCore(origin, rotation, textSize, text, color, duration);
        }

        private static float FacingTextSize(Camera camera, float3 anchor)
        {
            const float pixels = 16f;
            int height = camera.pixelHeight;
            if (height <= 0)
            {
                return 0f;
            }

            if (camera.orthographic)
            {
                return pixels * (camera.orthographicSize * 2f) / height;
            }

            float distance = math.length((float3)camera.transform.position - anchor);
            return pixels * (2f * distance * math.tan(math.radians(camera.fieldOfView * 0.5f))) / height;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWirePlaneCore(float3 position, quaternion rotation, float2 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(size.x, 1f, size.y), color);
            PreparableGizmo<WirePlane, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawTriangleCore(float3 position, quaternion rotation, float2 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(size.x, size.y, 1f), color);
            Gizmo<Triangle, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireTriangleCore(float3 position, quaternion rotation, float2 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(size.x, 1f, size.y), color);
            PreparableGizmo<WireTriangle, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawSphereCore(float3 position, quaternion rotation, float radius, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(radius, radius, radius), color);
            Gizmo<Sphere, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawCircleCore(float3 position, quaternion rotation, float radius, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(radius, 1f, radius), color);
            Gizmo<Circle, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireCircleCore(float3 position, quaternion rotation, float radius, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(radius, 1f, radius), color);
            Gizmo<WireCircle, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawSectorCore(float3 position, quaternion rotation, float radius, float angleRad, Color color, int segments, float duration)
        {
            segments = math.max(1, segments);
            var data = new Sector2dData(position, rotation, radius, angleRad, color, segments);
            PreparableGizmo<Sector2d, Sector2dData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireSectorCore(float3 position, quaternion rotation, float radius, float angleRad, Color color, int segments, float duration)
        {
            segments = math.max(1, segments);
            var data = new Sector2dData(position, rotation, radius, angleRad, color, segments);
            PreparableGizmo<WireSector2d, Sector2dData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireSphereCore(float3 position, quaternion rotation, float radius, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new Vector3(radius, radius, radius), color);
            Gizmo<WireSphere, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawCapsuleCore(float3 center, float3 upAxis, float height, float radius, Color color, float duration)
        {
            var data = new CapsuleData(center, upAxis, height, radius, color);
            PreparableGizmo<Capsule, CapsuleData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireCapsuleCore(float3 center, float3 upAxis, float height, float radius, Color color, float duration)
        {
            var data = new CapsuleData(center, upAxis, height, radius, color);
            PreparableGizmo<WireCapsule, CapsuleData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawCapsule2DCore(float3 center, quaternion rotation, float height, float radius, Color color, float duration)
        {
            var data = new Capsule2dData(center, rotation, height, radius, color);
            PreparableGizmo<Capsule2d, Capsule2dData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireCapsule2DCore(float3 center, quaternion rotation, float height, float radius, Color color, float duration)
        {
            var data = new Capsule2dData(center, rotation, height, radius, color);
            PreparableGizmo<WireCapsule2d, Capsule2dData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawConeCore(float3 origin, float3 direction, float distance, float angle, Color color, float duration)
        {
            var data = new ConeData(origin, direction, distance, angle, color);
            Gizmo<Cone, ConeData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireConeCore(float3 origin, float3 direction, float distance, float angle, Color color, float duration)
        {
            var data = new ConeData(origin, direction, distance, angle, color);
            PreparableGizmo<WireCone, ConeData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawPointCore(float3 position, quaternion rotation, float radius, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, new float3(radius, radius, radius), color);
            Gizmo<Point, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireLineCore(float3 from, float3 to, Color color, float duration)
        {
            var data = new LineData(from, to, color);
            Gizmo<WireLine, LineData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void DrawWireLineRangeCore(LineData* data, int length, float duration)
        {
            Gizmo<WireLine, LineData>.AddDataRange(data, length, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawCubeCore(float3 position, quaternion rotation, float3 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, size, color);
            Gizmo<Cube, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireCubeCore(float3 position, quaternion rotation, float3 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, size, color);
            Gizmo<WireCube, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireCylinderCore(float3 center, float3 upAxis, float height, float radius, Color color, float duration)
        {
            var data = new CapsuleData(center, upAxis, height, radius, color);
            PreparableGizmo<WireCylinder, CapsuleData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawCylinderCore(float3 position, quaternion rotation, float3 size, Color color, float duration)
        {
            var data = new PrimitiveData(position, rotation, size, color);
            Gizmo<Cylinder, PrimitiveData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawFrustumCore(
            float3 center,
            Quaternion rotation,
            float fov,
            float farClipPlane,
            float nearClipPlane,
            float aspect,
            Color color,
            float duration)
        {
            var data = new FrustumData(center, rotation, fov, farClipPlane, nearClipPlane, aspect, color);
            PreparableGizmo<Frustum, FrustumData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawArrowCore(float3 from, float3 to, Color color, float headLength, float width, float duration)
        {
            var data = new ArrowData(from, to, color, headLength, width);
            PreparableGizmo<Arrow, ArrowData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawArrow2dCore(float3 from, float3 to, float3 normal, Color color, float headLength, float width, float duration)
        {
            var data = new Arrow2dData(from, to, normal, color, headLength, width);
            PreparableGizmo<Arrow2d, Arrow2dData>.AddData(data, duration);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void DrawWireArrow2dCore(float3 from, float3 to, float3 normal, Color color, float headLength, float headWidth, float duration)
        {
            var data = new WireArrow2dData(from, to, normal, color, headLength, headWidth);
            PreparableGizmo<WireArrow2d, WireArrow2dData>.AddData(data, duration);
        }
    }
}