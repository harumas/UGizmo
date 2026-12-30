using UGizmo.Internal.Extension.Jobs;
using Unity.Jobs;

namespace UGizmo.Internal.Extension.Gizmo
{
    public unsafe class TextGizmo : IGizmoJobScheduler
    {
        private readonly SharedGizmoBuffer<TextGlyphData> sharedGizmoBuffer;

        public TextGizmo()
        {
            sharedGizmoBuffer = SharedGizmoBuffer<TextGlyphData>.GetSharedBuffer();
        }

        public JobHandle Schedule()
        {
            int length = sharedGizmoBuffer.JobBuffer.Length;

            if (length == 0)
            {
                return default;
            }

            var createJob = new CreateTextJob()
            {
                GizmoDataPtr = sharedGizmoBuffer.JobBuffer.Ptr,
                Result = sharedGizmoBuffer.DrawBuffer.Ptr
            };

            return createJob.Schedule(length, 16);
        }

        public void Clear()
        {
            sharedGizmoBuffer.Clear();
        }

        public void Dispose()
        {
            sharedGizmoBuffer?.Dispose();
        }
    }
}
