using System;
using UGizmo.Internal.Extension;
using UGizmo.Internal.Extension.Gizmo;
using UGizmo.Internal.Utility;
using UnityEngine;

namespace UGizmo.Internal
{
    internal class GizmoInstanceActivator : IDisposable
    {
        public NoResizableList<IGizmoDrawer> Drawers { get; private set; }
        public NoResizableList<IPreparingJobScheduler> PreparingJobSchedulers { get; private set; }
        public NoResizableList<IGizmoJobScheduler> JobSchedulers { get; private set; }

        public void Activate()
        {
            Drawers = new NoResizableList<IGizmoDrawer>();
            PreparingJobSchedulers = new NoResizableList<IPreparingJobScheduler>();
            JobSchedulers = new NoResizableList<IGizmoJobScheduler>();

            RegisterElements();

            var sortedArray = Drawers.AsSpan().ToArray();
            Array.Sort(sortedArray, (a, b) => a.RenderQueue.CompareTo(b.RenderQueue));
            Drawers.SetArray(sortedArray);

            AssetUtility.ApplyDepthTest(UGizmos.depthTest);
        }

        /// <summary>
        /// Creates every built-in gizmo drawer, preparing scheduler, and job scheduler, and registers them.
        /// </summary>
        private void RegisterElements()
        {
            //IGizmoCreator
            new CircleAsset().Create(this);
            new ConeAsset().Create(this);
            new CubeAsset().Create(this);
            new CylinderAsset().Create(this);
            new HemisphereAsset().Create(this);
            new PlaneAsset().Create(this);
            new PointAsset().Create(this);
            new SemicircleAsset().Create(this);
            new SphereAsset().Create(this);
            new TriangleAsset().Create(this);
            new TubeAsset().Create(this);
            new WireCircleAsset().Create(this);
            new WireCubeAsset().Create(this);
            new WireHemisphereAsset().Create(this);
            new WireLineAsset().Create(this);
            new WireSemicircleAsset().Create(this);
            new WireSphereAsset().Create(this);
            new GizmoTextAsset().Create(this);

            //IGizmoDrawer
            new Arrow().Register(this);
            new Arrow2d().Register(this);
            new Capsule().Register(this);
            new Capsule2d().Register(this);
            new Frustum().Register(this);
            new Sector2d().Register(this);
            new WireArrow2d().Register(this);
            new WireCapsule().Register(this);
            new WireCapsule2d().Register(this);
            new WireCone().Register(this);
            new WireCylinder().Register(this);
            new WirePlane().Register(this);
            new WireSector2d().Register(this);
            new WireTriangle().Register(this);

            //IGizmoJobScheduler
            JobSchedulers.Add(new ConeGizmo());
            JobSchedulers.Add(new PrimitiveGizmo());
            JobSchedulers.Add(new TextGizmo());
            JobSchedulers.Add(new WireLineGizmo());
        }

        internal void RegisterDrawer<TDrawer, TJobData>(GizmoAsset<TDrawer, TJobData> asset)
            where TDrawer : GizmoDrawer<TJobData>, new()
            where TJobData : unmanaged
        {
            TDrawer gizmoDrawer = new TDrawer();
            (Mesh mesh, Material material) = AssetUtility.CreateMeshAndMaterial(asset.MeshName, asset.MaterialName);
            gizmoDrawer.Initialize(mesh, material, asset.MeshName, asset.MaterialName);

            Gizmo<TDrawer, TJobData>.Initialize(gizmoDrawer);
            Drawers.Add(gizmoDrawer);
        }

        internal void RegisterScheduler<TScheduler, TJobData>(TScheduler scheduler)
            where TScheduler : PreparingJobScheduler<TScheduler, TJobData>, new()
            where TJobData : unmanaged
        {
            PreparableGizmo<TScheduler, TJobData>.Initialize(scheduler);
            PreparingJobSchedulers.Add(scheduler);
        }

        public void Dispose()
        {
            foreach (var drawer in Drawers.AsSpan())
            {
                drawer.Dispose();
            }

            foreach (var jobScheduler in JobSchedulers.AsSpan())
            {
                jobScheduler.Dispose();
            }

            foreach (var jobScheduler in PreparingJobSchedulers.AsSpan())
            {
                jobScheduler.Dispose();
            }

#if UNITY_EDITOR
            // Only relevant in the editor: with domain reload disabled, materials
            // instantiated at runtime are destroyed on exiting Play Mode while this
            // static cache survives, so it must be cleared explicitly. In a build,
            // Dispose runs on Application.quitting where the process is tearing down
            // anyway - destroying engine objects there risks the render loop touching
            // a destroyed material during its last frames.
            AssetUtility.Clear();
#endif
        }
    }
}