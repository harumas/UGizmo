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
    /// Baked MSDF metrics for printable ASCII, plus U+25A1 for unsupported characters.
    /// </summary>
    internal static class TextGlyphTable
    {
        internal const float DistanceRange = 4f;
        internal const float LineHeight = 1.448f;
        internal const int AtlasWidth = 256;
        internal const int AtlasHeight = 256;

        internal const char MissingCharacter = '\u25A1';
        internal static readonly GlyphInfo MissingGlyph = new GlyphInfo(1f, 0.03125f, -0.109375f, 0.96875f, 0.859375f, 0.8378906f, 0.8769531f, 0.9550781f, 0.9980469f, true, true);

        internal static GlyphInfo GetGlyph(char character)
        {
            if (character < Glyphs.Length)
            {
                GlyphInfo glyph = Glyphs[character];
                if (glyph.Present)
                {
                    return glyph;
                }
            }

            return MissingGlyph;
        }

        internal static readonly GlyphInfo[] Glyphs = CreateGlyphs();

        private static GlyphInfo[] CreateGlyphs()
        {
            var glyphs = new GlyphInfo[128];
            glyphs[32] = new GlyphInfo(0.225f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, true, false);
            glyphs[33] = new GlyphInfo(0.343f, 0.031375f, -0.078125f, 0.312625f, 0.828125f, 0.8378906f, 0.7207031f, 0.8730469f, 0.8339844f, true, true);
            glyphs[34] = new GlyphInfo(0.518f, 0.024125f, 0.390625f, 0.492875f, 0.859375f, 0.130859375f, 0.087890625f, 0.189453125f, 0.146484375f, true, true);
            glyphs[35] = new GlyphInfo(0.57f, -0.0245f, -0.078125f, 0.6005f, 0.796875f, 0.263671875f, 0.248046875f, 0.341796875f, 0.357421875f, true, true);
            glyphs[36] = new GlyphInfo(0.57f, -0.019375f, -0.203125f, 0.574375f, 0.921875f, 0.322265625f, 0.8574219f, 0.396484375f, 0.9980469f, true, true);
            glyphs[37] = new GlyphInfo(0.939f, -0.0305f, -0.078125f, 0.9695f, 0.828125f, 0.001953125f, 0.5957031f, 0.126953125f, 0.7089844f, true, true);
            glyphs[38] = new GlyphInfo(0.706f, -0.029625f, -0.078125f, 0.751625f, 0.828125f, 0.8769531f, 0.7207031f, 0.9746094f, 0.8339844f, true, true);
            glyphs[39] = new GlyphInfo(0.298f, 0.0235f, 0.390625f, 0.2735f, 0.859375f, 0.9667969f, 0.416015625f, 0.9980469f, 0.474609375f, true, true);
            glyphs[40] = new GlyphInfo(0.356f, 0.0115f, -0.265625f, 0.3865f, 0.890625f, 0.087890625f, 0.8535156f, 0.134765625f, 0.9980469f, true, true);
            glyphs[41] = new GlyphInfo(0.356f, -0.031f, -0.265625f, 0.344f, 0.890625f, 0.138671875f, 0.8535156f, 0.185546875f, 0.9980469f, true, true);
            glyphs[42] = new GlyphInfo(0.484f, -0.0085f, 0.359375f, 0.4915f, 0.890625f, 0.9238281f, 0.173828125f, 0.9863281f, 0.240234375f, true, true);
            glyphs[43] = new GlyphInfo(0.57f, -0.0275f, 0.046875f, 0.5975f, 0.703125f, 0.5996094f, 0.158203125f, 0.6777344f, 0.240234375f, true, true);
            glyphs[44] = new GlyphInfo(0.298f, -0.023875f, -0.265625f, 0.319875f, 0.234375f, 0.001953125f, 0.083984375f, 0.044921875f, 0.146484375f, true, true);
            glyphs[45] = new GlyphInfo(0.357f, -0.024125f, 0.171875f, 0.382125f, 0.390625f, 0.9433594f, 0.5644531f, 0.9941406f, 0.5917969f, true, true);
            glyphs[46] = new GlyphInfo(0.298f, 0.008875f, -0.078125f, 0.290125f, 0.234375f, 0.275390625f, 0.107421875f, 0.310546875f, 0.146484375f, true, true);
            glyphs[47] = new GlyphInfo(0.39f, -0.0595f, -0.265625f, 0.4405f, 0.890625f, 0.189453125f, 0.8535156f, 0.251953125f, 0.9980469f, true, true);
            glyphs[48] = new GlyphInfo(0.57f, -0.0275f, -0.078125f, 0.5975f, 0.828125f, 0.130859375f, 0.5957031f, 0.208984375f, 0.7089844f, true, true);
            glyphs[49] = new GlyphInfo(0.57f, 0.01425f, -0.078125f, 0.57675f, 0.828125f, 0.212890625f, 0.5957031f, 0.283203125f, 0.7089844f, true, true);
            glyphs[50] = new GlyphInfo(0.57f, -0.032f, -0.078125f, 0.593f, 0.828125f, 0.287109375f, 0.5957031f, 0.365234375f, 0.7089844f, true, true);
            glyphs[51] = new GlyphInfo(0.57f, -0.0415f, -0.078125f, 0.5835f, 0.828125f, 0.369140625f, 0.5957031f, 0.447265625f, 0.7089844f, true, true);
            glyphs[52] = new GlyphInfo(0.57f, -0.048125f, -0.078125f, 0.608125f, 0.828125f, 0.451171875f, 0.5957031f, 0.5332031f, 0.7089844f, true, true);
            glyphs[53] = new GlyphInfo(0.57f, -0.041f, -0.078125f, 0.584f, 0.828125f, 0.5371094f, 0.5957031f, 0.6152344f, 0.7089844f, true, true);
            glyphs[54] = new GlyphInfo(0.57f, -0.022f, -0.078125f, 0.603f, 0.828125f, 0.6191406f, 0.5957031f, 0.6972656f, 0.7089844f, true, true);
            glyphs[55] = new GlyphInfo(0.57f, -0.026f, -0.078125f, 0.599f, 0.828125f, 0.7011719f, 0.5957031f, 0.7792969f, 0.7089844f, true, true);
            glyphs[56] = new GlyphInfo(0.57f, -0.0275f, -0.078125f, 0.5975f, 0.828125f, 0.7832031f, 0.5957031f, 0.8613281f, 0.7089844f, true, true);
            glyphs[57] = new GlyphInfo(0.57f, -0.033f, -0.078125f, 0.592f, 0.828125f, 0.6738281f, 0.478515625f, 0.7519531f, 0.5917969f, true, true);
            glyphs[58] = new GlyphInfo(0.298f, 0.008875f, -0.078125f, 0.290125f, 0.609375f, 0.5605469f, 0.154296875f, 0.5957031f, 0.240234375f, true, true);
            glyphs[59] = new GlyphInfo(0.298f, -0.023875f, -0.265625f, 0.319875f, 0.609375f, 0.412109375f, 0.248046875f, 0.455078125f, 0.357421875f, true, true);
            glyphs[60] = new GlyphInfo(0.57f, -0.0275f, 0.046875f, 0.5975f, 0.671875f, 0.6816406f, 0.162109375f, 0.7597656f, 0.240234375f, true, true);
            glyphs[61] = new GlyphInfo(0.57f, -0.0275f, 0.140625f, 0.5975f, 0.609375f, 0.048828125f, 0.087890625f, 0.126953125f, 0.146484375f, true, true);
            glyphs[62] = new GlyphInfo(0.57f, -0.0275f, 0.046875f, 0.5975f, 0.671875f, 0.7636719f, 0.162109375f, 0.8417969f, 0.240234375f, true, true);
            glyphs[63] = new GlyphInfo(0.492f, -0.023625f, -0.078125f, 0.507625f, 0.859375f, 0.5644531f, 0.7167969f, 0.6308594f, 0.8339844f, true, true);
            glyphs[64] = new GlyphInfo(0.972f, -0.014f, -0.265625f, 0.986f, 0.828125f, 0.6035156f, 0.8613281f, 0.7285156f, 0.9980469f, true, true);
            glyphs[65] = new GlyphInfo(0.622f, -0.064f, -0.078125f, 0.686f, 0.828125f, 0.001953125f, 0.244140625f, 0.095703125f, 0.357421875f, true, true);
            glyphs[66] = new GlyphInfo(0.667f, 0.032875f, -0.078125f, 0.689125f, 0.828125f, 0.8808594f, 0.361328125f, 0.9628906f, 0.474609375f, true, true);
            glyphs[67] = new GlyphInfo(0.646f, -0.00925f, -0.078125f, 0.67825f, 0.828125f, 0.7910156f, 0.361328125f, 0.8769531f, 0.474609375f, true, true);
            glyphs[68] = new GlyphInfo(0.699f, 0.02625f, -0.078125f, 0.71375f, 0.828125f, 0.7011719f, 0.361328125f, 0.7871094f, 0.474609375f, true, true);
            glyphs[69] = new GlyphInfo(0.6f, 0.023125f, -0.078125f, 0.616875f, 0.828125f, 0.6230469f, 0.361328125f, 0.6972656f, 0.474609375f, true, true);
            glyphs[70] = new GlyphInfo(0.566f, 0.03375f, -0.078125f, 0.59625f, 0.828125f, 0.5488281f, 0.361328125f, 0.6191406f, 0.474609375f, true, true);
            glyphs[71] = new GlyphInfo(0.701f, -0.016375f, -0.078125f, 0.702375f, 0.828125f, 0.455078125f, 0.361328125f, 0.5449219f, 0.474609375f, true, true);
            glyphs[72] = new GlyphInfo(0.741f, 0.02675f, -0.078125f, 0.71425f, 0.828125f, 0.365234375f, 0.361328125f, 0.451171875f, 0.474609375f, true, true);
            glyphs[73] = new GlyphInfo(0.309f, 0.03f, -0.078125f, 0.28f, 0.828125f, 0.9511719f, 0.5957031f, 0.9824219f, 0.7089844f, true, true);
            glyphs[74] = new GlyphInfo(0.549f, -0.03675f, -0.078125f, 0.52575f, 0.828125f, 0.197265625f, 0.361328125f, 0.267578125f, 0.474609375f, true, true);
            glyphs[75] = new GlyphInfo(0.664f, 0.020625f, -0.078125f, 0.739375f, 0.828125f, 0.103515625f, 0.361328125f, 0.193359375f, 0.474609375f, true, true);
            glyphs[76] = new GlyphInfo(0.558f, 0.02975f, -0.078125f, 0.59225f, 0.828125f, 0.099609375f, 0.244140625f, 0.169921875f, 0.357421875f, true, true);
            glyphs[77] = new GlyphInfo(0.83f, 0.024875f, -0.078125f, 0.806125f, 0.828125f, 0.001953125f, 0.361328125f, 0.099609375f, 0.474609375f, true, true);
            glyphs[78] = new GlyphInfo(0.734f, 0.02325f, -0.078125f, 0.71075f, 0.828125f, 0.173828125f, 0.244140625f, 0.259765625f, 0.357421875f, true, true);
            glyphs[79] = new GlyphInfo(0.754f, -0.013625f, -0.078125f, 0.767625f, 0.828125f, 0.8417969f, 0.478515625f, 0.9394531f, 0.5917969f, true, true);
            glyphs[80] = new GlyphInfo(0.648f, 0.021375f, -0.078125f, 0.677625f, 0.828125f, 0.7558594f, 0.478515625f, 0.8378906f, 0.5917969f, true, true);
            glyphs[81] = new GlyphInfo(0.754f, -0.01725f, -0.265625f, 0.79525f, 0.828125f, 0.7324219f, 0.8613281f, 0.8339844f, 0.9980469f, true, true);
            glyphs[82] = new GlyphInfo(0.656f, 0.01975f, -0.078125f, 0.70725f, 0.828125f, 0.5839844f, 0.478515625f, 0.6699219f, 0.5917969f, true, true);
            glyphs[83] = new GlyphInfo(0.608f, -0.022625f, -0.078125f, 0.633625f, 0.828125f, 0.498046875f, 0.478515625f, 0.5800781f, 0.5917969f, true, true);
            glyphs[84] = new GlyphInfo(0.611f, -0.03825f, -0.078125f, 0.64925f, 0.828125f, 0.408203125f, 0.478515625f, 0.494140625f, 0.5917969f, true, true);
            glyphs[85] = new GlyphInfo(0.733f, 0.02275f, -0.078125f, 0.71025f, 0.828125f, 0.318359375f, 0.478515625f, 0.404296875f, 0.5917969f, true, true);
            glyphs[86] = new GlyphInfo(0.594f, -0.0775f, -0.078125f, 0.6725f, 0.828125f, 0.220703125f, 0.478515625f, 0.314453125f, 0.5917969f, true, true);
            glyphs[87] = new GlyphInfo(0.894f, -0.0535f, -0.078125f, 0.9465f, 0.828125f, 0.091796875f, 0.478515625f, 0.216796875f, 0.5917969f, true, true);
            glyphs[88] = new GlyphInfo(0.596f, -0.060875f, -0.078125f, 0.657875f, 0.828125f, 0.271484375f, 0.361328125f, 0.361328125f, 0.474609375f, true, true);
            glyphs[89] = new GlyphInfo(0.553f, -0.06725f, -0.078125f, 0.62025f, 0.828125f, 0.001953125f, 0.478515625f, 0.087890625f, 0.5917969f, true, true);
            glyphs[90] = new GlyphInfo(0.607f, -0.023125f, -0.078125f, 0.633125f, 0.828125f, 0.8652344f, 0.5957031f, 0.9472656f, 0.7089844f, true, true);
            glyphs[91] = new GlyphInfo(0.356f, 0.038125f, -0.234375f, 0.381875f, 0.890625f, 0.5097656f, 0.8574219f, 0.5527344f, 0.9980469f, true, true);
            glyphs[92] = new GlyphInfo(0.39f, -0.051f, -0.265625f, 0.449f, 0.890625f, 0.255859375f, 0.8535156f, 0.318359375f, 0.9980469f, true, true);
            glyphs[93] = new GlyphInfo(0.356f, -0.025875f, -0.234375f, 0.317875f, 0.890625f, 0.5566406f, 0.8574219f, 0.5996094f, 0.9980469f, true, true);
            glyphs[94] = new GlyphInfo(0.57f, -0.011875f, 0.234375f, 0.581875f, 0.828125f, 0.8457031f, 0.166015625f, 0.9199219f, 0.240234375f, true, true);
            glyphs[95] = new GlyphInfo(0.562f, -0.06225f, -0.234375f, 0.62525f, 0.015625f, 0.314453125f, 0.115234375f, 0.400390625f, 0.146484375f, true, true);
            glyphs[96] = new GlyphInfo(0.615f, 0.059375f, 0.578125f, 0.465625f, 0.921875f, 0.9433594f, 0.5175781f, 0.9941406f, 0.5605469f, true, true);
            glyphs[97] = new GlyphInfo(0.575f, -0.019875f, -0.078125f, 0.573875f, 0.640625f, 0.169921875f, 0.150390625f, 0.244140625f, 0.240234375f, true, true);
            glyphs[98] = new GlyphInfo(0.629f, 0.021f, -0.078125f, 0.646f, 0.890625f, 0.001953125f, 0.7128906f, 0.080078125f, 0.8339844f, true, true);
            glyphs[99] = new GlyphInfo(0.517f, -0.027875f, -0.078125f, 0.565875f, 0.640625f, 0.5410156f, 0.267578125f, 0.6152344f, 0.357421875f, true, true);
            glyphs[100] = new GlyphInfo(0.63f, -0.0155f, -0.078125f, 0.6095f, 0.890625f, 0.083984375f, 0.7128906f, 0.162109375f, 0.8339844f, true, true);
            glyphs[101] = new GlyphInfo(0.566f, -0.0265f, -0.078125f, 0.5985f, 0.640625f, 0.458984375f, 0.267578125f, 0.5371094f, 0.357421875f, true, true);
            glyphs[102] = new GlyphInfo(0.346f, -0.049f, -0.078125f, 0.451f, 0.890625f, 0.166015625f, 0.7128906f, 0.228515625f, 0.8339844f, true, true);
            glyphs[103] = new GlyphInfo(0.578f, -0.023125f, -0.328125f, 0.633125f, 0.640625f, 0.232421875f, 0.7128906f, 0.314453125f, 0.8339844f, true, true);
            glyphs[104] = new GlyphInfo(0.621f, 0.018625f, -0.078125f, 0.612375f, 0.890625f, 0.318359375f, 0.7128906f, 0.392578125f, 0.8339844f, true, true);
            glyphs[105] = new GlyphInfo(0.288f, 0.002875f, -0.078125f, 0.284125f, 0.859375f, 0.6347656f, 0.7167969f, 0.6699219f, 0.8339844f, true, true);
            glyphs[106] = new GlyphInfo(0.289f, -0.119125f, -0.328125f, 0.287125f, 0.859375f, 0.033203125f, 0.8496094f, 0.083984375f, 0.9980469f, true, true);
            glyphs[107] = new GlyphInfo(0.575f, 0.014f, -0.078125f, 0.639f, 0.890625f, 0.396484375f, 0.7128906f, 0.474609375f, 0.8339844f, true, true);
            glyphs[108] = new GlyphInfo(0.298f, 0.01875f, -0.078125f, 0.33125f, 0.890625f, 0.9589844f, 0.8769531f, 0.9980469f, 0.9980469f, true, true);
            glyphs[109] = new GlyphInfo(0.943f, 0.021875f, -0.078125f, 0.928125f, 0.640625f, 0.443359375f, 0.150390625f, 0.5566406f, 0.240234375f, true, true);
            glyphs[110] = new GlyphInfo(0.624f, 0.018625f, -0.078125f, 0.612375f, 0.640625f, 0.248046875f, 0.150390625f, 0.322265625f, 0.240234375f, true, true);
            glyphs[111] = new GlyphInfo(0.615f, -0.021125f, -0.078125f, 0.635125f, 0.640625f, 0.001953125f, 0.150390625f, 0.083984375f, 0.240234375f, true, true);
            glyphs[112] = new GlyphInfo(0.63f, 0.021f, -0.296875f, 0.646f, 0.640625f, 0.7558594f, 0.7167969f, 0.8339844f, 0.8339844f, true, true);
            glyphs[113] = new GlyphInfo(0.63f, -0.0155f, -0.296875f, 0.6095f, 0.640625f, 0.6738281f, 0.7167969f, 0.7519531f, 0.8339844f, true, true);
            glyphs[114] = new GlyphInfo(0.409f, 0.014625f, -0.078125f, 0.483375f, 0.640625f, 0.9316406f, 0.267578125f, 0.9902344f, 0.357421875f, true, true);
            glyphs[115] = new GlyphInfo(0.48f, -0.04425f, -0.078125f, 0.51825f, 0.640625f, 0.6191406f, 0.267578125f, 0.6894531f, 0.357421875f, true, true);
            glyphs[116] = new GlyphInfo(0.396f, -0.047f, -0.078125f, 0.453f, 0.796875f, 0.345703125f, 0.248046875f, 0.408203125f, 0.357421875f, true, true);
            glyphs[117] = new GlyphInfo(0.62f, 0.010125f, -0.078125f, 0.603875f, 0.640625f, 0.8535156f, 0.267578125f, 0.9277344f, 0.357421875f, true, true);
            glyphs[118] = new GlyphInfo(0.545f, -0.055625f, -0.078125f, 0.600625f, 0.640625f, 0.6933594f, 0.267578125f, 0.7753906f, 0.357421875f, true, true);
            glyphs[119] = new GlyphInfo(0.829f, -0.038625f, -0.078125f, 0.867625f, 0.640625f, 0.326171875f, 0.150390625f, 0.439453125f, 0.240234375f, true, true);
            glyphs[120] = new GlyphInfo(0.526f, -0.0495f, -0.078125f, 0.5755f, 0.640625f, 0.087890625f, 0.150390625f, 0.166015625f, 0.240234375f, true, true);
            glyphs[121] = new GlyphInfo(0.544f, -0.055625f, -0.296875f, 0.600625f, 0.640625f, 0.478515625f, 0.7167969f, 0.5605469f, 0.8339844f, true, true);
            glyphs[122] = new GlyphInfo(0.491f, -0.03125f, -0.078125f, 0.53125f, 0.640625f, 0.7792969f, 0.267578125f, 0.8496094f, 0.357421875f, true, true);
            glyphs[123] = new GlyphInfo(0.356f, -0.026125f, -0.234375f, 0.380125f, 0.890625f, 0.455078125f, 0.8574219f, 0.5058594f, 0.9980469f, true, true);
            glyphs[124] = new GlyphInfo(0.281f, 0.031625f, -0.359375f, 0.250375f, 0.921875f, 0.001953125f, 0.8378906f, 0.029296875f, 0.9980469f, true, true);
            glyphs[125] = new GlyphInfo(0.356f, -0.024125f, -0.234375f, 0.382125f, 0.890625f, 0.400390625f, 0.8574219f, 0.451171875f, 0.9980469f, true, true);
            glyphs[126] = new GlyphInfo(0.57f, -0.0275f, 0.203125f, 0.5975f, 0.546875f, 0.193359375f, 0.103515625f, 0.271484375f, 0.146484375f, true, true);
            return glyphs;
        }
    }
}
