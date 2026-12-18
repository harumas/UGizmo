namespace UGizmo.Internal.Extension
{
    internal readonly struct GlyphInfo
    {
        public readonly float Advance;
        public readonly float PlaneLeft;
        public readonly float PlaneBottom;
        public readonly float PlaneRight;
        public readonly float PlaneTop;
        public readonly float UvMinX;
        public readonly float UvMinY;
        public readonly float UvMaxX;
        public readonly float UvMaxY;
        public readonly bool Present;
        public readonly bool Visible;

        public GlyphInfo(float advance, float planeLeft, float planeBottom, float planeRight, float planeTop, float uvMinX, float uvMinY, float uvMaxX, float uvMaxY, bool present, bool visible)
        {
            Advance = advance;
            PlaneLeft = planeLeft;
            PlaneBottom = planeBottom;
            PlaneRight = planeRight;
            PlaneTop = planeTop;
            UvMinX = uvMinX;
            UvMinY = uvMinY;
            UvMaxX = uvMaxX;
            UvMaxY = uvMaxY;
            Present = present;
            Visible = visible;
        }
    }

    /// <summary>
    /// Baked MSDF metrics for printable ASCII. Generated from the font atlas.
    /// </summary>
    internal static class TextGlyphTable
    {
        internal const float DistanceRange = 4f;
        internal const float LineHeight = 1.448f;
        internal const int AtlasWidth = 256;
        internal const int AtlasHeight = 256;

        internal static readonly GlyphInfo[] Glyphs = CreateGlyphs();

        private static GlyphInfo[] CreateGlyphs()
        {
            var glyphs = new GlyphInfo[128];
            glyphs[32] = new GlyphInfo(0.227f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, true, false);
            glyphs[33] = new GlyphInfo(0.37f, 0.02875f, -0.078125f, 0.34125f, 0.828125f, 0.087890625f, 0.5957031f, 0.126953125f, 0.7089844f, true, true);
            glyphs[34] = new GlyphInfo(0.574f, 0.021375f, 0.359375f, 0.552625f, 0.859375f, 0.001953125f, 0.001953125f, 0.068359375f, 0.064453125f, true, true);
            glyphs[35] = new GlyphInfo(0.59f, -0.030625f, -0.078125f, 0.625625f, 0.828125f, 0.130859375f, 0.5957031f, 0.212890625f, 0.7089844f, true, true);
            glyphs[36] = new GlyphInfo(0.59f, -0.028f, -0.203125f, 0.597f, 0.921875f, 0.5488281f, 0.8574219f, 0.6269531f, 0.9980469f, true, true);
            glyphs[37] = new GlyphInfo(0.963f, -0.034125f, -0.078125f, 0.997125f, 0.828125f, 0.216796875f, 0.5957031f, 0.345703125f, 0.7089844f, true, true);
            glyphs[38] = new GlyphInfo(0.74f, -0.047375f, -0.078125f, 0.796375f, 0.828125f, 0.8925781f, 0.7207031f, 0.9980469f, 0.8339844f, true, true);
            glyphs[39] = new GlyphInfo(0.325f, 0.021375f, 0.359375f, 0.302625f, 0.859375f, 0.9628906f, 0.291015625f, 0.9980469f, 0.353515625f, true, true);
            glyphs[40] = new GlyphInfo(0.378f, 0.018f, -0.265625f, 0.393f, 0.921875f, 0.037109375f, 0.8496094f, 0.083984375f, 0.9980469f, true, true);
            glyphs[41] = new GlyphInfo(0.378f, -0.015f, -0.265625f, 0.36f, 0.921875f, 0.087890625f, 0.8496094f, 0.134765625f, 0.9980469f, true, true);
            glyphs[42] = new GlyphInfo(0.507f, -0.02775f, 0.328125f, 0.53475f, 0.890625f, 0.083984375f, 0.072265625f, 0.154296875f, 0.142578125f, true, true);
            glyphs[43] = new GlyphInfo(0.59f, -0.033125f, 0.046875f, 0.623125f, 0.703125f, 0.7832031f, 0.154296875f, 0.8652344f, 0.236328125f, true, true);
            glyphs[44] = new GlyphInfo(0.325f, -0.0245f, -0.296875f, 0.3505f, 0.265625f, 0.9511719f, 0.6386719f, 0.9980469f, 0.7089844f, true, true);
            glyphs[45] = new GlyphInfo(0.37f, -0.017625f, 0.140625f, 0.388625f, 0.421875f, 0.130859375f, 0.029296875f, 0.181640625f, 0.064453125f, true, true);
            glyphs[46] = new GlyphInfo(0.325f, 0.00625f, -0.078125f, 0.31875f, 0.265625f, 0.9550781f, 0.193359375f, 0.9941406f, 0.236328125f, true, true);
            glyphs[47] = new GlyphInfo(0.387f, -0.063f, -0.265625f, 0.437f, 0.890625f, 0.255859375f, 0.8535156f, 0.318359375f, 0.9980469f, true, true);
            glyphs[48] = new GlyphInfo(0.59f, -0.033125f, -0.078125f, 0.623125f, 0.828125f, 0.349609375f, 0.5957031f, 0.431640625f, 0.7089844f, true, true);
            glyphs[49] = new GlyphInfo(0.59f, 0.007625f, -0.078125f, 0.601375f, 0.828125f, 0.435546875f, 0.5957031f, 0.5097656f, 0.7089844f, true, true);
            glyphs[50] = new GlyphInfo(0.59f, -0.0235f, -0.078125f, 0.6015f, 0.828125f, 0.5136719f, 0.5957031f, 0.5917969f, 0.7089844f, true, true);
            glyphs[51] = new GlyphInfo(0.59f, -0.048125f, -0.078125f, 0.608125f, 0.828125f, 0.5957031f, 0.5957031f, 0.6777344f, 0.7089844f, true, true);
            glyphs[52] = new GlyphInfo(0.59f, -0.05225f, -0.078125f, 0.63525f, 0.828125f, 0.6816406f, 0.5957031f, 0.7675781f, 0.7089844f, true, true);
            glyphs[53] = new GlyphInfo(0.59f, -0.047625f, -0.078125f, 0.608625f, 0.828125f, 0.197265625f, 0.240234375f, 0.279296875f, 0.353515625f, true, true);
            glyphs[54] = new GlyphInfo(0.59f, -0.0135f, -0.078125f, 0.6115f, 0.828125f, 0.283203125f, 0.240234375f, 0.361328125f, 0.353515625f, true, true);
            glyphs[55] = new GlyphInfo(0.59f, -0.0165f, -0.078125f, 0.6085f, 0.828125f, 0.365234375f, 0.240234375f, 0.443359375f, 0.353515625f, true, true);
            glyphs[56] = new GlyphInfo(0.59f, -0.017f, -0.078125f, 0.608f, 0.828125f, 0.447265625f, 0.240234375f, 0.5253906f, 0.353515625f, true, true);
            glyphs[57] = new GlyphInfo(0.59f, -0.023f, -0.078125f, 0.602f, 0.828125f, 0.5292969f, 0.240234375f, 0.6074219f, 0.353515625f, true, true);
            glyphs[58] = new GlyphInfo(0.325f, 0.00625f, -0.078125f, 0.31875f, 0.640625f, 0.8457031f, 0.263671875f, 0.8847656f, 0.353515625f, true, true);
            glyphs[59] = new GlyphInfo(0.325f, -0.0245f, -0.296875f, 0.3505f, 0.640625f, 0.7675781f, 0.7167969f, 0.8144531f, 0.8339844f, true, true);
            glyphs[60] = new GlyphInfo(0.59f, -0.033125f, 0.046875f, 0.623125f, 0.703125f, 0.6972656f, 0.154296875f, 0.7792969f, 0.236328125f, true, true);
            glyphs[61] = new GlyphInfo(0.59f, -0.033125f, 0.109375f, 0.623125f, 0.640625f, 0.158203125f, 0.076171875f, 0.240234375f, 0.142578125f, true, true);
            glyphs[62] = new GlyphInfo(0.59f, -0.033125f, 0.046875f, 0.623125f, 0.703125f, 0.8691406f, 0.154296875f, 0.9511719f, 0.236328125f, true, true);
            glyphs[63] = new GlyphInfo(0.514f, -0.02625f, -0.078125f, 0.53625f, 0.859375f, 0.8183594f, 0.7167969f, 0.8886719f, 0.8339844f, true, true);
            glyphs[64] = new GlyphInfo(1.007f, -0.013125f, -0.265625f, 1.018125f, 0.828125f, 0.6308594f, 0.8613281f, 0.7597656f, 0.9980469f, true, true);
            glyphs[65] = new GlyphInfo(0.641f, -0.070125f, -0.078125f, 0.711125f, 0.828125f, 0.9003906f, 0.474609375f, 0.9980469f, 0.5878906f, true, true);
            glyphs[66] = new GlyphInfo(0.681f, 0.02225f, -0.078125f, 0.70975f, 0.828125f, 0.107421875f, 0.240234375f, 0.193359375f, 0.353515625f, true, true);
            glyphs[67] = new GlyphInfo(0.656f, -0.018875f, -0.078125f, 0.699875f, 0.828125f, 0.8300781f, 0.357421875f, 0.9199219f, 0.470703125f, true, true);
            glyphs[68] = new GlyphInfo(0.714f, 0.016125f, -0.078125f, 0.734875f, 0.828125f, 0.7363281f, 0.357421875f, 0.8261719f, 0.470703125f, true, true);
            glyphs[69] = new GlyphInfo(0.615f, 0.026625f, -0.078125f, 0.620375f, 0.828125f, 0.6582031f, 0.357421875f, 0.7324219f, 0.470703125f, true, true);
            glyphs[70] = new GlyphInfo(0.585f, 0.022125f, -0.078125f, 0.615875f, 0.828125f, 0.5800781f, 0.357421875f, 0.6542969f, 0.470703125f, true, true);
            glyphs[71] = new GlyphInfo(0.717f, -0.023f, -0.078125f, 0.727f, 0.828125f, 0.482421875f, 0.357421875f, 0.5761719f, 0.470703125f, true, true);
            glyphs[72] = new GlyphInfo(0.757f, 0.019125f, -0.078125f, 0.737875f, 0.828125f, 0.388671875f, 0.357421875f, 0.478515625f, 0.470703125f, true, true);
            glyphs[73] = new GlyphInfo(0.33f, 0.024375f, -0.078125f, 0.305625f, 0.828125f, 0.349609375f, 0.357421875f, 0.384765625f, 0.470703125f, true, true);
            glyphs[74] = new GlyphInfo(0.568f, -0.043375f, -0.078125f, 0.550375f, 0.828125f, 0.271484375f, 0.357421875f, 0.345703125f, 0.470703125f, true, true);
            glyphs[75] = new GlyphInfo(0.686f, 0.0155f, -0.078125f, 0.7655f, 0.828125f, 0.173828125f, 0.357421875f, 0.267578125f, 0.470703125f, true, true);
            glyphs[76] = new GlyphInfo(0.578f, 0.018625f, -0.078125f, 0.612375f, 0.828125f, 0.095703125f, 0.357421875f, 0.169921875f, 0.470703125f, true, true);
            glyphs[77] = new GlyphInfo(0.853f, 0.02075f, -0.078125f, 0.83325f, 0.828125f, 0.001953125f, 0.240234375f, 0.103515625f, 0.353515625f, true, true);
            glyphs[78] = new GlyphInfo(0.749f, 0.014625f, -0.078125f, 0.733375f, 0.828125f, 0.001953125f, 0.357421875f, 0.091796875f, 0.470703125f, true, true);
            glyphs[79] = new GlyphInfo(0.77f, -0.02125f, -0.078125f, 0.79125f, 0.828125f, 0.7949219f, 0.474609375f, 0.8964844f, 0.5878906f, true, true);
            glyphs[80] = new GlyphInfo(0.667f, 0.01375f, -0.078125f, 0.70125f, 0.828125f, 0.7050781f, 0.474609375f, 0.7910156f, 0.5878906f, true, true);
            glyphs[81] = new GlyphInfo(0.77f, -0.020375f, -0.265625f, 0.823375f, 0.828125f, 0.7636719f, 0.8613281f, 0.8691406f, 0.9980469f, true, true);
            glyphs[82] = new GlyphInfo(0.682f, 0.015625f, -0.078125f, 0.734375f, 0.828125f, 0.5136719f, 0.474609375f, 0.6035156f, 0.5878906f, true, true);
            glyphs[83] = new GlyphInfo(0.624f, -0.03075f, -0.078125f, 0.65675f, 0.828125f, 0.423828125f, 0.474609375f, 0.5097656f, 0.5878906f, true, true);
            glyphs[84] = new GlyphInfo(0.625f, -0.046875f, -0.078125f, 0.671875f, 0.828125f, 0.330078125f, 0.474609375f, 0.419921875f, 0.5878906f, true, true);
            glyphs[85] = new GlyphInfo(0.748f, 0.015125f, -0.078125f, 0.733875f, 0.828125f, 0.236328125f, 0.474609375f, 0.326171875f, 0.5878906f, true, true);
            glyphs[86] = new GlyphInfo(0.619f, -0.081125f, -0.078125f, 0.700125f, 0.828125f, 0.134765625f, 0.474609375f, 0.232421875f, 0.5878906f, true, true);
            glyphs[87] = new GlyphInfo(0.915f, -0.058625f, -0.078125f, 0.972625f, 0.828125f, 0.001953125f, 0.474609375f, 0.130859375f, 0.5878906f, true, true);
            glyphs[88] = new GlyphInfo(0.627f, -0.061f, -0.078125f, 0.689f, 0.828125f, 0.6074219f, 0.474609375f, 0.7011719f, 0.5878906f, true, true);
            glyphs[89] = new GlyphInfo(0.58f, -0.068875f, -0.078125f, 0.649875f, 0.828125f, 0.8574219f, 0.5957031f, 0.9472656f, 0.7089844f, true, true);
            glyphs[90] = new GlyphInfo(0.613f, -0.020125f, -0.078125f, 0.636125f, 0.828125f, 0.7714844f, 0.5957031f, 0.8535156f, 0.7089844f, true, true);
            glyphs[91] = new GlyphInfo(0.378f, 0.028f, -0.265625f, 0.403f, 0.890625f, 0.322265625f, 0.8535156f, 0.369140625f, 0.9980469f, true, true);
            glyphs[92] = new GlyphInfo(0.387f, -0.049f, -0.265625f, 0.451f, 0.890625f, 0.373046875f, 0.8535156f, 0.435546875f, 0.9980469f, true, true);
            glyphs[93] = new GlyphInfo(0.378f, -0.0255f, -0.265625f, 0.3495f, 0.890625f, 0.439453125f, 0.8535156f, 0.486328125f, 0.9980469f, true, true);
            glyphs[94] = new GlyphInfo(0.59f, -0.018f, 0.234375f, 0.607f, 0.828125f, 0.001953125f, 0.068359375f, 0.080078125f, 0.142578125f, true, true);
            glyphs[95] = new GlyphInfo(0.567f, -0.06025f, -0.234375f, 0.62725f, 0.015625f, 0.185546875f, 0.033203125f, 0.271484375f, 0.064453125f, true, true);
            glyphs[96] = new GlyphInfo(0.626f, 0.03975f, 0.578125f, 0.47725f, 0.921875f, 0.072265625f, 0.021484375f, 0.126953125f, 0.064453125f, true, true);
            glyphs[97] = new GlyphInfo(0.591f, -0.027f, -0.078125f, 0.598f, 0.640625f, 0.6816406f, 0.263671875f, 0.7597656f, 0.353515625f, true, true);
            glyphs[98] = new GlyphInfo(0.644f, 0.010375f, -0.078125f, 0.666625f, 0.890625f, 0.001953125f, 0.7128906f, 0.083984375f, 0.8339844f, true, true);
            glyphs[99] = new GlyphInfo(0.527f, -0.024875f, -0.078125f, 0.568875f, 0.640625f, 0.9238281f, 0.380859375f, 0.9980469f, 0.470703125f, true, true);
            glyphs[100] = new GlyphInfo(0.644f, -0.021625f, -0.078125f, 0.634625f, 0.890625f, 0.087890625f, 0.7128906f, 0.169921875f, 0.8339844f, true, true);
            glyphs[101] = new GlyphInfo(0.581f, -0.021f, -0.078125f, 0.604f, 0.640625f, 0.7636719f, 0.263671875f, 0.8417969f, 0.353515625f, true, true);
            glyphs[102] = new GlyphInfo(0.372f, -0.052625f, -0.078125f, 0.478625f, 0.890625f, 0.173828125f, 0.7128906f, 0.240234375f, 0.8339844f, true, true);
            glyphs[103] = new GlyphInfo(0.597f, -0.03175f, -0.328125f, 0.65575f, 0.640625f, 0.244140625f, 0.7128906f, 0.330078125f, 0.8339844f, true, true);
            glyphs[104] = new GlyphInfo(0.64f, 0.011f, -0.078125f, 0.636f, 0.890625f, 0.466796875f, 0.7128906f, 0.5449219f, 0.8339844f, true, true);
            glyphs[105] = new GlyphInfo(0.304f, -0.00425f, -0.078125f, 0.30825f, 0.890625f, 0.5488281f, 0.7128906f, 0.5878906f, 0.8339844f, true, true);
            glyphs[106] = new GlyphInfo(0.306f, -0.12625f, -0.296875f, 0.31125f, 0.890625f, 0.138671875f, 0.8496094f, 0.193359375f, 0.9980469f, true, true);
            glyphs[107] = new GlyphInfo(0.604f, 0.010375f, -0.078125f, 0.666625f, 0.890625f, 0.380859375f, 0.7128906f, 0.462890625f, 0.8339844f, true, true);
            glyphs[108] = new GlyphInfo(0.315f, 0.014125f, -0.078125f, 0.357875f, 0.890625f, 0.333984375f, 0.7128906f, 0.376953125f, 0.8339844f, true, true);
            glyphs[109] = new GlyphInfo(0.964f, 0.01575f, -0.078125f, 0.95325f, 0.640625f, 0.427734375f, 0.146484375f, 0.5449219f, 0.236328125f, true, true);
            glyphs[110] = new GlyphInfo(0.641f, 0.011f, -0.078125f, 0.636f, 0.640625f, 0.001953125f, 0.146484375f, 0.080078125f, 0.236328125f, true, true);
            glyphs[111] = new GlyphInfo(0.626f, -0.03075f, -0.078125f, 0.65675f, 0.640625f, 0.169921875f, 0.146484375f, 0.255859375f, 0.236328125f, true, true);
            glyphs[112] = new GlyphInfo(0.644f, 0.010375f, -0.296875f, 0.666625f, 0.640625f, 0.5917969f, 0.7167969f, 0.6738281f, 0.8339844f, true, true);
            glyphs[113] = new GlyphInfo(0.644f, -0.021625f, -0.296875f, 0.634625f, 0.640625f, 0.001953125f, 0.5917969f, 0.083984375f, 0.7089844f, true, true);
            glyphs[114] = new GlyphInfo(0.436f, 0.008f, -0.078125f, 0.508f, 0.640625f, 0.6308594f, 0.146484375f, 0.6933594f, 0.236328125f, true, true);
            glyphs[115] = new GlyphInfo(0.495f, -0.03725f, -0.078125f, 0.52525f, 0.640625f, 0.8886719f, 0.263671875f, 0.9589844f, 0.353515625f, true, true);
            glyphs[116] = new GlyphInfo(0.421f, -0.053625f, -0.078125f, 0.477625f, 0.796875f, 0.6113281f, 0.244140625f, 0.6777344f, 0.353515625f, true, true);
            glyphs[117] = new GlyphInfo(0.637f, 0.0035f, -0.078125f, 0.6285f, 0.640625f, 0.5488281f, 0.146484375f, 0.6269531f, 0.236328125f, true, true);
            glyphs[118] = new GlyphInfo(0.576f, -0.05575f, -0.078125f, 0.63175f, 0.640625f, 0.259765625f, 0.146484375f, 0.345703125f, 0.236328125f, true, true);
            glyphs[119] = new GlyphInfo(0.863f, -0.03725f, -0.078125f, 0.90025f, 0.640625f, 0.8730469f, 0.9082031f, 0.9902344f, 0.9980469f, true, true);
            glyphs[120] = new GlyphInfo(0.562f, -0.047125f, -0.078125f, 0.609125f, 0.640625f, 0.083984375f, 0.146484375f, 0.166015625f, 0.236328125f, true, true);
            glyphs[121] = new GlyphInfo(0.574f, -0.05625f, -0.296875f, 0.63125f, 0.640625f, 0.6777344f, 0.7167969f, 0.7636719f, 0.8339844f, true, true);
            glyphs[122] = new GlyphInfo(0.511f, -0.034375f, -0.078125f, 0.559375f, 0.640625f, 0.349609375f, 0.146484375f, 0.423828125f, 0.236328125f, true, true);
            glyphs[123] = new GlyphInfo(0.378f, -0.03525f, -0.265625f, 0.40225f, 0.890625f, 0.490234375f, 0.8535156f, 0.5449219f, 0.9980469f, true, true);
            glyphs[124] = new GlyphInfo(0.296f, 0.023f, -0.359375f, 0.273f, 0.921875f, 0.001953125f, 0.8378906f, 0.033203125f, 0.9980469f, true, true);
            glyphs[125] = new GlyphInfo(0.378f, -0.02375f, -0.265625f, 0.41375f, 0.890625f, 0.197265625f, 0.8535156f, 0.251953125f, 0.9980469f, true, true);
            glyphs[126] = new GlyphInfo(0.59f, -0.033125f, 0.203125f, 0.623125f, 0.546875f, 0.8730469f, 0.8613281f, 0.9550781f, 0.9042969f, true, true);
            return glyphs;
        }
    }
}
