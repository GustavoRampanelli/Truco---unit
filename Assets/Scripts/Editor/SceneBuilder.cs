using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace Truco.Editor
{
    public static class SceneBuilder
    {
        private static Sprite _panelWood;
        private static Sprite _panelFelt;
        private static Sprite _panelParchment;
        private static Sprite _btnBevel;
        private static Sprite _slotCard;
        private static Sprite _cardFaceBg;
        private static Sprite[] _moodSprites;
        private static Sprite _lousaNeon;
        private static Sprite _metalBox;
        private static Sprite _vazaActive;
        private static Sprite _vazaInactive;
        private static Sprite _bannerTurnGreen;
        private static Sprite _lampPendant;
        private static Sprite _lampCone;
        private static Sprite _chalkMatch;
        private static Sprite _heartIcon;
        private static Sprite _notepadPanel;
        private static Sprite _stainSprite;
        private static Sprite _chipsSprite;
        private static Material _swirlMat;
        private static Material _crtMat;
        private static Material _holoMat;
        private static Material _fireBorderMat;
        private static Material _additiveMat;
        private static TMP_FontAsset _titleFont;

        [MenuItem("Truco/Build Boteco Scene")]
        public static void BuildScene()
        {
            // Clean up previous instances if rebuilding
            string[] toDestroy = { "MainCanvas", "EventSystem", "SoundManager", "GameFlowController", "CardPrefab" };
            foreach (var objName in toDestroy)
            {
                var existing = GameObject.Find(objName);
                if (existing != null) Object.DestroyImmediate(existing);
            }

            // Ensure Main Camera is configured for Perspective UI (for 3D table tilt)
            var cam = Camera.main;
            if (cam != null)
            {
                cam.orthographic = false;
                cam.fieldOfView = 45f;
                cam.nearClipPlane = 0.1f;
                cam.backgroundColor = new Color(0.06f, 0.04f, 0.03f, 1f);
            }

            // Load assets
            var spriteDb = AssetDatabase.LoadAssetAtPath<Presentation.CardSpriteDatabase>("Assets/Resources/CardSpriteDatabase.asset");
            var cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/CardPrefab.prefab");
            var jokerSaleItem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/JokerSaleItem.prefab");
            var cardSaleItem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/CardSaleItem.prefab");
            var drinkItem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DrinkItem.prefab");
            var equippedJokerItem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EquippedJokerItem.prefab");
            var purgeCardItem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PurgeCardItem.prefab");
            var toastItem = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ToastItem.prefab");
            var bgmMenu = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/BGM/music_menu.mp3");
            var bgmPartida = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/BGM/music_partida.mp3");
            var opponentPortrait = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/opponent_gaucho_portrait.png");
            var opponentInScene = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Characters/opponent_in_scene_transparent.png");
            var botecoBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/ref_cenario_boteco_interior.jpeg");
            var tableWood = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/table_wood_texture.png");
            var cardBackSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Cards/card_back_8bit.png");
            _panelWood = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Panel_Wood.png");
            _panelFelt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Panel_Felt.png");
            _panelParchment = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Panel_Parchment.png");
            _btnBevel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Button_Bevel.png");
            _slotCard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Slot_Card.png");
            _cardFaceBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Card_Face_Bg.png");
            _moodSprites = new Sprite[]
            {
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Mood_Calmo.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Mood_Desconfiado.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Mood_Irritado.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Mood_Euforico.png")
            };
            _swirlMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/UI/BalatroSwirlMat.mat");
            _crtMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/UI/BalatroCRTMat.mat");
            _holoMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/UI/BalatroHoloMat.mat");
            _fireBorderMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/UI/BalatroFireBorderMat.mat");
            _lousaNeon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Panel_LousaNeon.png");
            _metalBox = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Panel_MetalBox.png");
            _vazaActive = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Slot_Vaza_Active.png");
            _vazaInactive = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Slot_Vaza_Inactive.png");
            _bannerTurnGreen = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Banner_Turn_Green.png");
            _lampPendant = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Lamp_Pendant.png");
            _lampCone = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Lamp_Cone.png");
            _chalkMatch = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Chalk_Match.png");
            _heartIcon = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Icon_Heart.png");
            _notepadPanel = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Panel_Notepad.png");
            _stainSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boteco_Stain.png");
            _chipsSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Boteco_Chips.png");
            _additiveMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/UI/BalatroAdditiveMat.mat");
            _titleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/TitleImpact_SDF.asset");

            // ========= Canvas =========
            var canvasGo = new GameObject("MainCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            if (cam != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                canvas.planeDistance = 10f;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            canvas.sortingOrder = 0;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // ========= EventSystem =========
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // ========= SoundManager =========
            var soundGo = new GameObject("SoundManager");
            var sm = soundGo.AddComponent<Presentation.SoundManager>();
            SetField(sm, "_bgmMenu", bgmMenu);
            SetField(sm, "_bgmPartida", bgmPartida);

            // ========= ToastSystem =========
            var toastContainerGo = CreatePanel(canvasGo.transform, "ToastContainer", AnchorPreset.TopStretch, new Vector2(0, -80));
            var toastVL = toastContainerGo.AddComponent<VerticalLayoutGroup>();
            toastVL.spacing = 4;
            toastVL.childAlignment = TextAnchor.UpperCenter;
            toastVL.childForceExpandWidth = false;
            toastVL.childForceExpandHeight = false;
            var toastSys = toastContainerGo.AddComponent<Presentation.ToastSystem>();
            SetField(toastSys, "_toastContainer", toastContainerGo.GetComponent<RectTransform>());
            SetField(toastSys, "_toastPrefab", toastItem);

            // ========= TITLE PANEL =========
            var titlePanel = CreateFullPanel(canvasGo.transform, "TitlePanel", new Color(0.06f, 0.04f, 0.03f));
            AddSwirlBackground(titlePanel.transform, botecoBg, new Color(0.9f, 0.9f, 0.9f, 1f));

            // Decorative tilted cards behind TitleCard
            if (spriteDb != null)
            {
                var leftCard = new GameObject("DecorCardLeft");
                leftCard.transform.SetParent(titlePanel.transform, false);
                var lcRT2 = leftCard.AddComponent<RectTransform>();
                lcRT2.anchoredPosition = new Vector2(-310, 40);
                lcRT2.sizeDelta = new Vector2(180, 240);
                lcRT2.localEulerAngles = new Vector3(0, 0, 14f);
                var lcBg = leftCard.AddComponent<Image>();
                if (_cardFaceBg != null) { lcBg.sprite = _cardFaceBg; lcBg.type = Image.Type.Sliced; }
                lcBg.raycastTarget = false;
                AddShadow(leftCard, new Color(0, 0, 0, 0.7f), new Vector2(6, -6));
                var lcArtGo = new GameObject("Art");
                lcArtGo.transform.SetParent(leftCard.transform, false);
                var lcaRT = lcArtGo.AddComponent<RectTransform>();
                lcaRT.anchorMin = Vector2.zero; lcaRT.anchorMax = Vector2.one;
                lcaRT.offsetMin = new Vector2(6, 6); lcaRT.offsetMax = new Vector2(-6, -6);
                var lcImg = lcArtGo.AddComponent<Image>();
                lcImg.sprite = spriteDb.GetCardSprite(Core.Suit.Espadas, 1);
                lcImg.preserveAspect = true;
                lcImg.raycastTarget = false;

                var rightCard = new GameObject("DecorCardRight");
                rightCard.transform.SetParent(titlePanel.transform, false);
                var rcRT2 = rightCard.AddComponent<RectTransform>();
                rcRT2.anchoredPosition = new Vector2(310, 40);
                rcRT2.sizeDelta = new Vector2(180, 240);
                rcRT2.localEulerAngles = new Vector3(0, 0, -14f);
                var rcBg = rightCard.AddComponent<Image>();
                if (_cardFaceBg != null) { rcBg.sprite = _cardFaceBg; rcBg.type = Image.Type.Sliced; }
                rcBg.raycastTarget = false;
                AddShadow(rightCard, new Color(0, 0, 0, 0.7f), new Vector2(6, -6));
                var rcArtGo = new GameObject("Art");
                rcArtGo.transform.SetParent(rightCard.transform, false);
                var rcaRT = rcArtGo.AddComponent<RectTransform>();
                rcaRT.anchorMin = Vector2.zero; rcaRT.anchorMax = Vector2.one;
                rcaRT.offsetMin = new Vector2(6, 6); rcaRT.offsetMax = new Vector2(-6, -6);
                var rcImg = rcArtGo.AddComponent<Image>();
                rcImg.sprite = spriteDb.GetCardSprite(Core.Suit.Bastos, 1);
                rcImg.preserveAspect = true;
                rcImg.raycastTarget = false;
            }

            var titleCard = CreateStyledBox(titlePanel.transform, "TitleCard", new Vector2(0, 0), new Vector2(540, 520),
                new Color(1f, 0.96f, 0.90f, 0.97f), new Color(0.83f, 0.69f, 0.22f, 0.85f));

            var titleText = CreateTMPText(titleCard.transform, "Title", "TRUCO DE BOTECO", 58, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) titleText.font = _titleFont;
            titleText.characterSpacing = 3f;
            titleText.enableVertexGradient = true;
            titleText.colorGradient = new VertexGradient(
                new Color(1.00f, 0.90f, 0.38f),
                new Color(1.00f, 0.90f, 0.38f),
                new Color(1.00f, 0.42f, 0.12f),
                new Color(1.00f, 0.42f, 0.12f));
            titleText.outlineWidth = 0.25f;
            titleText.outlineColor = new Color32(20, 10, 5, 255);
            AddShadow(titleText.gameObject, new Color(0, 0, 0, 0.95f), new Vector2(4, -5));
            var titleRT = titleText.GetComponent<RectTransform>();
            titleRT.sizeDelta = new Vector2(500, 90);
            titleRT.anchoredPosition = new Vector2(0, 165);

            var btnNewGame = CreateButton(titleCard.transform, "BtnNewGame", "NOVA PARTIDA", new Vector2(0, 50), new Vector2(320, 58), new Color(0.16f, 0.48f, 0.22f));
            var btnTutorial = CreateButton(titleCard.transform, "BtnTutorial", "TUTORIAL", new Vector2(0, -25), new Vector2(320, 52), new Color(0.16f, 0.44f, 0.82f));
            var btnRules = CreateButton(titleCard.transform, "BtnRules", "REGRAS", new Vector2(0, -90), new Vector2(320, 52), new Color(0.56f, 0.20f, 0.78f));
            var btnSound = CreateButton(titleCard.transform, "BtnToggleSound", "Som: ON", new Vector2(0, -165), new Vector2(220, 46), new Color(0.26f, 0.22f, 0.19f));

            // ========= GAME PANEL =========
            var gamePanel = CreateFullPanel(canvasGo.transform, "GamePanel", new Color(0.08f, 0.06f, 0.05f));
            AddSwirlBackground(gamePanel.transform, botecoBg, new Color(0.85f, 0.85f, 0.85f, 1f));
            gamePanel.SetActive(false);

            // Perspective Table Group (matches reference CSS: rotateX(32deg), origin 50% 82%)
            var tableGroup = new GameObject("TablePerspectiveGroup");
            tableGroup.transform.SetParent(gamePanel.transform, false);
            var tgRT = tableGroup.AddComponent<RectTransform>();
            tgRT.anchorMin = Vector2.zero;
            tgRT.anchorMax = Vector2.one;
            tgRT.pivot = new Vector2(0.5f, 0.18f);
            tgRT.offsetMin = Vector2.zero;
            tgRT.offsetMax = Vector2.zero;
            tgRT.localEulerAngles = new Vector3(32f, 0f, 0f);

            // Wooden Table Surface (raised higher to reduce empty background gap)
            var tableSurface = new GameObject("TableSurface");
            tableSurface.transform.SetParent(tableGroup.transform, false);
            var tsRT = tableSurface.AddComponent<RectTransform>();
            tsRT.anchorMin = new Vector2(-0.25f, -0.05f);
            tsRT.anchorMax = new Vector2(1.25f, 0.78f);
            tsRT.offsetMin = Vector2.zero;
            tsRT.offsetMax = Vector2.zero;
            var tsImg = tableSurface.AddComponent<Image>();
            tsImg.color = new Color(0.20f, 0.12f, 0.06f, 1f);
            tsImg.raycastTarget = false;
            AddOutline(tableSurface, new Color(0.35f, 0.20f, 0.10f, 1f), new Vector2(0, 4));

            // Green Felt Mat in center for tricks (raised slightly)
            var feltMat = CreateStyledBox(tableGroup.transform, "FeltMat", Vector2.zero, Vector2.zero,
                Color.white, new Color(0.78f, 0.62f, 0.22f, 0.70f));
            if (_panelFelt != null)
            {
                var fmImg = feltMat.GetComponent<Image>();
                fmImg.sprite = _panelFelt;
                fmImg.type = Image.Type.Sliced;
            }
            var fmRT = feltMat.GetComponent<RectTransform>();
            fmRT.anchorMin = new Vector2(0.18f, 0.34f);
            fmRT.anchorMax = new Vector2(0.84f, 0.75f);
            fmRT.offsetMin = Vector2.zero;
            fmRT.offsetMax = Vector2.zero;

            // Rustic Boteco Props on Table (Drink Stains + Physical Chip Stack)
            if (_stainSprite != null)
            {
                var stain1 = new GameObject("DrinkStain1");
                stain1.transform.SetParent(tableGroup.transform, false);
                var s1RT = stain1.AddComponent<RectTransform>();
                s1RT.anchorMin = new Vector2(0.85f, 0.52f); s1RT.anchorMax = new Vector2(0.93f, 0.65f);
                s1RT.offsetMin = Vector2.zero; s1RT.offsetMax = Vector2.zero;
                var s1Img = stain1.AddComponent<Image>();
                s1Img.sprite = _stainSprite; s1Img.preserveAspect = true; s1Img.raycastTarget = false;

                var stain2 = new GameObject("DrinkStain2");
                stain2.transform.SetParent(tableGroup.transform, false);
                var s2RT = stain2.AddComponent<RectTransform>();
                s2RT.anchorMin = new Vector2(0.08f, 0.45f); s2RT.anchorMax = new Vector2(0.15f, 0.56f);
                s2RT.offsetMin = Vector2.zero; s2RT.offsetMax = Vector2.zero;
                var s2Img = stain2.AddComponent<Image>();
                s2Img.sprite = _stainSprite; s2Img.preserveAspect = true; s2Img.raycastTarget = false;
            }
            if (_chipsSprite != null)
            {
                var chipsGo = new GameObject("TableChips");
                chipsGo.transform.SetParent(tableGroup.transform, false);
                var chRT = chipsGo.AddComponent<RectTransform>();
                chRT.anchorMin = new Vector2(0.86f, 0.60f); chRT.anchorMax = new Vector2(0.92f, 0.72f);
                chRT.offsetMin = Vector2.zero; chRT.offsetMax = Vector2.zero;
                var chImg = chipsGo.AddComponent<Image>();
                chImg.sprite = _chipsSprite; chImg.preserveAspect = true; chImg.raycastTarget = false;
                AddShadow(chipsGo, new Color(0, 0, 0, 0.6f), new Vector2(4, -4));
            }

            // Round label at top (compact tag)
            var roundBanner = CreateStyledBox(gamePanel.transform, "RoundBanner", Vector2.zero, Vector2.zero,
                new Color(0.10f, 0.07f, 0.05f, 0.88f), new Color(0.83f, 0.69f, 0.22f, 0.65f));
            var rbRT = roundBanner.GetComponent<RectTransform>();
            rbRT.anchorMin = new Vector2(0.36f, 0.946f); rbRT.anchorMax = new Vector2(0.64f, 0.988f);
            rbRT.offsetMin = Vector2.zero; rbRT.offsetMax = Vector2.zero;

            var roundLabel = CreateTMPText(roundBanner.transform, "RoundLabel", "Rodada 1", 18, TextAlignmentOptions.Center, FontStyles.Bold);
            roundLabel.color = new Color(0.96f, 0.82f, 0.35f);
            var rlRT = roundLabel.GetComponent<RectTransform>();
            rlRT.anchorMin = Vector2.zero; rlRT.anchorMax = Vector2.one;
            rlRT.offsetMin = Vector2.zero; rlRT.offsetMax = Vector2.zero;

            // Crumpled Paper Notepad Scoreboard (Top Left)
            var scorePanel = CreateStyledBox(gamePanel.transform, "Scoreboard", Vector2.zero, Vector2.zero,
                Color.white, Color.gray);
            if (_notepadPanel != null) { var spImg = scorePanel.GetComponent<Image>(); spImg.sprite = _notepadPanel; spImg.type = Image.Type.Sliced; }
            var spRT = scorePanel.GetComponent<RectTransform>();
            spRT.anchorMin = new Vector2(0.015f, 0.76f); spRT.anchorMax = new Vector2(0.26f, 0.985f);
            spRT.offsetMin = Vector2.zero; spRT.offsetMax = Vector2.zero;
            spRT.localEulerAngles = new Vector3(0, 0, 1.8f); // slight organic desk angle
            var spVL = scorePanel.AddComponent<VerticalLayoutGroup>();
            spVL.padding = new RectOffset(18, 18, 16, 12);
            spVL.spacing = 4;
            spVL.childAlignment = TextAnchor.MiddleCenter;
            spVL.childControlWidth = true; spVL.childControlHeight = true;
            spVL.childForceExpandWidth = true; spVL.childForceExpandHeight = false;

            var lousaTitle = CreateTMPText(scorePanel.transform, "LousaTitle", "TRUCO DE BOTECO", 20, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) lousaTitle.font = _titleFont;
            lousaTitle.color = new Color(0.12f, 0.14f, 0.28f);
            var ptsWinText = CreateTMPText(scorePanel.transform, "PtsToWin", "DISPUTA A 8 TENTOS", 13, TextAlignmentOptions.Center, FontStyles.Bold);
            ptsWinText.color = new Color(0.55f, 0.16f, 0.14f);

            // Player Score Row + Matches
            var pScoreRow = new GameObject("PlayerScoreRow");
            pScoreRow.transform.SetParent(scorePanel.transform, false);
            pScoreRow.AddComponent<RectTransform>();
            var psrHL = pScoreRow.AddComponent<HorizontalLayoutGroup>();
            psrHL.spacing = 6; psrHL.childAlignment = TextAnchor.MiddleLeft;
            psrHL.childControlWidth = true; psrHL.childControlHeight = true;
            psrHL.childForceExpandWidth = false; psrHL.childForceExpandHeight = false;
            pScoreRow.AddComponent<LayoutElement>().preferredHeight = 32;

            var pLbl = CreateTMPText(pScoreRow.transform, "PLbl", "Você:", 15, TextAlignmentOptions.Left, FontStyles.Bold);
            pLbl.color = new Color(0.14f, 0.16f, 0.30f);
            pLbl.gameObject.AddComponent<LayoutElement>().preferredWidth = 82;
            var pChip = CreateButtonInLayout(pScoreRow.transform, "PlayerChip", "0", new Color(0.72f, 0.10f, 0.12f), 30);
            pChip.GetComponent<LayoutElement>().preferredWidth = 44;
            Object.DestroyImmediate(pChip.GetComponent<Button>());
            var pScoreText = pChip.GetComponentInChildren<TMP_Text>();
            pScoreText.fontSize = 19;
            pScoreText.color = Color.white;

            var playerMatches = new GameObject[8];
            var pMatchRow = new GameObject("PlayerMatches");
            pMatchRow.transform.SetParent(pScoreRow.transform, false);
            pMatchRow.AddComponent<RectTransform>();
            var pmHL = pMatchRow.AddComponent<HorizontalLayoutGroup>();
            pmHL.spacing = 2; pmHL.childAlignment = TextAnchor.MiddleLeft;
            pmHL.childControlWidth = false; pmHL.childControlHeight = false;
            pMatchRow.AddComponent<LayoutElement>().flexibleWidth = 1;
            for (int m = 0; m < 8; m++)
            {
                var mGo = new GameObject($"PM_{m}");
                mGo.transform.SetParent(pMatchRow.transform, false);
                mGo.AddComponent<RectTransform>().sizeDelta = new Vector2(10, 26);
                var mImg = mGo.AddComponent<Image>();
                if (_chalkMatch != null) mImg.sprite = _chalkMatch;
                mImg.preserveAspect = true;
                mGo.SetActive(false);
                playerMatches[m] = mGo;
            }

            // Opponent Score Row + Matches
            var oScoreRow = new GameObject("OppScoreRow");
            oScoreRow.transform.SetParent(scorePanel.transform, false);
            oScoreRow.AddComponent<RectTransform>();
            var osrHL = oScoreRow.AddComponent<HorizontalLayoutGroup>();
            osrHL.spacing = 6; osrHL.childAlignment = TextAnchor.MiddleLeft;
            osrHL.childControlWidth = true; osrHL.childControlHeight = true;
            osrHL.childForceExpandWidth = false; osrHL.childForceExpandHeight = false;
            oScoreRow.AddComponent<LayoutElement>().preferredHeight = 32;

            var oLbl = CreateTMPText(oScoreRow.transform, "OLbl", "Oponente:", 15, TextAlignmentOptions.Left, FontStyles.Bold);
            oLbl.color = new Color(0.14f, 0.16f, 0.30f);
            oLbl.gameObject.AddComponent<LayoutElement>().preferredWidth = 82;
            var oChip = CreateButtonInLayout(oScoreRow.transform, "OppChip", "0", new Color(0.10f, 0.24f, 0.56f), 30);
            oChip.GetComponent<LayoutElement>().preferredWidth = 44;
            Object.DestroyImmediate(oChip.GetComponent<Button>());
            var oScoreText = oChip.GetComponentInChildren<TMP_Text>();
            oScoreText.fontSize = 19;
            oScoreText.color = Color.white;

            var oppMatches = new GameObject[8];
            var oMatchRow = new GameObject("OppMatches");
            oMatchRow.transform.SetParent(oScoreRow.transform, false);
            oMatchRow.AddComponent<RectTransform>();
            var omHL = oMatchRow.AddComponent<HorizontalLayoutGroup>();
            omHL.spacing = 2; omHL.childAlignment = TextAnchor.MiddleLeft;
            omHL.childControlWidth = false; omHL.childControlHeight = false;
            oMatchRow.AddComponent<LayoutElement>().flexibleWidth = 1;
            for (int m = 0; m < 8; m++)
            {
                var mGo = new GameObject($"OM_{m}");
                mGo.transform.SetParent(oMatchRow.transform, false);
                mGo.AddComponent<RectTransform>().sizeDelta = new Vector2(10, 26);
                var mImg = mGo.AddComponent<Image>();
                if (_chalkMatch != null) mImg.sprite = _chalkMatch;
                mImg.preserveAspect = true;
                mGo.SetActive(false);
                oppMatches[m] = mGo;
            }

            var manoIndicatorText = CreateTMPText(scorePanel.transform, "ManoIndicator", "MANO: VOCÊ", 15, TextAlignmentOptions.Center, FontStyles.Bold);
            manoIndicatorText.color = new Color(0.11f, 0.15f, 0.23f);

            // Radial warm spotlight centered on table (zero straight edges)
            var lampConeGo = new GameObject("LampLightCone");
            lampConeGo.transform.SetParent(gamePanel.transform, false);
            var lcConeRT = lampConeGo.AddComponent<RectTransform>();
            lcConeRT.anchorMin = new Vector2(0.24f, 0.22f); lcConeRT.anchorMax = new Vector2(0.84f, 0.84f);
            lcConeRT.offsetMin = Vector2.zero; lcConeRT.offsetMax = Vector2.zero;
            var lcConeImg = lampConeGo.AddComponent<Image>();
            if (_lampCone != null) lcConeImg.sprite = _lampCone;
            if (_additiveMat != null) lcConeImg.material = _additiveMat;
            lcConeImg.raycastTarget = false;

            var lampGo = new GameObject("LampPendant");
            lampGo.transform.SetParent(gamePanel.transform, false);
            var lampRT = lampGo.AddComponent<RectTransform>();
            lampRT.anchorMin = new Vector2(0.70f, 0.82f); lampRT.anchorMax = new Vector2(0.80f, 1.0f);
            lampRT.offsetMin = Vector2.zero; lampRT.offsetMax = Vector2.zero;
            var lampImg = lampGo.AddComponent<Image>();
            if (_lampPendant != null) lampImg.sprite = _lampPendant;
            lampImg.preserveAspect = true;
            lampImg.raycastTarget = false;

            // Menu / Pause button (top right)
            var btnTablePause = CreateButton(gamePanel.transform, "BtnTablePause", "MENU", Vector2.zero, Vector2.zero, new Color(0.22f, 0.20f, 0.24f));
            var btpRT = btnTablePause.GetComponent<RectTransform>();
            btpRT.anchorMin = new Vector2(0.89f, 0.925f); btpRT.anchorMax = new Vector2(0.985f, 0.985f);
            btpRT.offsetMin = Vector2.zero; btpRT.offsetMax = Vector2.zero;

            // Modifiers / Jokers Wooden Board (Bottom Left - Rustic Wood Coaster Board, larger fonts)
            var modBox = CreateStyledBox(gamePanel.transform, "ModifiersBox", Vector2.zero, Vector2.zero,
                Color.white, Color.yellow);
            var mbRT = modBox.GetComponent<RectTransform>();
            mbRT.anchorMin = new Vector2(0.015f, 0.02f); mbRT.anchorMax = new Vector2(0.235f, 0.31f);
            mbRT.offsetMin = Vector2.zero; mbRT.offsetMax = Vector2.zero;
            mbRT.localEulerAngles = new Vector3(0, 0, -1.2f);
            var mbVL = modBox.AddComponent<VerticalLayoutGroup>();
            mbVL.padding = new RectOffset(16, 16, 12, 12);
            mbVL.spacing = 6;
            mbVL.childControlWidth = true; mbVL.childControlHeight = true;
            mbVL.childForceExpandWidth = true; mbVL.childForceExpandHeight = false;

            var modTitle = CreateTMPText(modBox.transform, "ModTitle", "MESA & CURINGAS", 15, TextAlignmentOptions.Left, FontStyles.Bold);
            modTitle.color = new Color(0.95f, 0.88f, 0.72f);
            var modBarNameText = CreateTMPText(modBox.transform, "BarName", "La Esquina de San Telmo", 17, TextAlignmentOptions.Left, FontStyles.Bold);
            modBarNameText.color = new Color(1.00f, 0.82f, 0.28f);

            var statsRow = new GameObject("StatsRow");
            statsRow.transform.SetParent(modBox.transform, false);
            statsRow.AddComponent<RectTransform>();
            var stHL = statsRow.AddComponent<HorizontalLayoutGroup>();
            stHL.spacing = 8; stHL.childAlignment = TextAnchor.MiddleLeft;
            stHL.childControlWidth = true; stHL.childControlHeight = true;
            stHL.childForceExpandWidth = false; stHL.childForceExpandHeight = false;
            statsRow.AddComponent<LayoutElement>().preferredHeight = 28;

            var modCoinsText = CreateTMPText(statsRow.transform, "Coins", "$15", 18, TextAlignmentOptions.Left, FontStyles.Bold);
            modCoinsText.color = new Color(0.45f, 0.98f, 0.48f);
            modCoinsText.gameObject.AddComponent<LayoutElement>().preferredWidth = 65;

            var modLivesIcons = new Image[3];
            for (int l = 0; l < 3; l++)
            {
                var hGo = new GameObject($"Heart_{l}");
                hGo.transform.SetParent(statsRow.transform, false);
                hGo.AddComponent<RectTransform>().sizeDelta = new Vector2(20, 20);
                var hLE = hGo.AddComponent<LayoutElement>(); hLE.preferredWidth = 20; hLE.preferredHeight = 20;
                var hImg = hGo.AddComponent<Image>();
                if (_heartIcon != null) hImg.sprite = _heartIcon;
                hImg.preserveAspect = true;
                hImg.color = Color.white;
                modLivesIcons[l] = hImg;
            }

            var deckCountText = CreateTMPText(statsRow.transform, "DeckCount", "Cards: 40/40", 16, TextAlignmentOptions.Right, FontStyles.Bold);
            deckCountText.color = new Color(0.88f, 0.94f, 1f);
            deckCountText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var activeJokersContainer = new GameObject("ActiveJokersContainer");
            activeJokersContainer.transform.SetParent(modBox.transform, false);
            activeJokersContainer.AddComponent<RectTransform>();
            var ajHL = activeJokersContainer.AddComponent<HorizontalLayoutGroup>();
            ajHL.spacing = 8; ajHL.childAlignment = TextAnchor.MiddleLeft;
            ajHL.childControlWidth = false; ajHL.childControlHeight = false;
            activeJokersContainer.AddComponent<LayoutElement>().flexibleHeight = 1;

            // Opponent area (brought down right to the top edge of the raised table)
            var oppArea = CreatePanel(gamePanel.transform, "OpponentArea", AnchorPreset.TopRight, Vector2.zero);
            var oaRT = oppArea.GetComponent<RectTransform>();
            oaRT.anchorMin = new Vector2(0.35f, 0.675f); oaRT.anchorMax = new Vector2(0.67f, 0.935f);
            oaRT.offsetMin = Vector2.zero; oaRT.offsetMax = Vector2.zero;
            var oaVL = oppArea.AddComponent<VerticalLayoutGroup>();
            oaVL.spacing = 3;
            oaVL.childAlignment = TextAnchor.UpperCenter;
            oaVL.childControlWidth = false; oaVL.childControlHeight = true;
            oaVL.childForceExpandWidth = false; oaVL.childForceExpandHeight = false;

            // 1. Top header bar with Name + Mood Emoji (compact width)
            var oppInfoCard = CreateStyledBox(oppArea.transform, "OppInfoCard", Vector2.zero, new Vector2(280, 36),
                new Color(0.10f, 0.07f, 0.05f, 0.92f), new Color(0.4f, 0.85f, 0.45f, 0.9f));
            AddOutline(oppInfoCard, new Color(0.4f, 0.85f, 0.45f, 0.9f), new Vector2(2, -2));
            var oicLE = oppInfoCard.AddComponent<LayoutElement>();
            oicLE.preferredWidth = 310; oicLE.preferredHeight = 38;
            var oicHL = oppInfoCard.AddComponent<HorizontalLayoutGroup>();
            oicHL.padding = new RectOffset(12, 10, 4, 4);
            oicHL.spacing = 8;
            oicHL.childAlignment = TextAnchor.MiddleCenter;
            oicHL.childControlWidth = true; oicHL.childControlHeight = true;
            oicHL.childForceExpandWidth = false; oicHL.childForceExpandHeight = false;
            var oppFrameImg = oppInfoCard.GetComponent<Image>();

            var oppNameText = CreateTMPText(oppInfoCard.transform, "OppName", "Osvaldo \"El Gaucho\" Fierro", 15, TextAlignmentOptions.Center, FontStyles.Bold);
            oppNameText.color = new Color(0.96f, 0.86f, 0.65f);
            oppNameText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;

            var moodIconGo = new GameObject("MoodEmoji");
            moodIconGo.transform.SetParent(oppInfoCard.transform, false);
            moodIconGo.AddComponent<RectTransform>().sizeDelta = new Vector2(28, 28);
            var miLE = moodIconGo.AddComponent<LayoutElement>();
            miLE.preferredWidth = 28; miLE.preferredHeight = 28;
            var oppMoodIcon = moodIconGo.AddComponent<Image>();
            if (_moodSprites != null && _moodSprites[0] != null) oppMoodIcon.sprite = _moodSprites[0];
            oppMoodIcon.preserveAspect = true;
            oppMoodIcon.raycastTarget = false;

            var oppMoodText = CreateTMPText(oppInfoCard.transform, "OppMood", "", 12, TextAlignmentOptions.Left);
            oppMoodText.gameObject.SetActive(false);

            // 2. Portrait in middle with neon frame
            var portraitFrame = CreateStyledBox(oppArea.transform, "PortraitFrame", Vector2.zero, new Vector2(132, 126),
                Color.white, Color.magenta);
            if (_lousaNeon != null) { var pfImg = portraitFrame.GetComponent<Image>(); pfImg.sprite = _lousaNeon; pfImg.type = Image.Type.Sliced; }
            var pfLE = portraitFrame.AddComponent<LayoutElement>();
            pfLE.preferredWidth = 132; pfLE.preferredHeight = 126;

            var portraitGo = new GameObject("Portrait");
            portraitGo.transform.SetParent(portraitFrame.transform, false);
            var pGoRT = portraitGo.AddComponent<RectTransform>();
            pGoRT.anchorMin = Vector2.zero; pGoRT.anchorMax = Vector2.one;
            pGoRT.offsetMin = new Vector2(6, 6); pGoRT.offsetMax = new Vector2(-6, -6);
            var portraitImg = portraitGo.AddComponent<Image>();
            portraitImg.sprite = opponentInScene != null ? opponentInScene : opponentPortrait;
            portraitImg.preserveAspect = true;
            portraitImg.raycastTarget = false;

            // 3. Opponent hand (3 card backs below portrait)
            var oppHandRow = new GameObject("OppHandRow");
            oppHandRow.transform.SetParent(oppArea.transform, false);
            oppHandRow.AddComponent<RectTransform>().sizeDelta = new Vector2(150, 48);
            var ohrLE = oppHandRow.AddComponent<LayoutElement>();
            ohrLE.preferredWidth = 150; ohrLE.preferredHeight = 48;
            var ohrHL = oppHandRow.AddComponent<HorizontalLayoutGroup>();
            ohrHL.spacing = 6; ohrHL.childAlignment = TextAnchor.MiddleCenter;
            ohrHL.childControlWidth = false; ohrHL.childControlHeight = false;
            ohrHL.childForceExpandWidth = false; ohrHL.childForceExpandHeight = false;
            var oppHandCardBacks = new GameObject[3];
            for (int c = 0; c < 3; c++)
            {
                var cb = new GameObject($"OppCardBack{c}");
                cb.transform.SetParent(oppHandRow.transform, false);
                var cbRT = cb.AddComponent<RectTransform>();
                cbRT.sizeDelta = new Vector2(36, 48);
                cbRT.localEulerAngles = new Vector3(0, 0, -(c - 1) * 8f);
                var cbLE = cb.AddComponent<LayoutElement>();
                cbLE.preferredWidth = 36; cbLE.preferredHeight = 48;
                var cbImg = cb.AddComponent<Image>();
                if (cardBackSprite != null) cbImg.sprite = cardBackSprite;
                if (_holoMat != null) cbImg.material = _holoMat;
                cbImg.preserveAspect = true;
                cbImg.raycastTarget = false;
                oppHandCardBacks[c] = cb;
            }

            // Speech bubble (to the right of OpponentArea)
            var speechPanel = CreateStyledBox(gamePanel.transform, "SpeechBubble", Vector2.zero, Vector2.zero,
                Color.white, new Color(0.25f, 0.16f, 0.08f, 1f));
            if (_panelParchment != null)
            {
                var spImg = speechPanel.GetComponent<Image>();
                spImg.sprite = _panelParchment;
                spImg.type = Image.Type.Sliced;
            }
            var sbRT = speechPanel.GetComponent<RectTransform>();
            sbRT.anchorMin = new Vector2(0.76f, 0.78f); sbRT.anchorMax = new Vector2(0.985f, 0.90f);
            sbRT.offsetMin = Vector2.zero; sbRT.offsetMax = Vector2.zero;
            var speechText = CreateTMPText(speechPanel.transform, "SpeechText", "", 15, TextAlignmentOptions.Center, FontStyles.Bold);
            speechText.color = new Color(0.12f, 0.08f, 0.05f);
            var stTxtRT = speechText.GetComponent<RectTransform>();
            stTxtRT.anchorMin = Vector2.zero; stTxtRT.anchorMax = Vector2.one;
            stTxtRT.offsetMin = new Vector2(8, 4); stTxtRT.offsetMax = new Vector2(-8, -4);
            speechPanel.SetActive(false);

            // 3 Vaza Boxes side by side inside FeltMat (each box has Adversário left + Você right)
            var tricksArea = CreatePanel(feltMat.transform, "TricksArea", AnchorPreset.MiddleCenter, Vector2.zero);
            var taRT = tricksArea.GetComponent<RectTransform>();
            taRT.anchorMin = new Vector2(0.03f, 0.08f); taRT.anchorMax = new Vector2(0.97f, 0.92f);
            taRT.offsetMin = Vector2.zero; taRT.offsetMax = Vector2.zero;

            var tricksLayout = tricksArea.AddComponent<HorizontalLayoutGroup>();
            tricksLayout.spacing = 22;
            tricksLayout.childAlignment = TextAnchor.MiddleCenter;
            tricksLayout.childControlWidth = true; tricksLayout.childControlHeight = true;
            tricksLayout.childForceExpandWidth = true;
            tricksLayout.childForceExpandHeight = true;

            Image[] trickPlayerSlots = new Image[3];
            Image[] trickOppSlots = new Image[3];
            Image[] vazaBoxes = new Image[3];
            GameObject[] vazaActiveLabels = new GameObject[3];
            TMP_Text[] vazaResultTexts = new TMP_Text[3];

            for (int i = 0; i < 3; i++)
            {
                var vazaBox = new GameObject($"VazaBox{i}");
                vazaBox.transform.SetParent(tricksArea.transform, false);
                vazaBox.AddComponent<RectTransform>();
                var vbImg = vazaBox.AddComponent<Image>();
                if (_vazaInactive != null) { vbImg.sprite = _vazaInactive; vbImg.type = Image.Type.Sliced; }
                else vbImg.color = new Color(0.05f, 0.04f, 0.08f, 0.7f);
                vazaBoxes[i] = vbImg;

                var vbVL = vazaBox.AddComponent<VerticalLayoutGroup>();
                vbVL.padding = new RectOffset(10, 10, 8, 8);
                vbVL.spacing = 4;
                vbVL.childAlignment = TextAnchor.MiddleCenter;
                vbVL.childControlWidth = true; vbVL.childControlHeight = true;
                vbVL.childForceExpandWidth = true; vbVL.childForceExpandHeight = false;

                // Top active label ("ADVERSÁRIO" in red)
                var activeLabelsGo = new GameObject($"ActiveLabels{i}");
                activeLabelsGo.transform.SetParent(vazaBox.transform, false);
                activeLabelsGo.AddComponent<RectTransform>();
                var advTop = CreateTMPText(activeLabelsGo.transform, "AdvTop", "ADVERSÁRIO", 19, TextAlignmentOptions.Center, FontStyles.Bold);
                advTop.color = new Color(1f, 0.35f, 0.35f);
                AddOutline(advTop.gameObject, Color.black, new Vector2(1.5f, -1.5f));
                AddShadow(advTop.gameObject, Color.black, new Vector2(2, -2));
                activeLabelsGo.AddComponent<LayoutElement>().preferredHeight = 24;
                vazaActiveLabels[i] = activeLabelsGo;
                activeLabelsGo.SetActive(i == 0);

                var lbl = CreateTMPText(vazaBox.transform, $"TrickLabel{i}", $"Vaza {i + 1}", 22, TextAlignmentOptions.Center, FontStyles.Bold);
                lbl.color = new Color(0.98f, 0.92f, 0.70f);
                AddOutline(lbl.gameObject, Color.black, new Vector2(1.5f, -1.5f));
                AddShadow(lbl.gameObject, Color.black, new Vector2(2, -2));

                // Side-by-side cards inside Vaza box (Adversário left, Você right)
                var slotsRow = new GameObject($"SlotsRow{i}");
                slotsRow.transform.SetParent(vazaBox.transform, false);
                slotsRow.AddComponent<RectTransform>();
                var srHL2 = slotsRow.AddComponent<HorizontalLayoutGroup>();
                srHL2.spacing = 10; srHL2.childAlignment = TextAnchor.MiddleCenter;
                srHL2.childControlWidth = false; srHL2.childControlHeight = false;
                slotsRow.AddComponent<LayoutElement>().flexibleHeight = 1;

                var oppSlot = new GameObject($"OppSlot{i}");
                oppSlot.transform.SetParent(slotsRow.transform, false);
                oppSlot.AddComponent<RectTransform>().sizeDelta = new Vector2(78, 108);
                var oLE = oppSlot.AddComponent<LayoutElement>();
                oLE.preferredWidth = 78; oLE.preferredHeight = 108;
                var oSlotImg = oppSlot.AddComponent<Image>();
                if (_slotCard != null) { oSlotImg.sprite = _slotCard; oSlotImg.type = Image.Type.Sliced; oSlotImg.color = new Color(1, 1, 1, 0.85f); }
                else { oSlotImg.color = new Color(0f, 0f, 0f, 0.25f); }

                var oFace = new GameObject("CardFace");
                oFace.transform.SetParent(oppSlot.transform, false);
                var oFaceRT = oFace.AddComponent<RectTransform>();
                oFaceRT.anchorMin = Vector2.zero; oFaceRT.anchorMax = Vector2.one;
                oFaceRT.offsetMin = Vector2.zero; oFaceRT.offsetMax = Vector2.zero;
                var oFaceBg = oFace.AddComponent<Image>();
                if (_cardFaceBg != null) { oFaceBg.sprite = _cardFaceBg; oFaceBg.type = Image.Type.Sliced; }
                var oArt = new GameObject("CardArt");
                oArt.transform.SetParent(oFace.transform, false);
                var oArtRT = oArt.AddComponent<RectTransform>();
                oArtRT.anchorMin = Vector2.zero; oArtRT.anchorMax = Vector2.one;
                oArtRT.offsetMin = new Vector2(2, 2); oArtRT.offsetMax = new Vector2(-2, -2);
                trickOppSlots[i] = oArt.AddComponent<Image>();
                trickOppSlots[i].preserveAspect = true;
                oFace.SetActive(false);

                var pSlot = new GameObject($"PlayerSlot{i}");
                pSlot.transform.SetParent(slotsRow.transform, false);
                pSlot.AddComponent<RectTransform>().sizeDelta = new Vector2(78, 108);
                var pLE = pSlot.AddComponent<LayoutElement>();
                pLE.preferredWidth = 78; pLE.preferredHeight = 108;
                var pSlotImg = pSlot.AddComponent<Image>();
                if (_slotCard != null) { pSlotImg.sprite = _slotCard; pSlotImg.type = Image.Type.Sliced; pSlotImg.color = new Color(1, 1, 1, 0.85f); }
                else { pSlotImg.color = new Color(0f, 0f, 0f, 0.25f); }

                var pFace = new GameObject("CardFace");
                pFace.transform.SetParent(pSlot.transform, false);
                var pFaceRT = pFace.AddComponent<RectTransform>();
                pFaceRT.anchorMin = Vector2.zero; pFaceRT.anchorMax = Vector2.one;
                pFaceRT.offsetMin = Vector2.zero; pFaceRT.offsetMax = Vector2.zero;
                var pFaceBg = pFace.AddComponent<Image>();
                if (_cardFaceBg != null) { pFaceBg.sprite = _cardFaceBg; pFaceBg.type = Image.Type.Sliced; }
                var pArt = new GameObject("CardArt");
                pArt.transform.SetParent(pFace.transform, false);
                var pArtRT = pArt.AddComponent<RectTransform>();
                pArtRT.anchorMin = Vector2.zero; pArtRT.anchorMax = Vector2.one;
                pArtRT.offsetMin = new Vector2(2, 2); pArtRT.offsetMax = new Vector2(-2, -2);
                trickPlayerSlots[i] = pArt.AddComponent<Image>();
                trickPlayerSlots[i].preserveAspect = true;
                pFace.SetActive(false);

                // Bottom winner tag inside VazaBox (VOCÊ / OSVALDO / PARDA)
                var vazaRes = CreateTMPText(vazaBox.transform, $"VazaResult{i}", "", 13, TextAlignmentOptions.Center, FontStyles.Bold);
                AddShadow(vazaRes.gameObject, Color.black, new Vector2(1.5f, -1.5f));
                vazaRes.gameObject.AddComponent<LayoutElement>().preferredHeight = 18;
                vazaRes.gameObject.SetActive(false);
                vazaResultTexts[i] = vazaRes;
            }

            // Compact Turn Tag right above player hand (subtle, doesn't compete with cards)
            var turnBanner = new GameObject("TurnBanner");
            turnBanner.transform.SetParent(gamePanel.transform, false);
            var tbRT = turnBanner.AddComponent<RectTransform>();
            tbRT.anchorMin = new Vector2(0.42f, 0.315f); tbRT.anchorMax = new Vector2(0.58f, 0.348f);
            tbRT.offsetMin = Vector2.zero; tbRT.offsetMax = Vector2.zero;
            var tbImg = turnBanner.AddComponent<Image>();
            if (_bannerTurnGreen != null) { tbImg.sprite = _bannerTurnGreen; tbImg.type = Image.Type.Sliced; }
            else tbImg.color = new Color(0.12f, 0.72f, 0.28f);

            var turnInd = CreateTMPText(turnBanner.transform, "TurnIndicator", "SUA VEZ", 15, TextAlignmentOptions.Center, FontStyles.Bold);
            turnInd.color = Color.white;
            AddShadow(turnInd.gameObject, Color.black, new Vector2(1.5f, -1.5f));
            var tiRT = turnInd.GetComponent<RectTransform>();
            tiRT.anchorMin = Vector2.zero; tiRT.anchorMax = Vector2.one;
            tiRT.offsetMin = Vector2.zero; tiRT.offsetMax = Vector2.zero;

            // Player hand (bottom center, -6deg tilt)
            var playerHandGo = CreatePanel(gamePanel.transform, "PlayerHand", AnchorPreset.BottomStretch, Vector2.zero);
            var phRT = playerHandGo.GetComponent<RectTransform>();
            phRT.anchorMin = new Vector2(0.24f, 0.02f); phRT.anchorMax = new Vector2(0.75f, 0.30f);
            phRT.offsetMin = Vector2.zero; phRT.offsetMax = Vector2.zero;
            phRT.localEulerAngles = new Vector3(-6f, 0f, 0f);
            var phLayout = playerHandGo.AddComponent<HorizontalLayoutGroup>();
            phLayout.spacing = 24;
            phLayout.childAlignment = TextAnchor.MiddleCenter;
            phLayout.childControlWidth = false;
            phLayout.childControlHeight = false;
            phLayout.childForceExpandWidth = false;
            phLayout.childForceExpandHeight = false;

            // Action buttons (Loose directly on wooden table surface, no grey box!)
            var actionPanel = CreatePanel(gamePanel.transform, "ActionButtons", AnchorPreset.BottomLeft, Vector2.zero);
            var apRT = actionPanel.GetComponent<RectTransform>();
            apRT.anchorMin = new Vector2(0.765f, 0.02f); apRT.anchorMax = new Vector2(0.985f, 0.355f);
            apRT.offsetMin = Vector2.zero; apRT.offsetMax = Vector2.zero;
            var apVL = actionPanel.AddComponent<VerticalLayoutGroup>();
            apVL.spacing = 9;
            apVL.childAlignment = TextAnchor.LowerCenter;
            apVL.childControlWidth = true;
            apVL.childControlHeight = true;
            apVL.childForceExpandWidth = true;
            apVL.childForceExpandHeight = false;
            apVL.padding = new RectOffset(6, 6, 6, 6);

            var envidoPreviewText = CreateTMPText(actionPanel.transform, "EnvidoPreview", "Envido: 0 pts", 16, TextAlignmentOptions.Center, FontStyles.Bold);
            envidoPreviewText.color = new Color(0.45f, 0.90f, 1.0f);
            AddShadow(envidoPreviewText.gameObject, Color.black, new Vector2(2, -2));
            envidoPreviewText.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

            var btnEnvido = CreateButtonInLayout(actionPanel.transform, "BtnEnvido", "¡ENVIDO!", new Color(0.14f, 0.48f, 0.92f), 44);
            var beTxt = btnEnvido.GetComponentInChildren<TMP_Text>();
            if (_titleFont != null) beTxt.font = _titleFont; beTxt.fontSize = 20;
            var btnFlor = CreateButtonInLayout(actionPanel.transform, "BtnFlor", "¡FLOR!", new Color(0.58f, 0.22f, 0.82f), 40);

            // Truco button row with lateral MULT badge
            var trucoRow = new GameObject("TrucoRow");
            trucoRow.transform.SetParent(actionPanel.transform, false);
            trucoRow.AddComponent<RectTransform>();
            var trHL = trucoRow.AddComponent<HorizontalLayoutGroup>();
            trHL.spacing = 8; trHL.childControlWidth = true; trHL.childControlHeight = true;
            trHL.childForceExpandWidth = false; trHL.childForceExpandHeight = true;
            var trLE = trucoRow.AddComponent<LayoutElement>();
            trLE.preferredHeight = 50; trLE.minHeight = 50; trLE.flexibleHeight = 0;

            var btnTruco = CreateButtonInLayout(trucoRow.transform, "BtnTruco", "¡TRUCO!", new Color(0.90f, 0.24f, 0.14f), 50);
            var btTxt = btnTruco.GetComponentInChildren<TMP_Text>();
            if (_titleFont != null) btTxt.font = _titleFont; btTxt.fontSize = 22;
            var btLE = btnTruco.GetComponent<LayoutElement>();
            btLE.flexibleWidth = 1; btLE.minWidth = 120;

            var multBadge = CreateButtonInLayout(trucoRow.transform, "MultBadge", "1x\nMULT", new Color(0.76f, 0.44f, 0.08f), 50);
            var mbLE = multBadge.GetComponent<LayoutElement>();
            mbLE.preferredWidth = 68; mbLE.minWidth = 68; mbLE.flexibleWidth = 0;
            Object.DestroyImmediate(multBadge.GetComponent<Button>());
            AddOutline(multBadge, new Color(1f, 0.85f, 0.30f, 0.9f), new Vector2(1.5f, -1.5f));
            var trucoMultBadgeText = multBadge.GetComponentInChildren<TMP_Text>();
            trucoMultBadgeText.fontSize = 13;
            trucoMultBadgeText.color = Color.white;

            var btnFold = CreateButtonInLayout(actionPanel.transform, "BtnFold", "IR SE AL MAZO", new Color(0.24f, 0.25f, 0.30f), 40);
            var bfTxt = btnFold.GetComponentInChildren<TMP_Text>();
            if (_titleFont != null) bfTxt.font = _titleFont; bfTxt.fontSize = 18;

            // Big Callout Banner (center of screen for ¡TRUCO! / ¡ENVIDO! shouts)
            var bigCalloutPanel = new GameObject("BigCalloutBanner");
            bigCalloutPanel.transform.SetParent(gamePanel.transform, false);
            var bcpRT = bigCalloutPanel.AddComponent<RectTransform>();
            bcpRT.anchorMin = new Vector2(0.15f, 0.42f); bcpRT.anchorMax = new Vector2(0.85f, 0.62f);
            bcpRT.offsetMin = Vector2.zero; bcpRT.offsetMax = Vector2.zero;
            var bigCalloutText = CreateTMPText(bigCalloutPanel.transform, "BigCalloutText", "¡TRUCO!", 82, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) bigCalloutText.font = _titleFont;
            AddOutline(bigCalloutText.gameObject, new Color(0.05f, 0.02f, 0.01f, 1f), new Vector2(3, -3));
            AddShadow(bigCalloutText.gameObject, Color.black, new Vector2(5, -6));
            var bctRT = bigCalloutText.GetComponent<RectTransform>();
            bctRT.anchorMin = Vector2.zero; bctRT.anchorMax = Vector2.one;
            bctRT.offsetMin = Vector2.zero; bctRT.offsetMax = Vector2.zero;
            bigCalloutPanel.SetActive(false);
            var handStakeText = CreateTMPText(actionPanel.transform, "HandStakeText", "", 11, TextAlignmentOptions.Center);
            handStakeText.gameObject.SetActive(false);

            // ========= BET RESPONSE MODAL (Symmetric Arcade Layout) =========
            var betModal = CreateModal(canvasGo.transform, "BetResponseModal", out var betContent);
            betContent.GetComponent<RectTransform>().sizeDelta = new Vector2(720, 290);
            if (_lousaNeon != null) { var bci = betContent.GetComponent<Image>(); bci.sprite = _lousaNeon; bci.type = Image.Type.Sliced; }

            var betTitle = CreateTMPText(betContent.transform, "BetTitle", "OSVALDO GRITOU ¡TRUCO!", 32, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) betTitle.font = _titleFont;
            betTitle.color = new Color(1.00f, 0.84f, 0.28f);
            AddShadow(betTitle.gameObject, Color.black, new Vector2(2, -3));
            betTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(660, 50);
            betTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 75);

            var betSub = CreateTMPText(betContent.transform, "BetSub", "Aceita o desafio, corre ou aumenta a aposta?", 16, TextAlignmentOptions.Center);
            betSub.color = new Color(0.88f, 0.86f, 0.78f);
            betSub.GetComponent<RectTransform>().sizeDelta = new Vector2(640, 28);
            betSub.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 28);

            var betBtnRow = new GameObject("BetBtnRow");
            betBtnRow.transform.SetParent(betContent.transform, false);
            var bbrRT = betBtnRow.AddComponent<RectTransform>();
            bbrRT.anchoredPosition = new Vector2(0, -52);
            bbrRT.sizeDelta = new Vector2(660, 62);
            var bbrHL = betBtnRow.AddComponent<HorizontalLayoutGroup>();
            bbrHL.spacing = 14;
            bbrHL.childAlignment = TextAnchor.MiddleCenter;
            bbrHL.childControlWidth = true; bbrHL.childControlHeight = true;
            bbrHL.childForceExpandWidth = true; bbrHL.childForceExpandHeight = true;

            var btnQuiero = CreateButtonInLayout(betBtnRow.transform, "BtnQuiero", "¡QUIERO!", new Color(0.14f, 0.62f, 0.26f), 56);
            var btnNoQuiero = CreateButtonInLayout(betBtnRow.transform, "BtnNoQuiero", "¡NO QUIERO!", new Color(0.72f, 0.18f, 0.18f), 56);
            var btnRetruco = CreateButtonInLayout(betBtnRow.transform, "BtnRetruco", "¡RETRUCO!", new Color(0.90f, 0.45f, 0.10f), 56);
            var btnValeCuatro = CreateButtonInLayout(betBtnRow.transform, "BtnValeCuatro", "¡VALE CUATRO!", new Color(0.78f, 0.22f, 0.12f), 56);
            betModal.SetActive(false);

            // ========= ENVIDO RESPONSE MODAL (Symmetric Arcade Layout) =========
            var envidoModal = CreateModal(canvasGo.transform, "EnvidoResponseModal", out var envidoContent);
            envidoContent.GetComponent<RectTransform>().sizeDelta = new Vector2(760, 290);
            if (_lousaNeon != null) { var eci = envidoContent.GetComponent<Image>(); eci.sprite = _lousaNeon; eci.type = Image.Type.Sliced; }

            var envidoTitle = CreateTMPText(envidoContent.transform, "EnvidoTitle", "OSVALDO CANTOU ¡ENVIDO!", 32, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) envidoTitle.font = _titleFont;
            envidoTitle.color = new Color(0.45f, 0.88f, 1.00f);
            AddShadow(envidoTitle.gameObject, Color.black, new Vector2(2, -3));
            envidoTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(700, 50);
            envidoTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 75);

            var envidoSub = CreateTMPText(envidoContent.transform, "EnvidoSub", "Quem tiver mais pontos do mesmo naipe (+20) vence!", 16, TextAlignmentOptions.Center);
            envidoSub.color = new Color(0.88f, 0.86f, 0.78f);
            envidoSub.GetComponent<RectTransform>().sizeDelta = new Vector2(680, 28);
            envidoSub.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 28);

            var envBtnRow = new GameObject("EnvidoBtnRow");
            envBtnRow.transform.SetParent(envidoContent.transform, false);
            var ebrRT = envBtnRow.AddComponent<RectTransform>();
            ebrRT.anchoredPosition = new Vector2(0, -52);
            ebrRT.sizeDelta = new Vector2(700, 62);
            var ebrHL = envBtnRow.AddComponent<HorizontalLayoutGroup>();
            ebrHL.spacing = 12;
            ebrHL.childAlignment = TextAnchor.MiddleCenter;
            ebrHL.childControlWidth = true; ebrHL.childControlHeight = true;
            ebrHL.childForceExpandWidth = true; ebrHL.childForceExpandHeight = true;

            var btnEQ = CreateButtonInLayout(envBtnRow.transform, "BtnEnvidoQuiero", "¡QUIERO!", new Color(0.14f, 0.62f, 0.26f), 56);
            var btnENQ = CreateButtonInLayout(envBtnRow.transform, "BtnEnvidoNoQuiero", "¡NO QUIERO!", new Color(0.72f, 0.18f, 0.18f), 56);
            var btnRE = CreateButtonInLayout(envBtnRow.transform, "BtnRespondRealEnvido", "¡REAL ENVIDO!", new Color(0.16f, 0.46f, 0.88f), 56);
            var btnRF = CreateButtonInLayout(envBtnRow.transform, "BtnRespondFlor", "¡FLOR!", new Color(0.58f, 0.22f, 0.82f), 56);
            envidoModal.SetActive(false);

            // ========= MATCH END PANEL =========
            var matchEndPanel = CreateModal(canvasGo.transform, "MatchEndPanel", out var matchEndContent);
            var meTitle = CreateTMPText(matchEndContent.transform, "MatchEndTitle", "RESULTADO", 32, TextAlignmentOptions.Center, FontStyles.Bold);
            meTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 60);
            var meDetails = CreateTMPText(matchEndContent.transform, "MatchEndDetails", "", 18, TextAlignmentOptions.Center);
            meDetails.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -10);
            var btnMEContinue = CreateButton(matchEndContent.transform, "BtnMatchEndContinue", "CONTINUAR", new Vector2(0, -80), new Vector2(250, 50), new Color(0.2f, 0.5f, 0.2f));
            matchEndPanel.SetActive(false);

            // ========= SHOP PANEL (Balatro + Boteco Hybrid) =========
            var shopPanel = CreateFullPanel(canvasGo.transform, "ShopPanel", new Color(0.08f, 0.06f, 0.04f));
            AddSwirlBackground(shopPanel.transform, botecoBg, new Color(0.85f, 0.85f, 0.85f, 1f));
            shopPanel.SetActive(false);

            var shopTopBar = CreateStyledBox(shopPanel.transform, "ShopTopBar", Vector2.zero, Vector2.zero,
                Color.white, Color.cyan);
            if (_lousaNeon != null) { var stbImg = shopTopBar.GetComponent<Image>(); stbImg.sprite = _lousaNeon; stbImg.type = Image.Type.Sliced; }
            var stbRT = shopTopBar.GetComponent<RectTransform>();
            stbRT.anchorMin = new Vector2(0.025f, 0.905f); stbRT.anchorMax = new Vector2(0.975f, 0.982f);
            stbRT.offsetMin = Vector2.zero; stbRT.offsetMax = Vector2.zero;

            var shopTitle = CreateTMPText(shopTopBar.transform, "ShopTitle", "LOJA DO BOTECO", 34, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) shopTitle.font = _titleFont;
            shopTitle.characterSpacing = 2.5f;
            shopTitle.enableVertexGradient = true;
            shopTitle.colorGradient = new VertexGradient(
                new Color(1.00f, 0.90f, 0.38f),
                new Color(1.00f, 0.90f, 0.38f),
                new Color(1.00f, 0.45f, 0.14f),
                new Color(1.00f, 0.45f, 0.14f));
            AddShadow(shopTitle.gameObject, Color.black, new Vector2(2, -3));
            var stRT = shopTitle.GetComponent<RectTransform>();
            stRT.anchorMin = new Vector2(0.25f, 0); stRT.anchorMax = new Vector2(0.75f, 1);
            stRT.offsetMin = Vector2.zero; stRT.offsetMax = Vector2.zero;

            var coinsText = CreateTMPText(shopTopBar.transform, "CoinsText", "Moedas: $15", 22, TextAlignmentOptions.Left, FontStyles.Bold);
            var ctRT = coinsText.GetComponent<RectTransform>();
            ctRT.anchorMin = new Vector2(0.025f, 0); ctRT.anchorMax = new Vector2(0.25f, 1);
            ctRT.offsetMin = Vector2.zero; ctRT.offsetMax = Vector2.zero;
            coinsText.color = new Color(0.42f, 0.98f, 0.48f);

            var livesText = CreateTMPText(shopTopBar.transform, "LivesText", "Vidas: 3", 22, TextAlignmentOptions.Right, FontStyles.Bold);
            var ltRT = livesText.GetComponent<RectTransform>();
            ltRT.anchorMin = new Vector2(0.75f, 0); ltRT.anchorMax = new Vector2(0.975f, 1);
            ltRT.offsetMin = Vector2.zero; ltRT.offsetMax = Vector2.zero;
            livesText.color = new Color(1f, 0.35f, 0.55f);

            // Left Column: Jokers & Cards for Sale (Rustic Wood)
            var leftCol = CreateStyledBox(shopPanel.transform, "LeftColumn", Vector2.zero, Vector2.zero,
                Color.white, Color.yellow);
            var lcRT = leftCol.GetComponent<RectTransform>();
            lcRT.anchorMin = new Vector2(0.025f, 0.115f); lcRT.anchorMax = new Vector2(0.515f, 0.89f);
            lcRT.offsetMin = Vector2.zero; lcRT.offsetMax = Vector2.zero;
            var lcVL = leftCol.AddComponent<VerticalLayoutGroup>();
            lcVL.spacing = 10;
            lcVL.childControlWidth = true; lcVL.childControlHeight = true;
            lcVL.childForceExpandWidth = true; lcVL.childForceExpandHeight = false;
            lcVL.padding = new RectOffset(18, 18, 16, 16);

            var jLabel = CreateTMPText(leftCol.transform, "JokersLabel", "CURINGAS À VENDA", 19, TextAlignmentOptions.Left, FontStyles.Bold);
            jLabel.color = new Color(1.00f, 0.84f, 0.32f);
            var jokerSaleContainer = CreateContainer(leftCol.transform, "JokerSaleContainer");

            var cLabel = CreateTMPText(leftCol.transform, "CardsLabel", "CARTAS À VENDA", 19, TextAlignmentOptions.Left, FontStyles.Bold);
            cLabel.color = new Color(0.45f, 0.88f, 1.00f);
            var cardSaleContainer = CreateContainer(leftCol.transform, "CardSaleContainer");

            // Right Column: Metal Neon Box with Scrollable Content
            var rightCol = CreateStyledBox(shopPanel.transform, "RightColumn", Vector2.zero, Vector2.zero,
                Color.white, Color.cyan);
            if (_metalBox != null) { var rcImg = rightCol.GetComponent<Image>(); rcImg.sprite = _metalBox; rcImg.type = Image.Type.Sliced; }
            var rcRT = rightCol.GetComponent<RectTransform>();
            rcRT.anchorMin = new Vector2(0.53f, 0.115f); rcRT.anchorMax = new Vector2(0.975f, 0.89f);
            rcRT.offsetMin = Vector2.zero; rcRT.offsetMax = Vector2.zero;

            var rightScrollGo = new GameObject("RightScroll");
            rightScrollGo.transform.SetParent(rightCol.transform, false);
            var rscRT = rightScrollGo.AddComponent<RectTransform>();
            rscRT.anchorMin = Vector2.zero; rscRT.anchorMax = Vector2.one;
            rscRT.offsetMin = new Vector2(12, 12); rscRT.offsetMax = new Vector2(-12, -12);
            rightScrollGo.AddComponent<Image>().color = new Color(0, 0, 0, 0.01f);
            rightScrollGo.AddComponent<Mask>().showMaskGraphic = false;
            var rightScroll = rightScrollGo.AddComponent<ScrollRect>();
            rightScroll.horizontal = false;
            rightScroll.scrollSensitivity = 25f;

            var rightContent = new GameObject("RightContent");
            rightContent.transform.SetParent(rightScrollGo.transform, false);
            var rcntRT = rightContent.AddComponent<RectTransform>();
            rcntRT.anchorMin = new Vector2(0, 1); rcntRT.anchorMax = new Vector2(1, 1);
            rcntRT.pivot = new Vector2(0.5f, 1);
            rcntRT.offsetMin = Vector2.zero; rcntRT.offsetMax = Vector2.zero;
            var rcVL = rightContent.AddComponent<VerticalLayoutGroup>();
            rcVL.spacing = 10;
            rcVL.childControlWidth = true; rcVL.childControlHeight = true;
            rcVL.childForceExpandWidth = true; rcVL.childForceExpandHeight = false;
            rcVL.padding = new RectOffset(6, 6, 4, 8);
            var rcCSF = rightContent.AddComponent<ContentSizeFitter>();
            rcCSF.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            rightScroll.content = rcntRT;

            var eqLabel = CreateTMPText(rightContent.transform, "EquippedLabel", "CURINGAS EQUIPADOS", 18, TextAlignmentOptions.Left, FontStyles.Bold);
            eqLabel.color = new Color(0.45f, 0.96f, 0.55f);
            var equippedContainer = CreateContainer(rightContent.transform, "EquippedJokersContainer");

            var dLabel = CreateTMPText(rightContent.transform, "DrinksLabel", "BEBIDAS DO BALCÃO", 18, TextAlignmentOptions.Left, FontStyles.Bold);
            dLabel.color = new Color(1.00f, 0.84f, 0.32f);
            var drinkContainer = CreateContainer(rightContent.transform, "DrinkContainer");

            // Deck & Purge card
            var deckBox = CreateStyledBox(rightContent.transform, "DeckBox", Vector2.zero, new Vector2(400, 120), Color.white, Color.gray);
            var dbVL = deckBox.AddComponent<VerticalLayoutGroup>();
            dbVL.padding = new RectOffset(14, 14, 10, 10); dbVL.spacing = 6;
            dbVL.childControlWidth = true; dbVL.childControlHeight = true;
            dbVL.childForceExpandWidth = true; dbVL.childForceExpandHeight = false;

            var deckStatsText = CreateTMPText(deckBox.transform, "DeckStats", "Baralho: 40 cartas", 15, TextAlignmentOptions.Left);
            deckStatsText.color = new Color(0.90f, 0.86f, 0.78f);
            var purgeCostText = CreateTMPText(deckBox.transform, "PurgeCost", "Remover carta: $8", 15, TextAlignmentOptions.Left, FontStyles.Bold);
            purgeCostText.color = new Color(1f, 0.52f, 0.45f);
            var btnPurge = CreateButtonInLayout(deckBox.transform, "BtnPurge", "REMOVER CARTA DO BARALHO", new Color(0.68f, 0.18f, 0.18f), 42);

            // Next Round Preview Card with Rival Portrait
            var previewBox = CreateStyledBox(rightContent.transform, "RivalPreviewBox", Vector2.zero, new Vector2(400, 84), Color.white, Color.magenta);
            if (_lousaNeon != null) { var pbImg = previewBox.GetComponent<Image>(); pbImg.sprite = _lousaNeon; pbImg.type = Image.Type.Sliced; }
            var pbHL = previewBox.AddComponent<HorizontalLayoutGroup>();
            pbHL.padding = new RectOffset(12, 12, 8, 8); pbHL.spacing = 12;
            pbHL.childAlignment = TextAnchor.MiddleLeft;
            pbHL.childControlWidth = true; pbHL.childControlHeight = true;
            pbHL.childForceExpandWidth = false; pbHL.childForceExpandHeight = false;
            previewBox.AddComponent<LayoutElement>().preferredHeight = 84;

            var revPortrait = new GameObject("RivalThumb");
            revPortrait.transform.SetParent(previewBox.transform, false);
            revPortrait.AddComponent<RectTransform>();
            var rpLE = revPortrait.AddComponent<LayoutElement>(); rpLE.preferredWidth = 60; rpLE.preferredHeight = 64;
            var rpImg = revPortrait.AddComponent<Image>();
            rpImg.sprite = opponentInScene != null ? opponentInScene : opponentPortrait;
            rpImg.preserveAspect = true;

            var revTextCol = new GameObject("RivalTextCol");
            revTextCol.transform.SetParent(previewBox.transform, false);
            revTextCol.AddComponent<RectTransform>();
            var rtcVL = revTextCol.AddComponent<VerticalLayoutGroup>();
            rtcVL.spacing = 4; rtcVL.childControlWidth = true; rtcVL.childControlHeight = true;
            rtcVL.childForceExpandWidth = true; rtcVL.childForceExpandHeight = false;
            revTextCol.AddComponent<LayoutElement>().flexibleWidth = 1;

            var nextRoundText = CreateTMPText(revTextCol.transform, "NextRound", "Próxima: ...", 16, TextAlignmentOptions.Left, FontStyles.Bold);
            nextRoundText.color = new Color(1.00f, 0.84f, 0.32f);
            var oppPreview = CreateTMPText(revTextCol.transform, "OppPreview", "Osvaldo", 14, TextAlignmentOptions.Left);
            oppPreview.color = new Color(0.88f, 0.92f, 0.95f);

            var btnContinue = CreateButton(shopPanel.transform, "BtnContinue", "ENTRAR NO BOTECO ->", new Vector2(0, 20), new Vector2(380, 58), new Color(0.14f, 0.62f, 0.24f));
            var bcTmp = btnContinue.GetComponentInChildren<TMP_Text>();
            if (_titleFont != null) bcTmp.font = _titleFont;
            bcTmp.fontSize = 24;
            var bcRT = btnContinue.GetComponent<RectTransform>();
            bcRT.anchorMin = new Vector2(0.5f, 0); bcRT.anchorMax = new Vector2(0.5f, 0);
            bcRT.pivot = new Vector2(0.5f, 0);

            // Purge modal with ScrollRect
            var purgeModal = CreateModal(canvasGo.transform, "PurgeModal", out var purgeContent);
            purgeContent.GetComponent<RectTransform>().sizeDelta = new Vector2(640, 480);
            CreateTMPText(purgeContent.transform, "PurgeTitle", "Selecione carta para remover", 20, TextAlignmentOptions.Center, FontStyles.Bold)
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 200);

            var purgeScrollGo = new GameObject("PurgeScroll");
            purgeScrollGo.transform.SetParent(purgeContent.transform, false);
            var psRT = purgeScrollGo.AddComponent<RectTransform>();
            psRT.anchoredPosition = new Vector2(0, 0);
            psRT.sizeDelta = new Vector2(580, 320);
            purgeScrollGo.AddComponent<Image>().color = new Color(0.05f, 0.04f, 0.03f, 0.8f);
            purgeScrollGo.AddComponent<Mask>().showMaskGraphic = true;
            var scrollRect = purgeScrollGo.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;

            var purgeCardList = CreateContainer(purgeScrollGo.transform, "PurgeCardList");
            var pclRT = purgeCardList.GetComponent<RectTransform>();
            pclRT.anchorMin = new Vector2(0, 1); pclRT.anchorMax = new Vector2(1, 1);
            pclRT.pivot = new Vector2(0.5f, 1);
            pclRT.offsetMin = Vector2.zero; pclRT.offsetMax = Vector2.zero;
            var csf = purgeCardList.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = pclRT;

            var btnCancelPurge = CreateButton(purgeContent.transform, "BtnCancelPurge", "CANCELAR", new Vector2(0, -195), new Vector2(200, 42), new Color(0.5f, 0.2f, 0.2f));
            purgeModal.SetActive(false);

            // ========= GAME OVER PANEL =========
            var gameOverPanel = CreateFullPanel(canvasGo.transform, "GameOverPanel", new Color(0.12f, 0.04f, 0.04f));
            AddFullBackground(gameOverPanel.transform, botecoBg, new Color(0.25f, 0.12f, 0.12f, 1f));
            gameOverPanel.SetActive(false);
            var goCard = CreateStyledBox(gameOverPanel.transform, "GOCard", Vector2.zero, new Vector2(520, 420),
                new Color(0.10f, 0.05f, 0.05f, 0.92f), new Color(0.85f, 0.25f, 0.25f, 0.9f));
            var goTitle = CreateTMPText(goCard.transform, "GOTitle", "FIM DE JOGO", 38, TextAlignmentOptions.Center, FontStyles.Bold);
            goTitle.color = new Color(0.95f, 0.35f, 0.35f);
            goTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 140);
            var goStats = CreateTMPText(goCard.transform, "GOStats", "", 18, TextAlignmentOptions.Center);
            goStats.GetComponent<RectTransform>().sizeDelta = new Vector2(460, 160);
            goStats.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 10);
            var btnGORestart = CreateButton(goCard.transform, "BtnGORestart", "TENTAR NOVAMENTE", new Vector2(0, -135), new Vector2(320, 52), new Color(0.18f, 0.48f, 0.22f));

            // ========= RUN WON PANEL =========
            var runWonPanel = CreateFullPanel(canvasGo.transform, "RunWonPanel", new Color(0.05f, 0.1f, 0.05f));
            AddFullBackground(runWonPanel.transform, botecoBg, new Color(0.25f, 0.32f, 0.22f, 1f));
            runWonPanel.SetActive(false);
            var rwCard = CreateStyledBox(runWonPanel.transform, "RWCard", Vector2.zero, new Vector2(540, 420),
                new Color(0.08f, 0.10f, 0.06f, 0.92f), new Color(0.95f, 0.80f, 0.25f, 0.95f));
            var rwTitle = CreateTMPText(rwCard.transform, "RWTitle", "¡CAMPEÓN DEL BOTECO!", 34, TextAlignmentOptions.Center, FontStyles.Bold);
            rwTitle.color = new Color(0.96f, 0.82f, 0.28f);
            rwTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 50);
            rwTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 140);
            var rwStats = CreateTMPText(rwCard.transform, "RWStats", "", 18, TextAlignmentOptions.Center);
            rwStats.GetComponent<RectTransform>().sizeDelta = new Vector2(480, 160);
            rwStats.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 10);
            var btnRWRestart = CreateButton(rwCard.transform, "BtnRWRestart", "JOGAR NOVAMENTE", new Vector2(0, -135), new Vector2(320, 52), new Color(0.18f, 0.48f, 0.22f));

            // ========= TUTORIAL MODAL (Rich Visual Guide) =========
            var tutorialModal = CreateModal(canvasGo.transform, "TutorialModal", out var tutContent);
            tutContent.GetComponent<RectTransform>().sizeDelta = new Vector2(920, 600);

            var tutHeader = CreateTMPText(tutContent.transform, "TutTitle", "COMO JOGAR", 32, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) tutHeader.font = _titleFont;
            tutHeader.color = new Color(0.96f, 0.80f, 0.28f);
            tutHeader.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 252);
            tutHeader.GetComponent<RectTransform>().sizeDelta = new Vector2(600, 44);

            var tutTabsGo = new GameObject("TutorialTabs");
            tutTabsGo.transform.SetParent(tutContent.transform, false);
            var ttabRT = tutTabsGo.AddComponent<RectTransform>();
            ttabRT.anchoredPosition = new Vector2(0, 195);
            ttabRT.sizeDelta = new Vector2(820, 46);
            var ttabHL = tutTabsGo.AddComponent<HorizontalLayoutGroup>();
            ttabHL.spacing = 14; ttabHL.childAlignment = TextAnchor.MiddleCenter;
            ttabHL.childControlWidth = true; ttabHL.childControlHeight = true;
            ttabHL.childForceExpandWidth = true; ttabHL.childForceExpandHeight = true;
            var tab0 = CreateButtonInLayout(tutTabsGo.transform, "Tab0", "1. TRUCO", new Color(0.84f, 0.22f, 0.16f), 44);
            var tab1 = CreateButtonInLayout(tutTabsGo.transform, "Tab1", "2. ENVIDO & FLOR", new Color(0.14f, 0.46f, 0.86f), 44);
            var tab2 = CreateButtonInLayout(tutTabsGo.transform, "Tab2", "3. ROGUELIKE & LOJA", new Color(0.56f, 0.20f, 0.78f), 44);

            // Page 0: Truco
            var page0 = CreateStyledBox(tutContent.transform, "TutPage0", new Vector2(0, -18), new Vector2(840, 350), Color.white, Color.cyan);
            if (_metalBox != null) { var p0i = page0.GetComponent<Image>(); p0i.sprite = _metalBox; p0i.type = Image.Type.Sliced; }
            if (spriteDb != null)
            {
                CreateMiniCardPreview(page0.transform, spriteDb.GetCardSprite(Core.Suit.Espadas, 1), new Vector2(-325, 45), new Vector2(110, 148), 8f);
                CreateMiniCardPreview(page0.transform, spriteDb.GetCardSprite(Core.Suit.Bastos, 1), new Vector2(-245, 25), new Vector2(110, 148), -8f);
            }
            var p0Txt = CreateTMPText(page0.transform, "P0Text",
                "<color=#FFD166><b>OBJETIVO DA MÃO</b></color>\n" +
                "Cada jogador recebe <b>3 cartas</b> do baralho espanhol (40 cartas, sem 8 e 9).\n" +
                "A mão tem até <b>3 vazas</b>: quem vencer 2 de 3 leva os pontos!\n\n" +
                "<color=#FF6B6B><b>GRITAR ¡TRUCO!</b></color>\n" +
                "• <b>Mão Normal:</b> vale 1 ponto\n" +
                "• <b>¡TRUCO!:</b> sobe para 2 pontos (recusar dá 1 pt ao adversário)\n" +
                "• <b>¡RETRUCO!:</b> sobe para 3 pontos   |   <b>¡VALE CUATRO!:</b> 4 pontos\n\n" +
                "<color=#64DFDF><b>PARDA (EMPATE):</b></color> Se a 1ª vaza empatar, vence quem ganhar a 2ª. Se a 2ª empatar, vence quem ganhou a 1ª!",
                16, TextAlignmentOptions.TopLeft);
            var p0RT = p0Txt.GetComponent<RectTransform>();
            p0RT.sizeDelta = new Vector2(540, 310);
            p0RT.anchoredPosition = new Vector2(120, 0);

            // Page 1: Envido & Flor
            var page1 = CreateStyledBox(tutContent.transform, "TutPage1", new Vector2(0, -18), new Vector2(840, 350), Color.white, Color.cyan);
            if (_metalBox != null) { var p1i = page1.GetComponent<Image>(); p1i.sprite = _metalBox; p1i.type = Image.Type.Sliced; }
            if (spriteDb != null)
            {
                CreateMiniCardPreview(page1.transform, spriteDb.GetCardSprite(Core.Suit.Oros, 7), new Vector2(-325, 45), new Vector2(110, 148), 6f);
                CreateMiniCardPreview(page1.transform, spriteDb.GetCardSprite(Core.Suit.Oros, 6), new Vector2(-245, 25), new Vector2(110, 148), -6f);
            }
            var p1Txt = CreateTMPText(page1.transform, "P1Text",
                "<color=#4EA8DE><b>ENVIDO (APENAS NA 1ª VAZA)</b></color>\n" +
                "Some as <b>2 maiores cartas do mesmo naipe + 20</b>!\n" +
                "Exemplo ao lado: <b>7 + 6 de Oros + 20 = 33 pontos</b> (máximo!).\n" +
                "Figuras (10, 11, 12) valem <b>0</b> no Envido.\n\n" +
                "<color=#C77DFF><b>¡FLOR! (3 CARTAS DO MESMO NAIPE)</b></color>\n" +
                "Se todas as suas 3 cartas forem do mesmo naipe, você tem <b>FLOR</b>!\n" +
                "• <b>Envido:</b> vale 2 pontos   |   <b>Real Envido (+):</b> sobe para 5 pontos\n" +
                "• <b>Flor:</b> vale 3 pontos (e anula o Envido simples)!\n" +
                "Empates no Envido são vencidos por quem é o <b>Mano</b> (quem começa jogando).",
                16, TextAlignmentOptions.TopLeft);
            var p1RT = p1Txt.GetComponent<RectTransform>();
            p1RT.sizeDelta = new Vector2(540, 310);
            p1RT.anchoredPosition = new Vector2(120, 0);
            page1.SetActive(false);

            // Page 2: Roguelike & Loja
            var page2 = CreateStyledBox(tutContent.transform, "TutPage2", new Vector2(0, -18), new Vector2(840, 350), Color.white, Color.cyan);
            if (_metalBox != null) { var p2i = page2.GetComponent<Image>(); p2i.sprite = _metalBox; p2i.type = Image.Type.Sliced; }
            if (spriteDb != null)
            {
                CreateMiniCardPreview(page2.transform, spriteDb.GetJokerSprite("joker_argentino"), new Vector2(-325, 45), new Vector2(110, 148), 8f);
                CreateMiniCardPreview(page2.transform, spriteDb.GetJokerSprite("joker_banana"), new Vector2(-245, 25), new Vector2(110, 148), -8f);
            }
            var p2Txt = CreateTMPText(page2.transform, "P2Text",
                "<color=#FFD166><b>CAMPANHA ROGUELIKE DE 3 RODADAS</b></color>\n" +
                "Enfrente <b>Osvaldo \"El Gaucho\" Fierro</b> em 3 bares com metas crescentes:\n" +
                "San Telmo (8 pts) → Abasto (12 pts) → La Cueva del Patrón (15 pts).\n\n" +
                "<color=#80ED99><b>LOJA DO BOTECO & CURINGAS</b></color>\n" +
                "• Compre até <b>5 Curingas</b> que alteram forças, dão moedas ou bônus no Envido.\n" +
                "• Adicione cartas Bravas extras ou <b>purgue</b> cartas fracas (mín. 20 cartas).\n" +
                "• Tome <b>Fernet</b> (+$1 por vaza) ou <b>Cerveja</b> (+1 vida).\n\n" +
                "<color=#FF9F1C><b>HUMOR DO RIVAL:</b></color> Observe o emoji de humor do Osvaldo — ele muda de estratégia quando fica Calmo, Desconfiado, Irritado ou Eufórico!",
                16, TextAlignmentOptions.TopLeft);
            var p2RT = p2Txt.GetComponent<RectTransform>();
            p2RT.sizeDelta = new Vector2(540, 310);
            p2RT.anchoredPosition = new Vector2(120, 0);
            page2.SetActive(false);

            var btnCloseTut = CreateButton(tutContent.transform, "BtnCloseTutorial", "FECHAR", new Vector2(0, -245), new Vector2(240, 48), new Color(0.65f, 0.18f, 0.18f));
            tutorialModal.SetActive(false);

            // ========= RULES MODAL (Visual Card Hierarchy with Sprites) =========
            var rulesModal = CreateModal(canvasGo.transform, "RulesModal", out var rulesContent);
            rulesContent.GetComponent<RectTransform>().sizeDelta = new Vector2(1020, 660);

            var rulesHeader = CreateTMPText(rulesContent.transform, "RulesTitle", "HIERARQUIA OFICIAL DAS CARTAS", 32, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) rulesHeader.font = _titleFont;
            rulesHeader.color = new Color(0.96f, 0.80f, 0.28f);
            rulesHeader.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 285);
            rulesHeader.GetComponent<RectTransform>().sizeDelta = new Vector2(700, 44);

            var rulesSub = CreateTMPText(rulesContent.transform, "RulesSub", "Da mais forte (14) até a mais fraca (1) — Cartas 8 e 9 não existem no baralho", 15, TextAlignmentOptions.Center);
            rulesSub.color = new Color(0.85f, 0.82f, 0.72f);
            rulesSub.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 245);
            rulesSub.GetComponent<RectTransform>().sizeDelta = new Vector2(800, 26);

            var rulesScrollGo = new GameObject("RulesScroll");
            rulesScrollGo.transform.SetParent(rulesContent.transform, false);
            var rsRT = rulesScrollGo.AddComponent<RectTransform>();
            rsRT.anchoredPosition = new Vector2(0, -8);
            rsRT.sizeDelta = new Vector2(950, 450);
            var rsBg = rulesScrollGo.AddComponent<Image>();
            if (_metalBox != null) { rsBg.sprite = _metalBox; rsBg.type = Image.Type.Sliced; }
            else rsBg.color = new Color(0.06f, 0.05f, 0.06f, 0.9f);
            rulesScrollGo.AddComponent<Mask>().showMaskGraphic = true;
            var rScroll = rulesScrollGo.AddComponent<ScrollRect>();
            rScroll.horizontal = false;
            rScroll.scrollSensitivity = 30f;

            var rulesGridGo = new GameObject("RulesGrid");
            rulesGridGo.transform.SetParent(rulesScrollGo.transform, false);
            var rgRT = rulesGridGo.AddComponent<RectTransform>();
            rgRT.anchorMin = new Vector2(0, 1); rgRT.anchorMax = new Vector2(1, 1);
            rgRT.pivot = new Vector2(0.5f, 1);
            rgRT.offsetMin = Vector2.zero; rgRT.offsetMax = Vector2.zero;
            var rgGrid = rulesGridGo.AddComponent<GridLayoutGroup>();
            rgGrid.cellSize = new Vector2(445, 92);
            rgGrid.spacing = new Vector2(16, 10);
            rgGrid.padding = new RectOffset(20, 20, 16, 16);
            rgGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            rgGrid.constraintCount = 2;
            var rgCSF = rulesGridGo.AddComponent<ContentSizeFitter>();
            rgCSF.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            rScroll.content = rgRT;

            var hierarchy = new (int power, Core.Suit suit, int val, string title, string desc)[]
            {
                (14, Core.Suit.Espadas, 1, "1º - Ancho de Espadas", "A carta mais forte do jogo (Macho)"),
                (13, Core.Suit.Bastos, 1, "2º - Ancho de Bastos", "Segunda carta mais forte (Hembra)"),
                (12, Core.Suit.Espadas, 7, "3º - Siete de Espadas", "Siete Bravo — terceiro maior poder"),
                (11, Core.Suit.Oros, 7, "4º - Siete de Oro", "Quarto e último Bravo do baralho"),
                (10, Core.Suit.Copas, 3, "5º - Todos os 3 (Tres)", "Empatam entre si (qualquer naipe)"),
                (9,  Core.Suit.Oros, 2, "6º - Todos os 2 (Dos)", "Empatam entre si (qualquer naipe)"),
                (8,  Core.Suit.Copas, 1, "7º - 1 de Copas / Oros", "Ases falsos — empatam entre si"),
                (7,  Core.Suit.Espadas, 12, "8º - Todos os 12 (Rey)", "Figuras maiores no Truco"),
                (6,  Core.Suit.Copas, 11, "9º - Todos os 11 (Caballo)", "Superam Sotas, perdem para Reis"),
                (5,  Core.Suit.Bastos, 10, "10º - Todos os 10 (Sota)", "Menor das figuras espanholas"),
                (4,  Core.Suit.Copas, 7, "11º - 7 de Copas / Bastos", "Setes falsos — empatam entre si"),
                (3,  Core.Suit.Oros, 6, "12º - Todos os 6 (Seis)", "Cartas baixas"),
                (2,  Core.Suit.Bastos, 5, "13º - Todos os 5 (Cinco)", "Cartas baixas"),
                (1,  Core.Suit.Copas, 4, "14º - Todos os 4 (Cuatro)", "Carta mais fraca do Truco")
            };

            foreach (var item in hierarchy)
            {
                var rowGo = CreateStyledBox(rulesGridGo.transform, $"Rule_{item.power}", Vector2.zero, new Vector2(445, 92), Color.white, Color.gray);
                var rowHL = rowGo.AddComponent<HorizontalLayoutGroup>();
                rowHL.padding = new RectOffset(10, 10, 8, 8);
                rowHL.spacing = 12;
                rowHL.childAlignment = TextAnchor.MiddleLeft;
                rowHL.childControlWidth = true; rowHL.childControlHeight = true;
                rowHL.childForceExpandWidth = false; rowHL.childForceExpandHeight = false;

                // Card sprite inside white Card_Face_Bg
                var cardThumb = new GameObject("CardThumb");
                cardThumb.transform.SetParent(rowGo.transform, false);
                cardThumb.AddComponent<RectTransform>();
                var ctLE = cardThumb.AddComponent<LayoutElement>();
                ctLE.preferredWidth = 54; ctLE.preferredHeight = 74;
                var ctBg = cardThumb.AddComponent<Image>();
                if (_cardFaceBg != null) { ctBg.sprite = _cardFaceBg; ctBg.type = Image.Type.Sliced; }

                var ctArt = new GameObject("Art");
                ctArt.transform.SetParent(cardThumb.transform, false);
                var ctaRT = ctArt.AddComponent<RectTransform>();
                ctaRT.anchorMin = Vector2.zero; ctaRT.anchorMax = Vector2.one;
                ctaRT.offsetMin = new Vector2(2, 2); ctaRT.offsetMax = new Vector2(-2, -2);
                var ctaImg = ctArt.AddComponent<Image>();
                if (spriteDb != null) ctaImg.sprite = spriteDb.GetCardSprite(item.suit, item.val);
                ctaImg.preserveAspect = true;

                // Info text
                var infoCol = new GameObject("Info");
                infoCol.transform.SetParent(rowGo.transform, false);
                infoCol.AddComponent<RectTransform>();
                var icVL = infoCol.AddComponent<VerticalLayoutGroup>();
                icVL.spacing = 2; icVL.childControlWidth = true; icVL.childControlHeight = true;
                icVL.childForceExpandWidth = true; icVL.childForceExpandHeight = false;
                infoCol.AddComponent<LayoutElement>().flexibleWidth = 1;

                var tTitle = CreateTMPText(infoCol.transform, "Title", item.title, 16, TextAlignmentOptions.Left, FontStyles.Bold);
                tTitle.color = item.power >= 11 ? new Color(1f, 0.85f, 0.30f) : Color.white;
                var tDesc = CreateTMPText(infoCol.transform, "Desc", item.desc, 12, TextAlignmentOptions.Left);
                tDesc.color = new Color(0.80f, 0.78f, 0.70f);

                // Power badge
                var pwrBadge = CreateButtonInLayout(rowGo.transform, "Pwr", $"Força\n{item.power}",
                    item.power >= 11 ? new Color(0.84f, 0.22f, 0.16f) : new Color(0.18f, 0.36f, 0.62f), 54);
                var pbLE = pwrBadge.GetComponent<LayoutElement>();
                pbLE.preferredWidth = 60; pbLE.minWidth = 60;
                pwrBadge.GetComponent<Button>().interactable = false;
                pwrBadge.GetComponentInChildren<TMP_Text>().fontSize = 12;
            }

            var btnCloseRules = CreateButton(rulesContent.transform, "BtnCloseRules", "FECHAR", new Vector2(0, -275), new Vector2(240, 48), new Color(0.65f, 0.18f, 0.18f));
            rulesModal.SetActive(false);

            // ========= PAUSE MODAL =========
            var pauseModal = CreateModal(canvasGo.transform, "PauseModal", out var pauseContent);
            pauseContent.GetComponent<RectTransform>().sizeDelta = new Vector2(460, 400);
            var pTitle = CreateTMPText(pauseContent.transform, "PauseTitle", "PAUSADO", 32, TextAlignmentOptions.Center, FontStyles.Bold);
            if (_titleFont != null) pTitle.font = _titleFont;
            pTitle.color = new Color(0.96f, 0.80f, 0.28f);
            pTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 140);
            var btnResume = CreateButton(pauseContent.transform, "BtnResume", "CONTINUAR", new Vector2(0, 65), new Vector2(280, 50), new Color(0.16f, 0.56f, 0.24f));
            var btnPauseRules = CreateButton(pauseContent.transform, "BtnPauseRules", "REGRAS & CARTAS", new Vector2(0, 0), new Vector2(280, 48), new Color(0.16f, 0.44f, 0.82f));
            var btnPauseSound = CreateButton(pauseContent.transform, "BtnPauseSound", "Som: ON", new Vector2(0, -62), new Vector2(280, 48), new Color(0.28f, 0.24f, 0.20f));
            var btnQuit = CreateButton(pauseContent.transform, "BtnQuitToTitle", "SAIR PARA O MENU", new Vector2(0, -130), new Vector2(280, 48), new Color(0.62f, 0.18f, 0.18f));
            pauseModal.SetActive(false);
            rulesModal.transform.SetAsLastSibling();

            // ========= WIRE GameFlowController =========
            var gfcGo = new GameObject("GameFlowController");
            var gfc = gfcGo.AddComponent<Presentation.GameFlowController>();
            SetField(gfc, "_titlePanel", titlePanel);
            SetField(gfc, "_gamePanel", gamePanel);
            SetField(gfc, "_shopPanel", shopPanel);
            SetField(gfc, "_gameOverPanel", gameOverPanel);
            SetField(gfc, "_runWonPanel", runWonPanel);
            SetField(gfc, "_btnNewGame", btnNewGame.GetComponent<Button>());
            SetField(gfc, "_btnTutorial", btnTutorial.GetComponent<Button>());
            SetField(gfc, "_btnRules", btnRules.GetComponent<Button>());
            SetField(gfc, "_btnToggleSound", btnSound.GetComponent<Button>());
            SetField(gfc, "_soundToggleLabel", btnSound.GetComponentInChildren<TMP_Text>());
            SetField(gfc, "_tutorialModal", tutorialModal);
            SetField(gfc, "_btnCloseTutorial", btnCloseTut.GetComponent<Button>());
            SetField(gfc, "_tutorialTabButtons", new Button[] { tab0.GetComponent<Button>(), tab1.GetComponent<Button>(), tab2.GetComponent<Button>() });
            SetField(gfc, "_tutorialPages", new GameObject[] { page0, page1, page2 });
            SetField(gfc, "_rulesModal", rulesModal);
            SetField(gfc, "_btnCloseRules", btnCloseRules.GetComponent<Button>());
            SetField(gfc, "_pauseModal", pauseModal);
            SetField(gfc, "_btnTablePause", btnTablePause.GetComponent<Button>());
            SetField(gfc, "_btnResume", btnResume.GetComponent<Button>());
            SetField(gfc, "_btnPauseRules", btnPauseRules.GetComponent<Button>());
            SetField(gfc, "_btnPauseSound", btnPauseSound.GetComponent<Button>());
            SetField(gfc, "_pauseSoundLabel", btnPauseSound.GetComponentInChildren<TMP_Text>());
            SetField(gfc, "_btnQuitToTitle", btnQuit.GetComponent<Button>());
            SetField(gfc, "_gameOverStats", goStats);
            SetField(gfc, "_btnGameOverRestart", btnGORestart.GetComponent<Button>());
            SetField(gfc, "_runWonStats", rwStats);
            SetField(gfc, "_btnRunWonRestart", btnRWRestart.GetComponent<Button>());
            SetField(gfc, "_spriteDb", spriteDb);

            // ========= WIRE TableController =========
            var tc = gamePanel.AddComponent<Presentation.TableController>();
            SetField(tc, "_spriteDb", spriteDb);
            SetField(tc, "_cardPrefab", cardPrefab);
            SetField(tc, "_emptySlotSprite", _slotCard);
            SetField(tc, "_cardFaceBgSprite", _cardFaceBg);
            SetField(tc, "_holoMat", _holoMat);
            SetField(tc, "_vazaActiveSprite", _vazaActive);
            SetField(tc, "_vazaInactiveSprite", _vazaInactive);
            SetField(tc, "_vazaBoxes", vazaBoxes);
            SetField(tc, "_vazaActiveLabels", vazaActiveLabels);
            SetField(tc, "_vazaResultTexts", vazaResultTexts);
            SetField(tc, "_envidoPreviewText", envidoPreviewText);
            SetField(tc, "_playerMatches", playerMatches);
            SetField(tc, "_oppMatches", oppMatches);
            SetField(tc, "_modBarNameText", modBarNameText);
            SetField(tc, "_modCoinsText", modCoinsText);
            SetField(tc, "_modLivesIcons", modLivesIcons);
            SetField(tc, "_deckCountText", deckCountText);
            SetField(tc, "_trucoMultBadgeText", trucoMultBadgeText);
            SetField(tc, "_shakeRoot", gamePanel.GetComponent<RectTransform>());
            SetField(tc, "_bigCalloutPanel", bigCalloutPanel);
            SetField(tc, "_bigCalloutText", bigCalloutText);
            SetField(tc, "_playerHandContainer", playerHandGo.GetComponent<RectTransform>());
            SetField(tc, "_activeJokersContainer", activeJokersContainer.GetComponent<RectTransform>());
            SetField(tc, "_trickSlotPlayer0", trickPlayerSlots[0]);
            SetField(tc, "_trickSlotPlayer1", trickPlayerSlots[1]);
            SetField(tc, "_trickSlotPlayer2", trickPlayerSlots[2]);
            SetField(tc, "_trickSlotOpponent0", trickOppSlots[0]);
            SetField(tc, "_trickSlotOpponent1", trickOppSlots[1]);
            SetField(tc, "_trickSlotOpponent2", trickOppSlots[2]);
            SetField(tc, "_playerScoreText", pScoreText);
            SetField(tc, "_opponentScoreText", oScoreText);
            SetField(tc, "_pointsToWinText", ptsWinText);
            SetField(tc, "_manoIndicatorText", manoIndicatorText);
            SetField(tc, "_roundLabel", roundLabel.GetComponent<TMP_Text>());
            SetField(tc, "_opponentPortrait", portraitImg);
            SetField(tc, "_opponentFrame", oppFrameImg);
            SetField(tc, "_opponentMoodIcon", oppMoodIcon);
            SetField(tc, "_moodSprites", _moodSprites);
            SetField(tc, "_opponentNameText", oppNameText);
            SetField(tc, "_opponentMoodLabel", oppMoodText);
            SetField(tc, "_speechBubbleText", speechText);
            SetField(tc, "_speechBubblePanel", speechPanel);
            SetField(tc, "_opponentHandCardBacks", oppHandCardBacks);
            SetField(tc, "_btnEnvido", btnEnvido.GetComponent<Button>());
            SetField(tc, "_btnFlor", btnFlor.GetComponent<Button>());
            SetField(tc, "_btnTruco", btnTruco.GetComponent<Button>());
            SetField(tc, "_btnFold", btnFold.GetComponent<Button>());
            SetField(tc, "_betResponseModal", betModal);
            SetField(tc, "_betResponseTitle", betTitle.GetComponent<TMP_Text>());
            SetField(tc, "_btnQuiero", btnQuiero.GetComponent<Button>());
            SetField(tc, "_btnNoQuiero", btnNoQuiero.GetComponent<Button>());
            SetField(tc, "_btnRetruco", btnRetruco.GetComponent<Button>());
            SetField(tc, "_btnValeCuatro", btnValeCuatro.GetComponent<Button>());
            SetField(tc, "_envidoResponseModal", envidoModal);
            SetField(tc, "_envidoResponseTitle", envidoTitle.GetComponent<TMP_Text>());
            SetField(tc, "_btnEnvidoQuiero", btnEQ.GetComponent<Button>());
            SetField(tc, "_btnEnvidoNoQuiero", btnENQ.GetComponent<Button>());
            SetField(tc, "_btnRespondRealEnvido", btnRE.GetComponent<Button>());
            SetField(tc, "_btnRespondFlor", btnRF.GetComponent<Button>());
            SetField(tc, "_turnIndicator", turnInd.GetComponent<TMP_Text>());
            SetField(tc, "_handStakeText", handStakeText);
            SetField(tc, "_matchEndPanel", matchEndPanel);
            SetField(tc, "_matchEndTitle", meTitle.GetComponent<TMP_Text>());
            SetField(tc, "_matchEndDetails", meDetails);
            SetField(tc, "_btnMatchEndContinue", btnMEContinue.GetComponent<Button>());

            SetField(gfc, "_tableController", tc);

            // ========= WIRE ShopController =========
            var sc = shopPanel.AddComponent<Presentation.ShopController>();
            SetField(sc, "_spriteDb", spriteDb);
            SetField(sc, "_coinsText", coinsText);
            SetField(sc, "_livesText", livesText);
            SetField(sc, "_equippedHeaderLabel", eqLabel);
            SetField(sc, "_jokerSaleContainer", jokerSaleContainer.GetComponent<RectTransform>());
            SetField(sc, "_jokerSaleItemPrefab", jokerSaleItem);
            SetField(sc, "_equippedJokersContainer", equippedContainer.GetComponent<RectTransform>());
            SetField(sc, "_equippedJokerPrefab", equippedJokerItem);
            SetField(sc, "_cardSaleContainer", cardSaleContainer.GetComponent<RectTransform>());
            SetField(sc, "_cardSaleItemPrefab", cardSaleItem);
            SetField(sc, "_drinkContainer", drinkContainer.GetComponent<RectTransform>());
            SetField(sc, "_drinkItemPrefab", drinkItem);
            SetField(sc, "_deckStatsText", deckStatsText);
            SetField(sc, "_purgeCostText", purgeCostText);
            SetField(sc, "_btnPurge", btnPurge.GetComponent<Button>());
            SetField(sc, "_purgeModal", purgeModal);
            SetField(sc, "_purgeCardList", purgeCardList.GetComponent<RectTransform>());
            SetField(sc, "_purgeCardItemPrefab", purgeCardItem);
            SetField(sc, "_btnCancelPurge", btnCancelPurge.GetComponent<Button>());
            SetField(sc, "_nextRoundText", nextRoundText);
            SetField(sc, "_opponentPreview", oppPreview);
            SetField(sc, "_btnContinue", btnContinue.GetComponent<Button>());

            SetField(gfc, "_shopController", sc);

            // ========= PARTICLE LAYER (for card & trick pixel bursts) =========
            var particleLayerGo = new GameObject("CardParticleLayer");
            particleLayerGo.transform.SetParent(gamePanel.transform, false);
            var plRT = particleLayerGo.AddComponent<RectTransform>();
            plRT.anchorMin = Vector2.zero; plRT.anchorMax = Vector2.one;
            plRT.offsetMin = Vector2.zero; plRT.offsetMax = Vector2.zero;
            var particleSys = particleLayerGo.AddComponent<Presentation.CardParticleBurst>();
            SetField(particleSys, "_particleLayer", plRT);

            // ========= BALATRO CRT OVERLAY (top-most, non-blocking) =========
            if (_crtMat != null)
            {
                var crtGo = new GameObject("BalatroCRTOverlay");
                crtGo.transform.SetParent(canvasGo.transform, false);
                var crtRT = crtGo.AddComponent<RectTransform>();
                crtRT.anchorMin = Vector2.zero;
                crtRT.anchorMax = Vector2.one;
                crtRT.offsetMin = Vector2.zero;
                crtRT.offsetMax = Vector2.zero;
                var crtImg = crtGo.AddComponent<Image>();
                crtImg.material = _crtMat;
                crtImg.color = Color.white;
                crtImg.raycastTarget = false;
                crtGo.transform.SetAsLastSibling();
            }

            // Save scene
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, "Assets/Scenes/BotecoGame.unity");

            Debug.Log("✅ Cena BotecoGame construída com sucesso!");
        }

        // ---- HELPERS ----

        enum AnchorPreset { MiddleCenter, TopLeft, TopRight, BottomLeft, BottomStretch, TopStretch, Stretch }

        static void CreateMiniCardPreview(Transform parent, Sprite artSprite, Vector2 pos, Vector2 size, float rotZ)
        {
            var card = new GameObject("MiniCard");
            card.transform.SetParent(parent, false);
            var rt = card.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            rt.localEulerAngles = new Vector3(0, 0, rotZ);
            var bg = card.AddComponent<Image>();
            if (_cardFaceBg != null) { bg.sprite = _cardFaceBg; bg.type = Image.Type.Sliced; }
            bg.raycastTarget = false;
            AddShadow(card, new Color(0, 0, 0, 0.65f), new Vector2(4, -4));

            var artGo = new GameObject("Art");
            artGo.transform.SetParent(card.transform, false);
            var artRT = artGo.AddComponent<RectTransform>();
            artRT.anchorMin = Vector2.zero; artRT.anchorMax = Vector2.one;
            artRT.offsetMin = new Vector2(4, 4); artRT.offsetMax = new Vector2(-4, -4);
            var artImg = artGo.AddComponent<Image>();
            artImg.sprite = artSprite;
            artImg.preserveAspect = true;
            artImg.raycastTarget = false;
        }

        static GameObject CreateFullPanel(Transform parent, string name, Color bgColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = true;
            return go;
        }

        static GameObject CreatePanel(Transform parent, string name, AnchorPreset preset, Vector2 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            var img = go.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0);
            img.raycastTarget = false;
            return go;
        }

        static GameObject CreateModal(Transform parent, string name, out GameObject contentBox)
        {
            // Semi-transparent backdrop
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var bg = go.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.7f);
            bg.raycastTarget = true;

            // Content box
            contentBox = new GameObject("Content");
            contentBox.transform.SetParent(go.transform, false);
            var boxRT = contentBox.AddComponent<RectTransform>();
            boxRT.sizeDelta = new Vector2(620, 320);
            var boxBg = contentBox.AddComponent<Image>();
            if (_panelWood != null)
            {
                boxBg.sprite = _panelWood;
                boxBg.type = Image.Type.Sliced;
                boxBg.color = Color.white;
            }
            else
            {
                boxBg.color = new Color(0.11f, 0.08f, 0.06f, 0.96f);
                AddOutline(contentBox, new Color(0.83f, 0.69f, 0.22f, 0.80f), new Vector2(2, -2));
            }
            AddShadow(contentBox, new Color(0, 0, 0, 0.75f), new Vector2(5, -5));

            return go;
        }

        static TMP_Text CreateTMPText(Transform parent, string name, string text, float fontSize, TextAlignmentOptions alignment, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(400, 30);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.fontStyle = style;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            return tmp;
        }

        static void AddSwirlBackground(Transform parent, Sprite fallbackSprite, Color tint)
        {
            var go = new GameObject("Background");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            if (_swirlMat != null)
            {
                img.material = _swirlMat;
                img.color = tint;
            }
            else if (fallbackSprite != null)
            {
                img.sprite = fallbackSprite;
                img.color = tint;
            }
            img.raycastTarget = false;
        }

        static void AddFullBackground(Transform parent, Sprite sprite, Color tint)
        {
            if (sprite == null) return;
            var go = new GameObject("Background");
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = tint;
            img.preserveAspect = false;
            img.raycastTarget = false;
        }

        static GameObject CreateStyledBox(Transform parent, string name, Vector2 pos, Vector2 size, Color bgColor, Color borderColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            if (_panelWood != null)
            {
                img.sprite = _panelWood;
                img.type = Image.Type.Sliced;
                // Keep Panel_Wood's dark wood & gold trim crisp
                img.color = Color.white;
            }
            else
            {
                img.color = bgColor;
                AddOutline(go, borderColor, new Vector2(2, -2));
            }
            img.raycastTarget = false;
            AddShadow(go, new Color(0, 0, 0, 0.65f), new Vector2(4, -4));
            return go;
        }

        static void AddOutline(GameObject go, Color color, Vector2 distance)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
        }

        static void AddShadow(GameObject go, Color color, Vector2 distance)
        {
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
        }

        static GameObject CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            if (_btnBevel != null)
            {
                img.sprite = _btnBevel;
                img.type = Image.Type.Sliced;
            }
            else
            {
                AddOutline(go, new Color(0.95f, 0.85f, 0.55f, 0.45f), new Vector2(1.5f, -1.5f));
            }
            img.color = color;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            AddShadow(go, new Color(0, 0, 0, 0.6f), new Vector2(2, -3));

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(go.transform, false);
            var trt = txtGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 18;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return go;
        }

        static GameObject CreateButtonInLayout(Transform parent, string name, string label, Color color, float height)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            var img = go.AddComponent<Image>();
            if (_btnBevel != null)
            {
                img.sprite = _btnBevel;
                img.type = Image.Type.Sliced;
            }
            else
            {
                AddOutline(go, new Color(0.95f, 0.85f, 0.55f, 0.45f), new Vector2(1.2f, -1.2f));
            }
            img.color = color;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            AddShadow(go, new Color(0, 0, 0, 0.5f), new Vector2(2, -2));

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(go.transform, false);
            var trt = txtGo.AddComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 15;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return go;
        }

        static GameObject CreateContainer(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var vl = go.AddComponent<VerticalLayoutGroup>();
            vl.spacing = 6;
            vl.childControlWidth = true;
            vl.childControlHeight = true;
            vl.childForceExpandWidth = true;
            vl.childForceExpandHeight = false;
            var le = go.AddComponent<LayoutElement>();
            le.flexibleWidth = 1;
            return go;
        }

        static void SetField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) field.SetValue(target, value);
            else Debug.LogWarning($"Field '{fieldName}' not found on {target.GetType().Name}");
        }
    }
}
