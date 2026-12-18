using System;
using System.Runtime.InteropServices;
using UGizmo.Internal;
using UGizmo.Internal.Extension.Jobs;
using Unity.Burst;
using Unity.Mathematics;
using UnityEngine;
using GizmoUtility = UGizmo.Internal.Utility.GizmoUtility;
using AssetUtility = UGizmo.Internal.Utility.AssetUtility;
using Conditional = System.Diagnostics.ConditionalAttribute;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace UGizmo
{
    [BurstCompile]
    public static partial class UGizmos
    {
        /// <summary>
        /// Set to false to disable all UGizmo tracking and rendering.
        /// </summary>
        public static bool enabled { get; set; } = true;

        /// <summary>
        /// Set to true to make gizmos respect scene depth. Occluded parts are drawn
        /// faintly instead of always rendering on top.
        /// </summary>
        public static bool depthTest
        {
            get => depthTestValue;
            set
            {
                depthTestValue = value;
                AssetUtility.ApplyDepthTest(value);
            }
        }

        private static bool depthTestValue;

        /// <summary>
        /// Subscribe to draw gizmos from inside the render loop. Fires once per frame, in time
        /// for the gizmos to be rendered by every camera (including the SceneView camera in edit
        /// mode). Works in all render pipelines (Built-in, URP, HDRP). Prefer this over
        /// MonoBehaviour.OnDrawGizmos, which is not supported in the Built-in Render Pipeline.
        /// The argument is the camera that drives rendering for the current frame.
        /// </summary>
        public static event Action<Camera> OnDraw;

        internal static void InvokeOnDraw(Camera camera)
        {
            OnDraw?.Invoke(camera);
        }

        private static readonly Color trueColor = new Color(0.12f, 0.75f, 1f, 1f);
        private static readonly Color trueDarkColor = new Color(0.09f, 0.32f, 0.72f);
        private static readonly Color falseColor = new Color(1f, 0.09f, 0.12f, 1f);
        private static readonly Color falseDarkColor = new Color(1f, 0.05f, 0.11f);
        private static readonly Color invalidColor = new Color(0.19f, 0.18f, 0.18f, 0.22f);
        private static readonly float pointRadius = 0.08f;
        private static readonly float alphaRate = 0.3f;

        private static Camera GetFacingCamera()
        {
            // Camera.current is set while a camera is rendering (incl. OnDrawGizmos),
            // so it returns the per-camera context in split-screen / multi-camera setups.
            // Fall back to Camera.main for calls made outside the render loop (e.g. Update).
            Camera camera = Camera.current;
            if (camera != null) return camera;
            return Camera.main;
        }

        #region Primitive

        /// <summary>
        /// Draw a solid sphere.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawSphere(Vector3 center, float radius, Color color, float duration = 0f)
        {
            DrawSphereCore(center, Quaternion.identity, radius, color, duration);
        }

        /// <summary>
        /// Draw a wire sphere.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireSphere(Vector3 center, float radius, Color color, float duration = 0f)
        {
            DrawWireSphereCore(center, Quaternion.identity, radius, color, duration);
        }

        /// <summary>
        /// Draw a wire sphere with rotation.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="rotation"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireSphere(Vector3 center, Quaternion rotation, float radius, Color color, float duration = 0f)
        {
            DrawWireSphereCore(center, rotation, radius, color, duration);
        }

        /// <summary>
        /// Draw a solid cube.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCube(Vector3 center, Quaternion rotation, Vector3 size, Color color, float duration = 0f)
        {
            DrawCubeCore(center, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw a solid cube.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCube(Vector3 center, Quaternion rotation, Vector3 size, Color color, float duration = 0f)
        {
            DrawWireCubeCore(center, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw a solid capsule.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCapsule(Vector3 position, Quaternion rotation, Vector3 scale, Color color, float duration = 0f)
        {
            DrawCapsuleCore(position, rotation * Vector3.up, scale.y, math.max(scale.x, scale.z), color, duration);
        }

        /// <summary>
        /// Draw a solid capsule with upAxis.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="upAxis"></param>
        /// <param name="height"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCapsule(Vector3 center, Vector3 upAxis, float height, float radius, Color color, float duration = 0f)
        {
            DrawCapsuleCore(center, upAxis, height, radius, color, duration);
        }

        /// <summary>
        /// Draw a solid capsule extending from point1 to point2.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCapsule(Vector3 point1, Vector3 point2, float radius, Color color, float duration = 0f)
        {
            float3 diff = point2 - point1;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            DrawCapsuleCore((float3)point1 + diff * 0.5f, normal, length + radius * 2f, radius, color, duration);
        }

        /// <summary>
        /// Draw a wire capsule.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCapsule(Vector3 position, Quaternion rotation, Vector3 scale, Color color, float duration = 0f)
        {
            DrawWireCapsuleCore(position, rotation * Vector3.up, scale.y, math.max(scale.x, scale.z), color, duration);
        }

        /// <summary>
        /// Draw a wire capsule with upAxis.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="upAxis"></param>
        /// <param name="height"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCapsule(Vector3 center, Vector3 upAxis, float height, float radius, Color color, float duration = 0f)
        {
            DrawWireCapsuleCore(center, upAxis, height, radius, color, duration);
        }

        /// <summary>
        /// Draw a wire capsule extending from point1 to point2.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCapsule(Vector3 point1, Vector3 point2, float radius, Color color, float duration = 0f)
        {
            float3 diff = point2 - point1;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            DrawWireCapsuleCore((float3)point1 + diff * 0.5f, normal, length + radius * 2f, radius, color, duration);
        }

        /// <summary>
        /// Draw a solid cylinder.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCylinder(Vector3 position, Quaternion rotation, Vector3 scale, Color color, float duration = 0f)
        {
            DrawCylinderCore(position, rotation, scale, color, duration);
        }

        /// <summary>
        /// Draw a solid cylinder extending from point1 to point2.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCylinder(Vector3 point1, Vector3 point2, float radius, Color color, float duration = 0f)
        {
            float3 diff = point2 - point1;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            GizmoUtility.FromUpToRotation(normal, out quaternion rotation);
            DrawCylinderCore(point1 * diff * 0.5f, rotation, new float3(radius * 2f, length, radius * 2f), color, duration);
        }

        /// <summary>
        /// Draw a wire cylinder.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCylinder(Vector3 position, Quaternion rotation, Vector3 scale, Color color, float duration = 0f)
        {
            DrawWireCylinderCore(position, rotation * Vector3.up, scale.y, math.max(scale.x, scale.z), color, duration);
        }

        /// <summary>
        /// Draw a wire cylinder extending from point1 to point2.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCylinder(Vector3 point1, Vector3 point2, float radius, Color color, float duration = 0f)
        {
            float3 diff = point2 - point1;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            DrawWireCylinderCore((float3)point1 + diff * 0.5f, normal, length + radius * 2f, radius, color, duration);
        }

        /// <summary>
        /// Draw a solid cone.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCone(Vector3 position, Quaternion rotation, Vector3 scale, Color color, float duration = 0f)
        {
            float maxX = math.max(scale.x, scale.y) * 0.5f;
            DrawConeCore(position, rotation * Vector3.forward, scale.z, math.atan2(maxX, scale.z), color, duration);
        }

        /// <summary>
        /// Draw a solid cone with direction.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="direction"></param>
        /// <param name="distance"></param>
        /// <param name="angle"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCone(float3 origin, float3 direction, float distance, float angle, Color color, float duration = 0f)
        {
            DrawConeCore(origin, direction, distance, angle, color, duration);
        }

        /// <summary>
        /// Draw a wire cone.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="scale"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCone(Vector3 position, Quaternion rotation, Vector3 scale, Color color, float duration = 0f)
        {
            float maxX = math.max(scale.x, scale.y) * 0.5f;
            DrawWireConeCore(position, rotation * Vector3.forward, scale.z, math.atan2(maxX, scale.z), color, duration);
        }

        /// <summary>
        /// Draw a wire cone with direction.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="direction"></param>
        /// <param name="distance"></param>
        /// <param name="angle"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCone(float3 origin, float3 direction, float distance, float angle, Color color, float duration = 0f)
        {
            DrawWireConeCore(origin, direction, distance, angle, color, duration);
        }

        /// <summary>
        /// Draw a plane.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawPlane(Vector3 position, Quaternion rotation, Vector2 size, Color color, float duration = 0f)
        {
            DrawPlaneCore(position, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw text on the local XY plane. <paramref name="size"/> is the em height in world units.
        /// Supports printable ASCII. A line feed starts a new line.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawText(string text, Vector3 position, Quaternion rotation, float size, Color color, float duration = 0f)
        {
            DrawTextCore(position, rotation, size, text, color, duration);
        }

        /// <summary>
        /// Draw a wireframe plane.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWirePlane(Vector3 position, Quaternion rotation, Vector2 size, Color color, float duration = 0f)
        {
            DrawWirePlaneCore(position, rotation, size, color, duration);
        }

        #endregion

        #region Primitive2D

        /// <summary>
        /// Draw a 2D circle.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCircle2D(Vector3 position, Quaternion rotation, float radius, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate90X(rotation, out quaternion result);
            DrawCircleCore(position, result, radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D circle oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCircle2D(Vector3 position, float radius, Color color, float duration = 0f)
        {
            DrawCircleCore(position, GizmoUtility.GetRotate90X(), radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire circle.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCircle2D(Vector3 position, Quaternion rotation, float radius, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate90X(rotation, out quaternion result);
            DrawWireCircleCore(position, result, radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire circle oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCircle2D(Vector3 position, float radius, Color color, float duration = 0f)
        {
            DrawWireCircleCore(position, GizmoUtility.GetRotate90X(), radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D sector (pie slice).
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation">Base rotation</param>
        /// <param name="radius"></param>
        /// <param name="angle">Sweep angle in radians</param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawSector2D(Vector3 position, Quaternion rotation, float radius, float angle, Color color, int segments = 16, float duration = 0f)
        {
            DrawSectorCore(position, rotation, radius, angle, color, segments, duration);
        }

        /// <summary>
        /// Draw a 2D sector (pie slice) oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="radius"></param>
        /// <param name="angle">Sweep angle in radians</param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawSector2D(Vector3 position, float radius, float angle, Color color, int segments = 16, float duration = 0f)
        {
            DrawSectorCore(position, quaternion.identity, radius, angle, color, segments, duration);
        }

        /// <summary>
        /// Draw a 2D wire sector.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation">Base rotation</param>
        /// <param name="radius"></param>
        /// <param name="angle">Sweep angle in radians</param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireSector2D(Vector3 position, Quaternion rotation, float radius, float angle, Color color, int segments = 16, float duration = 0f)
        {
            DrawWireSectorCore(position, rotation, radius, angle, color, segments, duration);
        }

        /// <summary>
        /// Draw a 2D wire sector oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="radius"></param>
        /// <param name="angle">Sweep angle in radians</param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireSector2D(Vector3 position, float radius, float angle, Color color, int segments = 16, float duration = 0f)
        {
            DrawWireSectorCore(position, quaternion.identity, radius, angle, color, segments, duration);
        }

        /// <summary>
        /// Draw a 2D box.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawBox2D(Vector3 position, Quaternion rotation, Vector2 size, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate90X(rotation, out quaternion result);
            DrawPlaneCore(position, result, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D box oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawBox2D(Vector3 position, float angle, Vector2 size, Color color, float duration = 0f)
        {
            GizmoUtility.PlaneToQuad(angle, out quaternion rotation);
            DrawPlaneCore(position, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire box.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireBox2D(Vector3 position, Quaternion rotation, Vector2 size, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate90X(rotation, out quaternion result);
            DrawWirePlaneCore(position, result, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire box oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireBox2D(Vector3 position, float angle, Vector2 size, Color color, float duration = 0f)
        {
            GizmoUtility.PlaneToQuad(angle, out quaternion rotation);
            DrawWirePlaneCore(position, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D triangle.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawTriangle2D(Vector3 position, Quaternion rotation, Vector2 size, Color color, float duration = 0f)
        {
            DrawTriangleCore(position, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D triangle oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawTriangle2D(Vector3 position, float angle, Vector2 size, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate2D(angle, out quaternion to);
            DrawTriangleCore(position, to, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire triangle.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireTriangle2D(Vector3 position, Quaternion rotation, Vector2 size, Color color, float duration = 0f)
        {
            DrawWireTriangleCore(position, rotation, size, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire triangle oriented in the z direction.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="angle"></param>
        /// <param name="size"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireTriangle2D(Vector3 position, float angle, Vector2 size, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate2D(angle, out quaternion to);
            DrawWireTriangleCore(position, to, size, color, duration);
        }

        /// <summary>
        /// Draw a wire triangle connecting the three points.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="point3"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireTriangle2D(Vector3 point1, Vector3 point2, Vector3 point3, Color color, float duration = 0f)
        {
            DrawWireLineCore(point1, point2, color, duration);
            DrawWireLineCore(point2, point3, color, duration);
            DrawWireLineCore(point3, point1, color, duration);
        }

        /// <summary>
        /// Draw a 2D capsule.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="rotation"></param>
        /// <param name="height"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCapsule2D(Vector3 center, Quaternion rotation, float height, float radius, Color color, float duration = 0f)
        {
            DrawCapsule2DCore(center, rotation, height, radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D capsule oriented in the z direction.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="angle"></param>
        /// <param name="height"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCapsule2D(Vector3 center, float angle, float height, float radius, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate2D(angle, out quaternion to);
            DrawCapsule2DCore(center, to, height, radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire capsule.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="rotation"></param>
        /// <param name="height"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCapsule2D(Vector3 center, Quaternion rotation, float height, float radius, Color color, float duration = 0f)
        {
            DrawWireCapsule2DCore(center, rotation, height, radius, color, duration);
        }

        /// <summary>
        /// Draw a 2D wire capsule oriented in the z direction.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="angle"></param>
        /// <param name="height"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireCapsule2D(Vector3 center, float angle, float height, float radius, Color color, float duration = 0f)
        {
            GizmoUtility.Rotate2D(angle, out quaternion to);
            DrawWireCapsule2DCore(center, to, height, radius, color, duration);
        }

        #endregion

        #region Utility

        /// <summary>
        /// Draw points. This is drawn in the foreground.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="radius"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawPoint(Vector3 position, float radius, Color color, float duration = 0f)
        {
            DrawPointCore(position, Quaternion.identity, radius, color, duration);
        }

        /// <summary>
        /// Draws a line starting at from towards to.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawLine(Vector3 from, Vector3 to, Color color, float duration = 0f)
        {
            DrawWireLineCore(from, to, color, duration);
        }

        /// <summary>
        /// Draws multiple lines between pairs of points. 
        /// </summary>
        /// <param name="points"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static unsafe void DrawLineList(ReadOnlySpan<Vector3> points, Color color, float duration = 0f)
        {
            if (points.Length / 2 > wireLineBuffer.Length - 1)
            {
                throw new ArgumentOutOfRangeException(nameof(points.Length), $"Length must be in the range of 0 to {wireLineBuffer.Length - 1}.");
            }

            fixed (float3* ptr = MemoryMarshal.Cast<Vector3, float3>(points))
            {
                fixed (LineData* destination = wireLineBuffer)
                {
                    WriteLineBufferList_Burst(ptr, destination, points.Length, (float4*)&color);
                }
            }

            fixed (LineData* ptr = wireLineBuffer)
            {
                DrawWireLineRangeCore(ptr, points.Length / 2, duration);
            }
        }

        /// <summary>
        /// Draws a line between each point in the supplied span.
        /// </summary>
        /// <param name="points"></param>
        /// <param name="loop"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static unsafe void DrawLineStrip(ReadOnlySpan<Vector3> points, bool loop, Color color, float duration = 0f)
        {
            if (points.Length > wireLineBuffer.Length - 1)
            {
                throw new ArgumentOutOfRangeException(nameof(points.Length), $"Length must be in the range of 0 to {wireLineBuffer.Length - 1}.");
            }

            fixed (float3* ptr = MemoryMarshal.Cast<Vector3, float3>(points))
            {
                fixed (LineData* destination = wireLineBuffer)
                {
                    WriteLineBufferStrip_Burst(ptr, destination, points.Length, loop, (float4*)&color);
                }
            }

            fixed (LineData* ptr = wireLineBuffer)
            {
                DrawWireLineRangeCore(ptr, points.Length, duration);
            }
        }

        [BurstCompile]
        private static unsafe void WriteLineBufferList_Burst(float3* points, LineData* destination, int count, float4* color)
        {
            for (int i = 0; i < count / 2; i++)
            {
                destination[i] = new LineData(points[i * 2], points[i * 2 + 1], *(Color*)color);
            }
        }

        [BurstCompile]
        private static unsafe void WriteLineBufferStrip_Burst(float3* points, LineData* destination, int count, bool loop, float4* color)
        {
            for (int i = 0; i < count; i++)
            {
                destination[i] = new LineData(points[i], points[i + 1], *(Color*)color);
            }

            if (loop)
            {
                destination[count-1] = new LineData(points[count - 1], points[0], *(Color*)color);
            }
        }

        ///  <summary>
        /// 	Draws a ray starting at from to from + direction.
        ///  </summary>
        ///  <param name="from"></param>
        ///  <param name="direction"></param>
        ///  <param name="color"></param>
        ///  <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawRay(Vector3 from, Vector3 direction, Color color, float duration = 0f)
        {
            DrawWireLineCore(from, from + direction, color, duration);
        }

        /// <summary>
        /// Draw a ray.
        /// </summary>
        /// <param name="ray"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawRay(Ray ray, Color color, float duration = 0f)
        {
            DrawWireLineCore(ray.origin, ray.origin + ray.direction, color, duration);
        }

        /// <summary>
        /// Draw a camera frustum.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="rotation"></param>
        /// <param name="fov"></param>
        /// <param name="farClipPlane"></param>
        /// <param name="nearClipPlane"></param>
        /// <param name="aspect"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawFrustum(
            Vector3 center,
            Quaternion rotation,
            float fov,
            float farClipPlane,
            float nearClipPlane,
            float aspect,
            Color color,
            float duration = 0f)
        {
            DrawFrustumCore(center, rotation, fov, farClipPlane, nearClipPlane, aspect, color, duration);
        }

        /// <summary>
        /// Draw a camera frustum.
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        /// <exception cref="ArgumentNullException"></exception>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawFrustum(Camera camera, Color color, float duration = 0f)
        {
            if (camera == null)
            {
                throw new ArgumentNullException(camera.ToString());
            }

            DrawFrustumCore(
                camera.transform.position,
                camera.transform.rotation,
                camera.fieldOfView,
                camera.farClipPlane,
                camera.nearClipPlane,
                camera.aspect,
                color,
                duration);
        }


        /// <summary>
        /// Draws a distance starting at from towards to.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="color"></param>
        /// <param name="headLength"></param>
        /// <param name="headWidth"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawDistance(Vector3 from, Vector3 to, Color color, float headLength = 0.5f, float headWidth = 0.3f, float duration = 0f)
        {
            Camera camera = GetFacingCamera();
            if (camera == null) return;
            float3 diff = to - from;
            float3 center = (float3)from + diff * 0.5f;
            float3 camDiff = (float3)camera.transform.position - center;

            float3 camNormal = math.normalizesafe(camDiff, new float3(0f, 0f, 1f));

            DrawWireArrow2dCore(center, from, camNormal, color, headLength, headWidth, duration);
            DrawWireArrow2dCore(center, to, camNormal, color, headLength, headWidth, duration);

#if UNITY_EDITOR
            if (enabled)
            {
                float3 textNormal = math.normalizesafe(math.cross(camNormal, diff), new float3(0f, 0f, 1f));

                GUIStyle skinLabel = GUI.skin.label;
                TextAnchor original = skinLabel.alignment;
                skinLabel.alignment = TextAnchor.MiddleCenter;
                Handles.Label(center + textNormal * 0.2f, math.length(diff).ToString("0.00"), skinLabel);
                skinLabel.alignment = original;
            }
#endif
        }

        /// <summary>
        /// Draw a line with interval.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="interval"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawMeasure(Vector3 from, Vector3 to, float interval, Color color, float duration = 0f)
        {
            Camera camera = GetFacingCamera();
            if (camera == null) return;
            float3 a = from;
            float3 b = to;
            float3 diff = to - from;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);

            float3 cross = math.normalizesafe(math.cross(camera.transform.forward, normal));

            float3 offset = cross * 0.5f;
            DrawWireLineCore(a, b, color, duration);
            DrawWireLineCore(a + offset, a - offset, color, duration);
            DrawWireLineCore(b + offset, b - offset, color, duration);

            int count = (int)(length / interval);
            float3 intervalOffset = normal * interval;
            offset = cross * 0.3f;
            for (int i = 0; i < count; i++)
            {
                a += intervalOffset;
                DrawWireLineCore(a + offset, a - offset, color, duration);
            }
        }

        #endregion

        #region Arrow

        /// <summary>
        /// Draws a solid arrow starting at from towards to.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="color"></param>
        /// <param name="headLength"></param>
        /// <param name="width"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawArrow(Vector3 from, Vector3 to, Color color, float headLength = 0.5f, float width = 0.3f, float duration = 0f)
        {
            DrawArrowCore(from, to, color, headLength, width, duration);
        }

        /// <summary>
        /// Draws a 2D arrow always facing the given normal.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="normal"></param>
        /// <param name="color"></param>
        /// <param name="headLength"></param>
        /// <param name="width"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawArrow2d(
            Vector3 from,
            Vector3 to,
            Vector3 normal,
            Color color,
            float headLength = 0.5f,
            float width = 0.3f,
            float duration = 0f)
        {
            DrawArrow2dCore(from, to, normal, color, headLength, width, duration);
        }

        /// <summary>
        /// Draws a 2D front-facing arrow.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="color"></param>
        /// <param name="headLength"></param>
        /// <param name="width"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawFacingArrow2d(Vector3 from, Vector3 to, Color color, float headLength = 0.5f, float width = 0.3f, float duration = 0f)
        {
            Camera camera = GetFacingCamera();
            if (camera == null) return;
            float3 position = from + (to - from) * 0.5f;
            float3 normal = math.normalizesafe((float3)camera.transform.position - position, new float3(0f, 0f, 1f));

            DrawArrow2dCore(from, to, normal, color, headLength, width, duration);
        }

        /// <summary>
        /// Draws a 2D wire arrow always facing the given normal.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="normal"></param>
        /// <param name="color"></param>
        /// <param name="headLength"></param>
        /// <param name="headWidth"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawWireArrow(
            Vector3 from,
            Vector3 to,
            Vector3 normal,
            Color color,
            float headLength = 0.5f,
            float headWidth = 0.3f,
            float duration = 0f)
        {
            DrawWireArrow2dCore(from, to, normal, color, headLength, headWidth, duration);
        }

        /// <summary>
        /// Draws a 2D wire front-facing arrow.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="color"></param>
        /// <param name="headLength"></param>
        /// <param name="headWidth"></param>
        /// <param name="duration"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawFacingWireArrow(
            Vector3 from,
            Vector3 to,
            Color color,
            float headLength = 0.5f,
            float headWidth = 0.3f,
            float duration = 0f)
        {
            Camera camera = GetFacingCamera();
            if (camera == null) return;
            float3 position = from + (to - from) * 0.5f;
            float3 normal = math.normalizesafe((float3)camera.transform.position - position, new float3(0f, 0f, 1f));

            DrawWireArrow2dCore(from, to, normal, color, headLength, headWidth, duration);
        }

        #endregion

        #region Physics

        /// <summary>
        /// Draws a raycast visualizer. Returns true if it hits something.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <param name="layerMask"></param>
        /// <param name="queryTriggerInteraction"></param>
        /// <returns></returns>
        public static bool Raycast(Vector3 origin,
            Vector3 direction,
            float maxDistance,
            int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            bool isHit = Physics.Raycast(origin, direction, out RaycastHit hitInfo, maxDistance, layerMask, queryTriggerInteraction);
            DrawRaycast(origin, direction, maxDistance, isHit, in hitInfo);
            return isHit;
        }

        /// <summary>
        /// Draw a raycast visualizer.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <param name="isHit"></param>
        /// <param name="hitInfo"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawRaycast(Vector3 origin, Vector3 direction, float maxDistance, bool isHit, in RaycastHit hitInfo)
        {
            DrawShapeCast(origin, direction, maxDistance, isHit, in hitInfo, out _);
        }

        /// <summary>
        /// Draws a linecast visualizer. Returns true if it hits something.
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="layerMask"></param>
        /// <param name="queryTriggerInteraction"></param>
        /// <returns></returns>
        public static bool Linecast(
            Vector3 start,
            Vector3 end,
            int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            float3 diff = end - start;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            return Raycast(start, normal, length, layerMask, queryTriggerInteraction);
        }

        /// <summary>
        /// Draws a linecast visualizer.
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="isHit"></param>
        /// <param name="hitInfo"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawLinecast(
            Vector3 start,
            Vector3 end,
            bool isHit,
            in RaycastHit hitInfo)
        {
            float3 diff = end - start;
            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            DrawShapeCast(start, normal, length, isHit, in hitInfo, out _);
        }

        /// <summary>
        /// Draws a SphereCast visualizer. Returns true if it hits something.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="radius"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <param name="layerMask"></param>
        /// <param name="queryTriggerInteraction"></param>
        /// <returns></returns>
        public static bool SphereCast(Vector3 origin,
            float radius,
            Vector3 direction,
            float maxDistance,
            int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            bool isHit = Physics.SphereCast(origin, radius, direction, out RaycastHit hitInfo, maxDistance, layerMask, queryTriggerInteraction);
            DrawSphereCast(origin, radius, direction, maxDistance, isHit, in hitInfo);
            return isHit;
        }

        /// <summary>
        /// Draws a SphereCast visualizer.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="radius"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <param name="isHit"></param>
        /// <param name="hitInfo"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawSphereCast(Vector3 origin,
            float radius,
            Vector3 direction,
            float maxDistance,
            bool isHit,
            in RaycastHit hitInfo)
        {
            Color color = isHit ? trueColor : falseColor;
            DrawShapeCast(origin, direction, maxDistance, isHit, in hitInfo, out Vector3 target);

            if (isHit)
            {
                DrawPoint(hitInfo.point, pointRadius, trueDarkColor);
            }

            DrawWireSphere(origin, radius, color);
            DrawWireSphere(target, radius, color);

            color.a *= alphaRate;
            DrawSphere(origin, radius, color);
            DrawSphere(target, radius, color);
        }

        /// <summary>
        /// Draws a BoxCast visualizer. Returns true if it hits something.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="halfExtents"></param>
        /// <param name="direction"></param>
        /// <param name="orientation"></param>
        /// <param name="maxDistance"></param>
        /// <param name="layerMask"></param>
        /// <param name="queryTriggerInteraction"></param>
        /// <returns></returns>
        public static bool BoxCast(Vector3 origin,
            Vector3 halfExtents,
            Vector3 direction,
            Quaternion orientation,
            float maxDistance,
            int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            bool isHit = Physics.BoxCast(origin, halfExtents, direction, out RaycastHit hitInfo, orientation, maxDistance, layerMask,
                queryTriggerInteraction);
            DrawBoxCast(origin, halfExtents, direction, orientation, maxDistance, isHit, in hitInfo);
            return isHit;
        }

        /// <summary>
        /// Draws a BoxCast visualizer.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="halfExtents"></param>
        /// <param name="direction"></param>
        /// <param name="orientation"></param>
        /// <param name="maxDistance"></param>
        /// <param name="isHit"></param>
        /// <param name="hitInfo"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawBoxCast(Vector3 origin,
            Vector3 halfExtents,
            Vector3 direction,
            Quaternion orientation,
            float maxDistance,
            bool isHit,
            in RaycastHit hitInfo)
        {
            Color color = isHit ? trueColor : falseColor;

            DrawShapeCast(origin, direction, maxDistance, isHit, in hitInfo, out Vector3 target);

            if (isHit)
            {
                DrawPoint(hitInfo.point, pointRadius, trueDarkColor);
            }

            Vector3 size = halfExtents * 2f;
            DrawWireCube(origin, orientation, size, color);
            DrawWireCube(target, orientation, size, color);

            color.a *= alphaRate;
            DrawCube(origin, orientation, size, color);
            DrawCube(target, orientation, size, color);
        }

        /// <summary>
        /// Draws a CapsuleCast visualizer. Returns true if it hits something.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="radius"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <param name="layerMask"></param>
        /// <param name="queryTriggerInteraction"></param>
        /// <returns></returns>
        public static bool CapsuleCast(
            Vector3 point1,
            Vector3 point2,
            float radius,
            Vector3 direction,
            float maxDistance,
            int layerMask = -5,
            QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
        {
            bool isHit = Physics.CapsuleCast(point1, point2, radius, direction, out RaycastHit hitInfo, maxDistance, layerMask,
                queryTriggerInteraction);
            DrawCapsuleCast(point1, point2, radius, direction, maxDistance, isHit, in hitInfo);
            return isHit;
        }

        /// <summary>
        /// Draws a CapsuleCast visualizer.
        /// </summary>
        /// <param name="point1"></param>
        /// <param name="point2"></param>
        /// <param name="radius"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <param name="isHit"></param>
        /// <param name="hitInfo"></param>
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD"), Conditional("UGIZMO")]
        public static void DrawCapsuleCast(Vector3 point1,
            Vector3 point2,
            float radius,
            Vector3 direction,
            float maxDistance,
            bool isHit,
            in RaycastHit hitInfo)
        {
            Color color = isHit ? trueColor : falseColor;
            float3 diff = point2 - point1;
            Vector3 origin = point1 + (Vector3)diff * 0.5f;

            DrawShapeCast(origin, direction, maxDistance, isHit, in hitInfo, out Vector3 target);

            if (isHit)
            {
                DrawPoint(hitInfo.point, pointRadius, trueDarkColor);
            }

            GizmoUtility.LengthAndNormalize(diff, out float length, out float3 normal);
            float height = length + radius * 2f;
            DrawWireCapsule(origin, normal, height, radius, color);
            DrawWireCapsule(target, normal, height, radius, color);

            color.a *= alphaRate;
            DrawCapsule(origin, normal, height, radius, color);
            DrawCapsule(target, normal, height, radius, color);
        }

        private static void DrawShapeCast(Vector3 origin, Vector3 direction, float maxDistance, bool isHit, in RaycastHit hitInfo, out Vector3 target)
        {
            Color color = isHit ? trueColor : falseColor;
            Color darkColor = isHit ? trueDarkColor : falseDarkColor;

            if (isHit)
            {
                Vector3 point = hitInfo.point;

                DrawFacingWireArrow(point, point + hitInfo.normal, color, 0.2f, 0.1f);
                DrawFacingWireArrow(origin, origin + direction * maxDistance, invalidColor, 0.2f, 0.1f);
            }

            target = origin + direction * (isHit ? hitInfo.distance : maxDistance);
            DrawFacingWireArrow(origin, target, color, 0.2f, 0.1f);
            DrawPoint(origin, pointRadius, darkColor);
            DrawPoint(target, pointRadius, darkColor);
        }

        #endregion

        #region Physics2D

        /// <summary>
        /// Draws a 2D raycast visualizer. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="direction"></param>
        /// <param name="distance"></param>
        /// <param name="layerMask"></param>
        /// <param name="minDepth"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        public static RaycastHit2D Raycast2D(
            Vector2 origin,
            Vector2 direction,
            float distance = float.PositiveInfinity,
            int layerMask = -1,
            float minDepth = float.MinValue,
            float maxDepth = float.MaxValue)
        {
            ContactFilter2D legacyFilter = CreateLegacyFilter(layerMask, minDepth, maxDepth);
            return Raycast2D(origin, direction, legacyFilter, distance);
        }

        /// <summary>
        /// Draws a 2D raycast visualizer with contact filter 2D. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="direction"></param>
        /// <param name="contactFilter2D"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public static RaycastHit2D Raycast2D(
            Vector2 origin,
            Vector2 direction,
            ContactFilter2D contactFilter2D,
            float distance = float.PositiveInfinity)
        {
            RaycastHit2D hitInfo = Physics2D.defaultPhysicsScene.Raycast(origin, direction, distance, contactFilter2D);
            bool isHit = hitInfo.collider != null;
            DrawShapeCast2D(origin, direction, distance, isHit, hitInfo, out _);
            return hitInfo;
        }

        /// <summary>
        /// Draws a 2D linecast visualizer. Returns RaycastHit2D.
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="distance"></param>
        /// <param name="layerMask"></param>
        /// <param name="minDepth"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        public static RaycastHit2D Linecast2D(
            Vector2 start,
            Vector2 end,
            float distance = float.PositiveInfinity,
            int layerMask = -1,
            float minDepth = float.MinValue,
            float maxDepth = float.MaxValue)
        {
            ContactFilter2D legacyFilter = CreateLegacyFilter(layerMask, minDepth, maxDepth);
            return Linecast2D(start, end, legacyFilter, distance);
        }

        /// <summary>
        /// Draws a 2D linecast visualizer with contact filter 2D. Returns RaycastHit2D.
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="contactFilter2D"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public static RaycastHit2D Linecast2D(
            Vector2 start,
            Vector2 end,
            ContactFilter2D contactFilter2D,
            float distance = float.PositiveInfinity)
        {
            RaycastHit2D hitInfo = Physics2D.defaultPhysicsScene.Linecast(start, end, contactFilter2D);
            bool isHit = hitInfo.collider != null;
            DrawShapeCast2D(start, end, distance, isHit, hitInfo, out _);
            return hitInfo;
        }

        /// <summary>
        /// Draws a 2D circlecast visualizer. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="radius"></param>
        /// <param name="direction"></param>
        /// <param name="distance"></param>
        /// <param name="layerMask"></param>
        /// <param name="minDepth"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        public static RaycastHit2D CircleCast2D(
            Vector2 origin,
            float radius,
            Vector2 direction,
            float distance = float.PositiveInfinity,
            int layerMask = -1,
            float minDepth = float.MinValue,
            float maxDepth = float.MaxValue)
        {
            ContactFilter2D legacyFilter = CreateLegacyFilter(layerMask, minDepth, maxDepth);
            return CircleCast2D(origin, radius, direction, legacyFilter, distance);
        }

        /// <summary>
        /// Draws a 2D circlecast visualizer with contact filter 2D. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="radius"></param>
        /// <param name="direction"></param>
        /// <param name="contactFilter2D"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public static RaycastHit2D CircleCast2D(
            Vector2 origin,
            float radius,
            Vector2 direction,
            ContactFilter2D contactFilter2D,
            float distance = float.PositiveInfinity)
        {
            RaycastHit2D hitInfo = Physics2D.defaultPhysicsScene.CircleCast(origin, radius, direction, distance, contactFilter2D);
            bool isHit = hitInfo.collider != null;

            DrawShapeCast2D(origin, direction, distance, isHit, hitInfo, out Vector2 target);

            Color color = isHit ? trueColor : falseColor;
            if (isHit)
            {
                DrawPoint(hitInfo.point, pointRadius, trueDarkColor);
            }

            DrawWireCircle2D(origin, radius, color);
            DrawWireCircle2D(target, radius, color);

            color.a *= alphaRate;
            DrawCircle2D(origin, radius, color);
            DrawCircle2D(target, radius, color);

            return hitInfo;
        }

        /// <summary>
        /// Draws a 2D boxcast visualizer. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="size"></param>
        /// <param name="angle"></param>
        /// <param name="direction"></param>
        /// <param name="distance"></param>
        /// <param name="layerMask"></param>
        /// <param name="minDepth"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        public static RaycastHit2D BoxCast2D(
            Vector2 origin,
            Vector2 size,
            float angle,
            Vector2 direction,
            float distance = float.PositiveInfinity,
            int layerMask = -1,
            float minDepth = float.MinValue,
            float maxDepth = float.MaxValue)
        {
            ContactFilter2D legacyFilter = CreateLegacyFilter(layerMask, minDepth, maxDepth);
            return BoxCast2D(origin, size, angle, direction, legacyFilter, distance);
        }

        /// <summary>
        /// Draws a 2D boxcast visualizer with contact filter 2D. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="size"></param>
        /// <param name="angle"></param>
        /// <param name="direction"></param>
        /// <param name="contactFilter2D"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public static RaycastHit2D BoxCast2D(
            Vector2 origin,
            Vector2 size,
            float angle,
            Vector2 direction,
            ContactFilter2D contactFilter2D,
            float distance = float.PositiveInfinity)
        {
            RaycastHit2D hitInfo = Physics2D.defaultPhysicsScene.BoxCast(origin, size, angle * Mathf.Rad2Deg, direction, distance, contactFilter2D);
            bool isHit = hitInfo.collider != null;

            DrawShapeCast2D(origin, direction, distance, isHit, hitInfo, out Vector2 target);

            Color color = isHit ? trueColor : falseColor;
            if (isHit)
            {
                DrawPoint(hitInfo.point, pointRadius, trueDarkColor);
            }

            DrawWireBox2D(origin, angle, size, color);
            DrawWireBox2D(target, angle, size, color);

            color.a *= alphaRate;
            DrawBox2D(origin, angle, size, color);
            DrawBox2D(target, angle, size, color);

            return hitInfo;
        }

        /// <summary>
        /// Draws a 2D Capsulecast2D visualizer. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="size"></param>
        /// <param name="angle"></param>
        /// <param name="capsuleDirection"></param>
        /// <param name="direction"></param>
        /// <param name="distance"></param>
        /// <param name="layerMask"></param>
        /// <param name="minDepth"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        public static RaycastHit2D CapsuleCast2D(
            Vector2 origin,
            Vector2 size,
            float angle,
            CapsuleDirection2D capsuleDirection,
            Vector2 direction,
            float distance = float.PositiveInfinity,
            int layerMask = -1,
            float minDepth = float.MinValue,
            float maxDepth = float.MaxValue)
        {
            ContactFilter2D legacyFilter = CreateLegacyFilter(layerMask, minDepth, maxDepth);
            return CapsuleCast2D(origin, size, angle, capsuleDirection, direction, legacyFilter, distance);
        }

        /// <summary>
        /// Draws a 2D Capsulecast2D visualizer with contact filter 2D. Returns RaycastHit2D.
        /// </summary>
        /// <param name="origin"></param>
        /// <param name="size"></param>
        /// <param name="angle"></param>
        /// <param name="capsuleDirection"></param>
        /// <param name="direction"></param>
        /// <param name="contactFilter2D"></param>
        /// <param name="distance"></param>
        /// <returns></returns>
        public static RaycastHit2D CapsuleCast2D(
            Vector2 origin,
            Vector2 size,
            float angle,
            CapsuleDirection2D capsuleDirection,
            Vector2 direction,
            ContactFilter2D contactFilter2D,
            float distance = float.PositiveInfinity)
        {
            RaycastHit2D hitInfo = Physics2D.defaultPhysicsScene.CapsuleCast(origin, size, capsuleDirection, angle * Mathf.Rad2Deg, direction,
                distance,
                contactFilter2D);
            bool isHit = hitInfo.collider != null;

            DrawShapeCast2D(origin, direction, distance, isHit, hitInfo, out Vector2 target);

            Color color = isHit ? trueColor : falseColor;
            if (isHit)
            {
                DrawPoint(hitInfo.point, pointRadius, trueDarkColor);
            }

            float radius = (capsuleDirection == CapsuleDirection2D.Vertical ? size.x : size.y) * 0.5f;
            float height = (capsuleDirection == CapsuleDirection2D.Vertical ? size.y : size.x);
            DrawWireCapsule2D(origin, angle, height, radius, color);
            DrawWireCapsule2D(target, angle, height, radius, color);

            color.a *= alphaRate;
            DrawCapsule2D(origin, angle, height, radius, color);
            DrawCapsule2D(target, angle, height, radius, color);

            return hitInfo;
        }

        private static ContactFilter2D CreateLegacyFilter(
            int layerMask,
            float minDepth,
            float maxDepth)
        {
            ContactFilter2D legacyFilter = new ContactFilter2D();
            legacyFilter.useTriggers = Physics2D.queriesHitTriggers;
            legacyFilter.SetLayerMask((LayerMask)layerMask);
            legacyFilter.SetDepth(minDepth, maxDepth);
            return legacyFilter;
        }

        private static void DrawShapeCast2D(
            Vector2 origin,
            Vector2 direction,
            float maxDistance,
            bool isHit,
            in RaycastHit2D hitInfo,
            out Vector2 target)
        {
            Color color = isHit ? trueColor : falseColor;
            Color darkColor = isHit ? trueDarkColor : falseDarkColor;

            if (isHit)
            {
                Vector2 point = hitInfo.point;

                DrawFacingWireArrow(point, point + hitInfo.normal * 0.5f, color, 0.2f, 0.1f);
                DrawFacingWireArrow(origin, origin + direction * maxDistance, invalidColor, 0.2f, 0.1f);
            }

            target = origin + direction * (isHit ? hitInfo.distance : maxDistance);
            DrawFacingWireArrow(origin, target, color, 0.2f, 0.1f);
            DrawPoint(origin, pointRadius, darkColor);
            DrawPoint(target, pointRadius, darkColor);
        }

        #endregion
    }
}
