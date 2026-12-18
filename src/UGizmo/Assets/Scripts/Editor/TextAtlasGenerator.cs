using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace UGizmo.Editor
{
    [InitializeOnLoad]
    public static class TextAtlasGenerator
    {
        static TextAtlasGenerator()
        {
            EditorApplication.delayCall += CreateMaterialIfMissing;
        }
        private const string ToolPath = @"E:\Downloads\msdf-atlas-gen-1.4-win64\msdf-atlas-gen\msdf-atlas-gen.exe";
        private const string FontPath = @"E:\Downloads\msdf-atlas-gen-1.4-win64\msdf-atlas-gen\SourceHanSansSC-Medium.otf";
        private const string MaterialPath = "Assets/UGizmo/Resources/UGizmo/Materials/CommonText.mat";
        private const string GlyphTablePath = "Assets/UGizmo/Internal/Extension/TextGlyphTable.cs";
        private const string PendingKey = "UGizmo.TextAtlas.PendingMaterial";

        private static string AtlasDirectory => Path.Combine(Path.GetTempPath(), "ugizmo-msdf");
        private static string AtlasPngPath => Path.Combine(AtlasDirectory, "atlas.png");
        private static string AtlasJsonPath => Path.Combine(AtlasDirectory, "atlas.json");
        private static string CharsetPath => Path.Combine(AtlasDirectory, "charset.txt");

        [MenuItem("UGizmo/Generate Text Atlas")]
        public static void Generate()
        {
            RunTool();
            WriteGlyphTable(File.ReadAllText(AtlasJsonPath));
            SessionState.SetBool(PendingKey, true);
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// Builds the text material from an atlas that was already generated.
        /// </summary>
        public static void CreateFromGeneratedAtlas()
        {
            CreateMaterial();
        }

        [UnityEditor.Callbacks.DidReloadScripts]
        private static void CreateMaterialAfterReload()
        {
            if (!SessionState.GetBool(PendingKey, false))
            {
                return;
            }

            SessionState.SetBool(PendingKey, false);
            CreateMaterial();
        }

        private static void RunTool()
        {
            Directory.CreateDirectory(AtlasDirectory);
            File.WriteAllText(CharsetPath, "[0x20, 0x7E]\n0x25A1\n");

            var startInfo = new ProcessStartInfo
            {
                FileName = ToolPath,
                Arguments = "-font \"" + FontPath + "\" -charset \"" + CharsetPath + "\" -type msdf -format png -imageout \"" + AtlasPngPath
                            + "\" -json \"" + AtlasJsonPath + "\" -size 32 -pxrange 4 -potr -yorigin bottom",
                WorkingDirectory = Path.GetDirectoryName(ToolPath),
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process process = Process.Start(startInfo))
            {
                process.WaitForExit();
                if (process.ExitCode != 0)
                {
                    throw new InvalidOperationException("msdf-atlas-gen failed with exit code " + process.ExitCode);
                }
            }
        }

        private static void WriteGlyphTable(string json)
        {
            float distanceRange = ReadFloat(json, "distanceRange");
            float lineHeight = ReadFloat(json, "lineHeight");
            int width = (int)ReadFloat(json, "width");
            int height = (int)ReadFloat(json, "height");
            string missing = "new GlyphInfo(0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, false, false)";
            int prescan = 0;
            while ((prescan = json.IndexOf("\"unicode\":", prescan, StringComparison.Ordinal)) >= 0)
            {
                int next = json.IndexOf("\"unicode\":", prescan + 10, StringComparison.Ordinal);
                int end = next < 0 ? json.IndexOf("],\"kerning\"", prescan, StringComparison.Ordinal) : next;
                string chunk = json.Substring(prescan, end - prescan);
                if ((int)ReadFloat(chunk, "unicode") == 0x25A1)
                {
                    missing = GlyphLiteral(chunk, width, height);
                }

                prescan = end;
            }

            var builder = new StringBuilder();
            builder.AppendLine("namespace UGizmo.Internal.Extension");
            builder.AppendLine("{");
            builder.AppendLine("    internal readonly struct GlyphInfo");
            builder.AppendLine("    {");
            builder.AppendLine("        public readonly float Advance;");
            builder.AppendLine("        public readonly float PlaneLeft;");
            builder.AppendLine("        public readonly float PlaneBottom;");
            builder.AppendLine("        public readonly float PlaneRight;");
            builder.AppendLine("        public readonly float PlaneTop;");
            builder.AppendLine("        public readonly float UvMinX;");
            builder.AppendLine("        public readonly float UvMinY;");
            builder.AppendLine("        public readonly float UvMaxX;");
            builder.AppendLine("        public readonly float UvMaxY;");
            builder.AppendLine("        public readonly bool Present;");
            builder.AppendLine("        public readonly bool Visible;");
            builder.AppendLine();
            builder.AppendLine("        public GlyphInfo(float advance, float planeLeft, float planeBottom, float planeRight, float planeTop, float uvMinX, float uvMinY, float uvMaxX, float uvMaxY, bool present, bool visible)");
            builder.AppendLine("        {");
            builder.AppendLine("            Advance = advance;");
            builder.AppendLine("            PlaneLeft = planeLeft;");
            builder.AppendLine("            PlaneBottom = planeBottom;");
            builder.AppendLine("            PlaneRight = planeRight;");
            builder.AppendLine("            PlaneTop = planeTop;");
            builder.AppendLine("            UvMinX = uvMinX;");
            builder.AppendLine("            UvMinY = uvMinY;");
            builder.AppendLine("            UvMaxX = uvMaxX;");
            builder.AppendLine("            UvMaxY = uvMaxY;");
            builder.AppendLine("            Present = present;");
            builder.AppendLine("            Visible = visible;");
            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine();
            builder.AppendLine("    /// <summary>");
            builder.AppendLine("    /// Baked MSDF metrics for printable ASCII, plus U+25A1 for unsupported characters.");
            builder.AppendLine("    /// </summary>");
            builder.AppendLine("    internal static class TextGlyphTable");
            builder.AppendLine("    {");
            builder.AppendLine("        internal const float DistanceRange = " + Literal(distanceRange) + ";");
            builder.AppendLine("        internal const float LineHeight = " + Literal(lineHeight) + ";");
            builder.AppendLine("        internal const int AtlasWidth = " + width + ";");
            builder.AppendLine("        internal const int AtlasHeight = " + height + ";");
            builder.AppendLine();
            builder.AppendLine("        internal const char MissingCharacter = '\\u25A1';");
            builder.AppendLine("        internal static readonly GlyphInfo MissingGlyph = " + missing + ";");
            builder.AppendLine();
            builder.AppendLine("        internal static GlyphInfo GetGlyph(char character)");
            builder.AppendLine("        {");
            builder.AppendLine("            if (character < Glyphs.Length)");
            builder.AppendLine("            {");
            builder.AppendLine("                GlyphInfo glyph = Glyphs[character];");
            builder.AppendLine("                if (glyph.Present)");
            builder.AppendLine("                {");
            builder.AppendLine("                    return glyph;");
            builder.AppendLine("                }");
            builder.AppendLine("            }");
            builder.AppendLine();
            builder.AppendLine("            return MissingGlyph;");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        internal static readonly GlyphInfo[] Glyphs = CreateGlyphs();");
            builder.AppendLine();
            builder.AppendLine("        private static GlyphInfo[] CreateGlyphs()");
            builder.AppendLine("        {");
            builder.AppendLine("            var glyphs = new GlyphInfo[128];");

            int search = 0;
            while ((search = json.IndexOf("\"unicode\":", search, StringComparison.Ordinal)) >= 0)
            {
                int next = json.IndexOf("\"unicode\":", search + 10, StringComparison.Ordinal);
                int end = next < 0 ? json.IndexOf("],\"kerning\"", search, StringComparison.Ordinal) : next;
                string chunk = json.Substring(search, end - search);
                int unicode = (int)ReadFloat(chunk, "unicode");
                if (unicode <= 127)
                {
                    builder.AppendLine("            glyphs[" + unicode + "] = " + GlyphLiteral(chunk, width, height) + ";");
                }

                search = end;
            }

            builder.AppendLine("            return glyphs;");
            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine("}");

            File.WriteAllText(Path.GetFullPath(GlyphTablePath), builder.ToString());
        }

        private static void CreateMaterialIfMissing()
        {
            if (AssetDatabase.LoadAssetAtPath<Material>(MaterialPath) != null)
            {
                return;
            }

            if (!File.Exists(AtlasPngPath) || Shader.Find("UGizmo/Text") == null)
            {
                return;
            }

            CreateMaterial();
        }

        private static void CreateMaterial()
        {
            Shader shader = Shader.Find("UGizmo/Text");
            if (shader == null)
            {
                Debug.LogError("UGizmo/Text shader was not found.");
                return;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(shader) { name = "CommonText" };
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            else
            {
                material.shader = shader;
            }

            foreach (UnityEngine.Object subAsset in AssetDatabase.LoadAllAssetsAtPath(MaterialPath))
            {
                if (subAsset is Texture2D)
                {
                    AssetDatabase.RemoveObjectFromAsset(subAsset);
                }
            }

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            if (!texture.LoadImage(File.ReadAllBytes(AtlasPngPath)))
            {
                Debug.LogError("Failed to decode the MSDF atlas.");
                return;
            }

            texture.name = "CommonTextAtlas";
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.anisoLevel = 1;

            AssetDatabase.AddObjectToAsset(texture, material);
            material.SetTexture("_MainTex", texture);
            material.SetFloat("_PxRange", ReadFloat(File.ReadAllText(AtlasJsonPath), "distanceRange"));
            material.SetFloat("_ZTestOccluded", (float)UnityEngine.Rendering.CompareFunction.Greater);
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(MaterialPath);
        }

        private static string GlyphLiteral(string chunk, int width, int height)
        {
            float advance = ReadFloat(chunk, "advance");
            if (!chunk.Contains("\"planeBounds\""))
            {
                return "new GlyphInfo(" + Literal(advance) + ", 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, true, false)";
            }

            float planeLeft = ReadFloat(chunk, "left");
            float planeBottom = ReadFloat(chunk, "bottom");
            float planeRight = ReadFloat(chunk, "right");
            float planeTop = ReadFloat(chunk, "top");
            int atlas = chunk.IndexOf("\"atlasBounds\"", StringComparison.Ordinal);
            string atlasChunk = chunk.Substring(atlas);
            float u0 = ReadFloat(atlasChunk, "left") / width;
            float v0 = ReadFloat(atlasChunk, "bottom") / height;
            float u1 = ReadFloat(atlasChunk, "right") / width;
            float v1 = ReadFloat(atlasChunk, "top") / height;
            return "new GlyphInfo(" + Literal(advance) + ", " + Literal(planeLeft) + ", " + Literal(planeBottom) + ", "
                   + Literal(planeRight) + ", " + Literal(planeTop) + ", " + Literal(u0) + ", "
                   + Literal(v0) + ", " + Literal(u1) + ", " + Literal(v1) + ", true, true)";
        }

        private static float ReadFloat(string json, string name)
        {
            Match match = Regex.Match(json, "\"" + name + "\"\\s*:\\s*(-?[0-9]+(?:\\.[0-9]+)?(?:[eE][+-]?[0-9]+)?)");
            if (!match.Success)
            {
                throw new InvalidOperationException("Missing " + name + " in atlas json.");
            }

            return float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        private static string Literal(float value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture) + "f";
        }
    }
}
