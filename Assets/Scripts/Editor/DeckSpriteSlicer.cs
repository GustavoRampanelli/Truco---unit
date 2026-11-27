using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace Truco.Editor
{
    public static class DeckSpriteSlicer
    {
        private const string DeckSheetPath = "Assets/Art/Cards/8BitDeck_BaralhoEspanhol.png";
        private const int CellWidth = 142;
        private const int CellHeight = 190;
        private const int TotalHeight = 760;

        public static int SliceDeckAndConfigureTextures()
        {
            var importer = AssetImporter.GetAtPath(DeckSheetPath) as TextureImporter;
            if (importer == null)
                throw new InvalidOperationException($"TextureImporter não encontrado em {DeckSheetPath}");

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 100f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();

            var editCapability = dataProvider.GetDataProvider<ISpriteFrameEditCapability>();
            if (editCapability == null)
                throw new InvalidOperationException("ISpriteFrameEditCapability não suportado. Abortado.");

            var cap = editCapability.GetEditCapability();
            if (!cap.HasCapability(EEditCapability.CreateAndDeleteSprite) ||
                !cap.HasCapability(EEditCapability.EditSpriteRect) ||
                !cap.HasCapability(EEditCapability.EditSpriteName) ||
                !cap.HasCapability(EEditCapability.EditPivot))
            {
                throw new InvalidOperationException("Capacidades obrigatórias de edição de sprite ausentes. Abortado.");
            }

            var nameFileIdProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();

            string[] suitNames = { "BASTOS", "COPAS", "OROS", "ESPADAS" };
            int[] values = { 1, 2, 3, 4, 5, 6, 7, 10, 11, 12 };
            var colMap = new Dictionary<int, int>
            {
                { 1, 12 }, { 2, 0 }, { 3, 1 }, { 4, 2 }, { 5, 3 },
                { 6, 4 }, { 7, 5 }, { 10, 8 }, { 11, 9 }, { 12, 11 }
            };

            var rects = new List<SpriteRect>();
            var pairs = new List<SpriteNameFileIdPair>();

            for (int row = 0; row < 4; row++)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    int val = values[i];
                    int col = colMap[val];
                    string spriteName = $"{suitNames[row]}_{val}";
                    GUID guid = GUID.Generate();

                    rects.Add(new SpriteRect
                    {
                        name = spriteName,
                        spriteID = guid,
                        rect = new Rect(col * CellWidth, TotalHeight - (row + 1) * CellHeight, CellWidth, CellHeight),
                        pivot = new Vector2(0.5f, 0.5f),
                        alignment = SpriteAlignment.Center,
                        border = Vector4.zero
                    });
                    pairs.Add(new SpriteNameFileIdPair(spriteName, guid));
                }
            }

            dataProvider.SetSpriteRects(rects.ToArray());
            if (nameFileIdProvider != null)
            {
                nameFileIdProvider.SetNameFileIdPairs(pairs);
            }
            dataProvider.Apply();
            importer.SaveAndReimport();

            ConfigureSingleSprite("Assets/Art/Cards/card_back_8bit.png", FilterMode.Point, uncompressed: true);
            ConfigureSingleSprite("Assets/Art/Environment/table_wood_texture.png", FilterMode.Point, uncompressed: true);

            string[] smoothPaths =
            {
                "Assets/Art/Characters/opponent_gaucho_portrait.png",
                "Assets/Art/Characters/opponent_in_scene_clean.png",
                "Assets/Art/Characters/opponent_in_scene_transparent.png",
                "Assets/Art/Environment/ref_cenario_boteco_interior.jpeg",
                "Assets/Art/Environment/concept_cartas_balatro_truco.png",
                "Assets/Art/Jokers/joker_argentino.png",
                "Assets/Art/Jokers/joker_banana.png",
                "Assets/Art/Jokers/joker_cherries.png",
                "Assets/Art/Jokers/joker_jimbo_1.png",
                "Assets/Art/Jokers/joker_jimbo_2.png",
                "Assets/Art/Jokers/joker_0.png",
                "Assets/Art/Jokers/joker_1.png",
                "Assets/Art/Jokers/joker_2.png",
                "Assets/Art/Jokers/joker_3.png",
                "Assets/Art/Jokers/joker_4.png"
            };
            foreach (string path in smoothPaths)
            {
                ConfigureSingleSprite(path, FilterMode.Bilinear, uncompressed: false);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            int count = 0;
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(DeckSheetPath))
            {
                if (obj is Sprite) count++;
            }
            return count;
        }

        private static void ConfigureSingleSprite(string assetPath, FilterMode filterMode, bool uncompressed)
        {
            var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti == null) return;

            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100f;
            ti.filterMode = filterMode;
            ti.mipmapEnabled = false;
            if (uncompressed)
            {
                ti.textureCompression = TextureImporterCompression.Uncompressed;
            }
            ti.SaveAndReimport();
        }
    }
}
