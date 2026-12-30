using UGizmo.Internal.Extension.Jobs;

namespace UGizmo.Internal.Extension
{
    internal sealed class GizmoTextAsset : GizmoAsset<Text, TextGlyphData>
    {
        public override string MeshName => "Plane";
        public override string MaterialName => "CommonText";
    }

    internal sealed class Text : GizmoDrawer<TextGlyphData>
    {
        public override int RenderQueue => 3000;
    }
}
