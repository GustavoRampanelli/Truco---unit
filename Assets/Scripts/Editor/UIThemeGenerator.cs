using System.IO;
using UnityEditor;
using UnityEngine;

namespace Truco.Editor
{
    public static class UIThemeGenerator
    {
        private const string OutputDir = "Assets/Art/UI";

        [MenuItem("Truco/Generate UI Theme Sprites")]
        public static void GenerateAll()
        {
            if (!Directory.Exists(OutputDir))
                Directory.CreateDirectory(OutputDir);

            GenerateRusticWoodPanel(Path.Combine(OutputDir, "Panel_Wood.png"), 96, 14f);

            GenerateRoundedPanel(Path.Combine(OutputDir, "Panel_Felt.png"), 96, 18f,
                new Color(0.06f, 0.22f, 0.11f, 0.97f),
                new Color(0.09f, 0.29f, 0.15f, 0.97f),
                new Color(0.78f, 0.62f, 0.22f, 0.95f),
                new Color(0.18f, 0.10f, 0.05f, 1f), 3.0f);

            GenerateRoundedPanel(Path.Combine(OutputDir, "Panel_Parchment.png"), 64, 12f,
                new Color(0.95f, 0.91f, 0.80f, 0.98f),
                new Color(0.98f, 0.95f, 0.86f, 0.98f),
                new Color(0.32f, 0.20f, 0.10f, 1f),
                new Color(0.15f, 0.09f, 0.05f, 1f), 2.0f);

            GenerateBevelButton(Path.Combine(OutputDir, "Button_Bevel.png"), 64, 12f);
            GenerateCardSlot(Path.Combine(OutputDir, "Slot_Card.png"), 64, 10f);
            GenerateRoundedPanel(Path.Combine(OutputDir, "Card_Face_Bg.png"), 64, 7f,
                new Color(0.97f, 0.97f, 0.95f, 1f),
                new Color(1.00f, 1.00f, 0.99f, 1f),
                new Color(0.84f, 0.82f, 0.78f, 1f),
                new Color(0.10f, 0.08f, 0.06f, 1f), 1.5f);

            AssetDatabase.Refresh();

            Configure9Slice(Path.Combine(OutputDir, "Panel_Wood.png"), new Vector4(20, 20, 20, 20));
            Configure9Slice(Path.Combine(OutputDir, "Panel_Felt.png"), new Vector4(24, 24, 24, 24));
            Configure9Slice(Path.Combine(OutputDir, "Panel_Parchment.png"), new Vector4(16, 16, 16, 16));
            Configure9Slice(Path.Combine(OutputDir, "Button_Bevel.png"), new Vector4(16, 18, 16, 16));
            Configure9Slice(Path.Combine(OutputDir, "Slot_Card.png"), new Vector4(14, 14, 14, 14));
            Configure9Slice(Path.Combine(OutputDir, "Card_Face_Bg.png"), new Vector4(12, 12, 12, 12));

            GenerateMoodIcon(Path.Combine(OutputDir, "Mood_Calmo.png"), 0);
            GenerateMoodIcon(Path.Combine(OutputDir, "Mood_Desconfiado.png"), 1);
            GenerateMoodIcon(Path.Combine(OutputDir, "Mood_Irritado.png"), 2);
            GenerateMoodIcon(Path.Combine(OutputDir, "Mood_Euforico.png"), 3);

            // New Balatro + Boteco Hybrid Sprites
            GenerateRoundedPanel(Path.Combine(OutputDir, "Panel_LousaNeon.png"), 96, 12f,
                new Color(0.05f, 0.11f, 0.08f, 0.96f),
                new Color(0.07f, 0.15f, 0.11f, 0.96f),
                new Color(0.20f, 0.90f, 0.95f, 1f),
                new Color(0.85f, 0.25f, 0.85f, 1f), 2.5f);

            GenerateRoundedPanel(Path.Combine(OutputDir, "Panel_MetalBox.png"), 96, 12f,
                new Color(0.07f, 0.08f, 0.11f, 0.95f),
                new Color(0.11f, 0.13f, 0.17f, 0.95f),
                new Color(0.45f, 0.58f, 0.72f, 1f),
                new Color(0.04f, 0.04f, 0.06f, 1f), 2.5f);

            GenerateDashedVazaBox(Path.Combine(OutputDir, "Slot_Vaza_Inactive.png"), 96, 12f,
                new Color(0.05f, 0.04f, 0.07f, 0.68f), new Color(0.55f, 0.35f, 0.85f, 0.75f));

            GenerateRoundedPanel(Path.Combine(OutputDir, "Slot_Vaza_Active.png"), 96, 12f,
                new Color(0.12f, 0.10f, 0.04f, 0.55f),
                new Color(0.18f, 0.14f, 0.05f, 0.55f),
                new Color(1.00f, 0.84f, 0.22f, 1f),
                new Color(1.00f, 0.65f, 0.10f, 1f), 3.0f);

            GenerateRoundedPanel(Path.Combine(OutputDir, "Banner_Turn_Green.png"), 64, 10f,
                new Color(0.08f, 0.58f, 0.22f, 0.96f),
                new Color(0.16f, 0.78f, 0.32f, 0.96f),
                new Color(0.45f, 1.00f, 0.55f, 1f),
                new Color(0.04f, 0.22f, 0.08f, 1f), 2.0f);

            GenerateLampAndCone(Path.Combine(OutputDir, "Lamp_Pendant.png"), Path.Combine(OutputDir, "Lamp_Cone.png"));
            GenerateMatchstick(Path.Combine(OutputDir, "Chalk_Match.png"));
            GenerateHeartIcon(Path.Combine(OutputDir, "Icon_Heart.png"));

            // Checkpoint 24: Rustic Boteco Props & Notepad
            GenerateWornFelt(Path.Combine(OutputDir, "Panel_Felt.png"), 128, 18f);
            GenerateNotepadPanel(Path.Combine(OutputDir, "Panel_Notepad.png"), 96, 10f);
            GenerateDrinkStain(Path.Combine(OutputDir, "Boteco_Stain.png"));
            GenerateChipStack(Path.Combine(OutputDir, "Boteco_Chips.png"));
            GenerateChalkMatchHand(Path.Combine(OutputDir, "Chalk_Match.png"));

            AssetDatabase.Refresh();
            ConfigureMoodSprite(Path.Combine(OutputDir, "Mood_Calmo.png"));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Mood_Desconfiado.png"));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Mood_Irritado.png"));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Mood_Euforico.png"));
            Configure9Slice(Path.Combine(OutputDir, "Panel_LousaNeon.png"), new Vector4(20, 20, 20, 20));
            Configure9Slice(Path.Combine(OutputDir, "Panel_MetalBox.png"), new Vector4(20, 20, 20, 20));
            Configure9Slice(Path.Combine(OutputDir, "Slot_Vaza_Inactive.png"), new Vector4(18, 18, 18, 18));
            Configure9Slice(Path.Combine(OutputDir, "Slot_Vaza_Active.png"), new Vector4(20, 20, 20, 20));
            Configure9Slice(Path.Combine(OutputDir, "Banner_Turn_Green.png"), new Vector4(14, 14, 14, 14));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Lamp_Pendant.png"));
            ConfigureSmoothSprite(Path.Combine(OutputDir, "Lamp_Cone.png"));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Chalk_Match.png"));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Icon_Heart.png"));
            Configure9Slice(Path.Combine(OutputDir, "Panel_Notepad.png"), new Vector4(16, 16, 16, 22));
            ConfigureSmoothSprite(Path.Combine(OutputDir, "Boteco_Stain.png"));
            ConfigureMoodSprite(Path.Combine(OutputDir, "Boteco_Chips.png"));

            AssetDatabase.SaveAssets();
            Debug.Log("✅ UI Theme Sprites arredondados gerados!");
        }

        private static void GenerateRusticWoodPanel(string path, int size, float radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var woodDark = new Color(0.14f, 0.08f, 0.05f, 0.96f);
            var woodLight = new Color(0.21f, 0.12f, 0.07f, 0.96f);
            var woodGrain = new Color(0.11f, 0.06f, 0.03f, 0.96f);
            var brassBorder = new Color(0.78f, 0.58f, 0.20f, 1f);
            var outerDark = new Color(0.05f, 0.03f, 0.02f, 1f);
            var rivetGold = new Color(0.95f, 0.78f, 0.30f, 1f);

            for (int y = 0; y < size; y++)
            {
                float tY = (float)y / (size - 1);
                Color baseWood = Color.Lerp(woodDark, woodLight, tY);

                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    // Corner brass rivets
                    int dx = Mathf.Min(x, size - 1 - x);
                    int dy = Mathf.Min(y, size - 1 - y);
                    bool isRivet = (dx >= 7 && dx <= 10 && dy >= 7 && dy <= 10);

                    Color c;
                    if (sdf > -1.8f)
                        c = outerDark;
                    else if (sdf > -4.2f)
                        c = brassBorder;
                    else if (sdf > -5.5f)
                        c = outerDark;
                    else if (isRivet)
                        c = rivetGold;
                    else
                    {
                        // Subtle rustic horizontal plank grain
                        float grain = Mathf.Sin(y * 0.45f + Mathf.Sin(x * 0.18f) * 1.5f);
                        c = (grain > 0.65f || (y % 24 == 0)) ? woodGrain : baseWood;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateRoundedPanel(string path, int size, float radius,
            Color bottomColor, Color topColor, Color innerBorder, Color outerBorder, float borderWidth)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                float tY = (float)y / (size - 1);
                Color grad = Color.Lerp(bottomColor, topColor, tY);

                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float alpha = Mathf.Clamp01(0.5f - sdf);
                    Color c;
                    if (sdf > -1.5f)
                        c = outerBorder;
                    else if (sdf > -1.5f - borderWidth)
                        c = innerBorder;
                    else
                        c = grad;

                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateBevelButton(string path, int size, float radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                float tY = (float)y / (size - 1);
                Color body = Color.Lerp(new Color(0.72f, 0.72f, 0.72f, 1f), new Color(1f, 1f, 1f, 1f), tY);

                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                        continue;
                    }

                    float alpha = Mathf.Clamp01(0.5f - sdf);
                    Color c;
                    if (sdf > -1.5f)
                        c = new Color(0.08f, 0.05f, 0.03f, 1f);
                    else if (y < 6)
                        c = new Color(0.45f, 0.45f, 0.45f, 1f);
                    else if (sdf > -3.0f && y > size * 0.5f)
                        c = new Color(1f, 1f, 1f, 1f);
                    else
                        c = body;

                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateCardSlot(string path, int size, float radius)
        {
            // Very subtle worn chalk mark on felt (no harsh wireframe)
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var fill = new Color(0f, 0f, 0f, 0.14f);
            var border = new Color(0.85f, 0.88f, 0.78f, 0.24f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f) { tex.SetPixel(x, y, Color.clear); continue; }
                    float alpha = Mathf.Clamp01(0.5f - sdf);
                    bool chalkGap = ((x * 7 + y * 13) % 11) < 3;
                    Color c = (sdf > -1.8f && !chalkGap) ? border : fill;
                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static float RoundedRectSDF(float px, float py, float w, float h, float r)
        {
            float hx = w * 0.5f - r;
            float hy = h * 0.5f - r;
            float dx = Mathf.Abs(px - w * 0.5f) - hx;
            float dy = Mathf.Abs(py - h * 0.5f) - hy;
            float outDist = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f) + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f));
            float inDist = Mathf.Min(Mathf.Max(dx, dy), 0f);
            return outDist + inDist - r;
        }

        private static void SavePng(Texture2D tex, string path)
        {
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        private static void GenerateDashedVazaBox(string path, int size, float radius, Color fill, Color border)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f) { tex.SetPixel(x, y, Color.clear); continue; }
                    float alpha = Mathf.Clamp01(0.5f - sdf);
                    bool onEdge = sdf > -2.5f;
                    bool dash = ((x + y) % 10) < 6;
                    Color c = onEdge ? (dash ? border : Color.clear) : fill;
                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateLampAndCone(string lampPath, string conePath)
        {
            // Pendant lamp shade 64x48
            int lw = 64, lh = 48;
            var ltex = new Texture2D(lw, lh, TextureFormat.RGBA32, false);
            for (int y = 0; y < lh; y++)
            {
                for (int x = 0; x < lw; x++)
                {
                    Color c = Color.clear;
                    if (x >= 30 && x <= 33 && y >= 32) c = new Color(0.12f, 0.10f, 0.08f, 1f); // cord
                    float dx = (x - 31.5f) / 26f;
                    float ny = (y - 10f) / 22f;
                    if (y >= 10 && y <= 32 && Mathf.Abs(dx) <= Mathf.Lerp(1.0f, 0.25f, ny))
                    {
                        c = Color.Lerp(new Color(0.14f, 0.14f, 0.16f, 1f), new Color(0.28f, 0.26f, 0.24f, 1f), 1f - Mathf.Abs(dx));
                    }
                    // Warm bulb glow underneath
                    float bx = (x - 31.5f) / 7f;
                    float by = (y - 9f) / 6f;
                    if (bx * bx + by * by <= 1f) c = new Color(1.0f, 0.88f, 0.48f, 1f);
                    ltex.SetPixel(x, y, c);
                }
            }
            SavePng(ltex, lampPath);

            // Pure radial warm light glow 256x256 (zero straight edges anywhere)
            int cw = 256, ch = 256;
            var ctex = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
            for (int y = 0; y < ch; y++)
            {
                float ny = ((y + 0.5f) / ch - 0.5f) * 2f;
                for (int x = 0; x < cw; x++)
                {
                    float nx = ((x + 0.5f) / cw - 0.5f) * 2f;
                    float dist = Mathf.Sqrt(nx * nx + ny * ny);
                    float falloff = Mathf.InverseLerp(0.95f, 0.0f, dist);
                    falloff = falloff * falloff * (3f - 2f * falloff);
                    ctex.SetPixel(x, y, new Color(1.0f, 0.72f, 0.28f, falloff * 0.20f));
                }
            }
            SavePng(ctex, conePath);
        }

        private static void GenerateWornFelt(string path, int size, float radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                float tY = (float)y / (size - 1);
                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f) { tex.SetPixel(x, y, Color.clear); continue; }
                    float alpha = Mathf.Clamp01(0.5f - sdf);

                    // Subtle woven fabric noise + worn darkening near rim
                    float weave = (((x + y) % 2 == 0) ? 0.015f : -0.015f) + Mathf.Sin(x * 0.7f) * Mathf.Cos(y * 0.7f) * 0.012f;
                    float edgeWear = Mathf.Clamp01(-sdf / 18f);
                    Color baseCol = Color.Lerp(new Color(0.05f, 0.17f, 0.09f, 0.98f), new Color(0.09f, 0.28f, 0.14f, 0.98f), edgeWear * 0.7f + tY * 0.3f);
                    baseCol.r += weave; baseCol.g += weave; baseCol.b += weave;

                    Color c;
                    if (sdf > -2.5f) c = new Color(0.14f, 0.08f, 0.04f, 1f);
                    else if (sdf > -5.0f) c = new Color(0.68f, 0.52f, 0.18f, 1f);
                    else c = baseCol;

                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateNotepadPanel(string path, int size, float radius)
        {
            // Crumpled ruled paper notepad with dark wood clip at top
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float sdf = RoundedRectSDF(x + 0.5f, y + 0.5f, size, size, radius);
                    if (sdf > 0.5f) { tex.SetPixel(x, y, Color.clear); continue; }
                    float alpha = Mathf.Clamp01(0.5f - sdf);

                    float paperNoise = Mathf.Sin(x * 0.35f + y * 0.22f) * 0.025f;
                    Color paper = new Color(0.93f + paperNoise, 0.88f + paperNoise, 0.74f + paperNoise, 0.98f);
                    if (y % 12 == 0 && y > 10 && y < size - 14)
                        paper = Color.Lerp(paper, new Color(0.45f, 0.60f, 0.78f, 1f), 0.32f); // ruled blue line

                    Color c;
                    if (sdf > -1.8f) c = new Color(0.22f, 0.15f, 0.09f, 1f);
                    else if (y > size - 10) c = new Color(0.28f, 0.18f, 0.10f, 1f); // top notepad binding
                    else c = paper;

                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateDrinkStain(string path)
        {
            int s = 96;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = (x - s * 0.5f);
                    float dy = (y - s * 0.5f);
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float wobble = Mathf.Sin(Mathf.Atan2(dy, dx) * 5f) * 1.8f;
                    float ring = Mathf.Exp(-Mathf.Pow((r - (36f + wobble)) / 3.2f, 2f));
                    float puddle = (r < 34f) ? 0.06f : 0f;
                    float a = Mathf.Clamp01(ring * 0.28f + puddle);
                    tex.SetPixel(x, y, new Color(0.18f, 0.06f, 0.03f, a));
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateChipStack(string path)
        {
            int w = 48, h = 64;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, Color.clear);

            // Draw 5 stacked casino/boteco chips
            Color[] chipCols = {
                new Color(0.75f, 0.16f, 0.16f, 1f),
                new Color(0.16f, 0.45f, 0.78f, 1f),
                new Color(0.88f, 0.68f, 0.18f, 1f),
                new Color(0.75f, 0.16f, 0.16f, 1f),
                new Color(0.88f, 0.68f, 0.18f, 1f)
            };
            for (int i = 0; i < 5; i++)
            {
                int cy = 12 + i * 8;
                int cx = 24 + (i % 2 == 0 ? -1 : 1);
                for (int y = cy - 8; y <= cy + 8; y++)
                {
                    for (int x = cx - 18; x <= cx + 18; x++)
                    {
                        if (x < 0 || x >= w || y < 0 || y >= h) continue;
                        float nx = (x - cx) / 17f;
                        float ny = (y - cy) / 7f;
                        float d = nx * nx + ny * ny;
                        if (d <= 1f)
                        {
                            Color c = d > 0.72f ? new Color(0.12f, 0.08f, 0.06f, 1f)
                                    : (Mathf.Abs(nx) > 0.55f && ((x + y) % 4 < 2)) ? Color.white
                                    : chipCols[i];
                            tex.SetPixel(x, y, c);
                        }
                    }
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateChalkMatchHand(string path)
        {
            // Hand-drawn pen/pencil tally mark for the paper notepad
            int w = 8, h = 28;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int jitter = (y / 7) % 2;
                    bool stroke = (x >= 3 + jitter && x <= 4 + jitter && y >= 3 && y <= 24);
                    tex.SetPixel(x, y, stroke ? new Color(0.14f, 0.16f, 0.35f, 0.95f) : Color.clear);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateHeartIcon(string path)
        {
            int s = 16;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            string[] rows = {
                "................",
                "................",
                "..XXXX....XXXX..",
                ".XRRRRX..XRRRRX.",
                "XRRWRRRXXRRRRRRX",
                "XRRWRRRRRRRRRRRX",
                "XRRRRRRRRRRRRRRX",
                ".XRRRRRRRRRRRRX.",
                "..XRRRRRRRRRRX..",
                "...XRRRRRRRRX...",
                "....XRRRRRRX....",
                ".....XRRRRX.....",
                "......XRRX......",
                ".......XX.......",
                "................",
                "................"
            };
            for (int y = 0; y < s; y++)
            {
                string row = rows[s - 1 - y];
                for (int x = 0; x < s; x++)
                {
                    char ch = row[x];
                    Color c = ch == 'X' ? new Color(0.18f, 0.03f, 0.08f, 1f)
                            : ch == 'R' ? new Color(0.98f, 0.22f, 0.45f, 1f)
                            : ch == 'W' ? new Color(1.00f, 0.80f, 0.88f, 1f)
                            : Color.clear;
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void GenerateMatchstick(string path)
        {
            int w = 8, h = 28;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = Color.clear;
                    if (x >= 3 && x <= 4 && y >= 2 && y <= 21) c = new Color(0.88f, 0.76f, 0.52f, 1f);
                    if (x >= 2 && x <= 5 && y >= 20 && y <= 25) c = new Color(0.98f, 0.32f, 0.14f, 1f);
                    if (x >= 3 && x <= 4 && y >= 23 && y <= 26) c = new Color(1.00f, 0.85f, 0.30f, 1f);
                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void ConfigureSmoothSprite(string path)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = FilterMode.Bilinear;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }

        private static void GenerateMoodIcon(string path, int moodIndex)
        {
            // 0=Calmo (green), 1=Desconfiado (amber), 2=Irritado (red), 3=Euforico (cyan/gold)
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color fill = moodIndex switch
            {
                0 => new Color(0.32f, 0.85f, 0.42f, 1f),
                1 => new Color(0.98f, 0.78f, 0.22f, 1f),
                2 => new Color(0.95f, 0.26f, 0.24f, 1f),
                _ => new Color(0.30f, 0.78f, 1.00f, 1f)
            };
            Color dark = new Color(0.08f, 0.05f, 0.04f, 1f);
            Color white = new Color(1f, 0.98f, 0.90f, 1f);

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = x + 0.5f - s * 0.5f;
                    float dy = y + 0.5f - s * 0.5f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 11f) { tex.SetPixel(x, y, Color.clear); continue; }
                    if (r > 9.5f) { tex.SetPixel(x, y, dark); continue; }

                    Color c = fill;

                    // Eyes (y around 14-15, x around 7-8 and 15-16)
                    bool leftEye = (x >= 7 && x <= 8 && y >= 13 && y <= 15);
                    bool rightEye = (x >= 15 && x <= 16 && y >= 13 && y <= 15);

                    if (moodIndex == 0) // Calmo: calm eyes + gentle smile
                    {
                        if (leftEye || rightEye) c = dark;
                        if (y == 7 && x >= 9 && x <= 14) c = dark;
                        if (y == 8 && (x == 8 || x == 15)) c = dark;
                    }
                    else if (moodIndex == 1) // Desconfiado: narrowed eyes + flat/tilted mouth
                    {
                        if ((y == 14 && x >= 6 && x <= 9) || (y == 14 && x >= 14 && x <= 17)) c = dark;
                        if ((y == 16 && x >= 14 && x <= 17)) c = dark; // raised brow
                        if ((y == 7 && x >= 9 && x <= 12) || (y == 8 && x >= 13 && x <= 15)) c = dark;
                    }
                    else if (moodIndex == 2) // Irritado: angry brows + frown
                    {
                        if (leftEye || rightEye) c = dark;
                        if ((y == 17 && (x == 6 || x == 17)) || (y == 16 && (x == 7 || x == 8 || x == 15 || x == 16))) c = dark;
                        if (y == 8 && x >= 9 && x <= 14) c = dark;
                        if (y == 7 && (x == 8 || x == 15)) c = dark;
                    }
                    else // Euforico: happy arc eyes + big grin
                    {
                        if ((y == 15 && (x == 7 || x == 8 || x == 15 || x == 16)) || (y == 14 && (x == 6 || x == 9 || x == 14 || x == 17))) c = dark;
                        if ((y == 8 || y == 7) && x >= 8 && x <= 15) c = white;
                        if ((y == 9 && x >= 8 && x <= 15) || (y == 6 && x >= 9 && x <= 14)) c = dark;
                    }

                    tex.SetPixel(x, y, c);
                }
            }
            SavePng(tex, path);
        }

        private static void ConfigureMoodSprite(string path)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }

        private static void Configure9Slice(string path, Vector4 border)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) return;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = FilterMode.Point;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.spriteBorder = border;
            ti.SaveAndReimport();
        }
    }
}
