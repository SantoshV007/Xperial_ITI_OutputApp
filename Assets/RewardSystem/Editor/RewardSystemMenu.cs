using DesignPatterns.Quiz;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RewardSystem
{
    /// <summary>
    /// Editor helpers to quickly scaffold the reward system inside a scene.
    /// Creates the manager + burst effect, center popup, burst area, singularity icon
    /// and per-reward total display rows (XP top-left, Coins top-right by default).
    /// </summary>
    public static class RewardSystemMenu
    {
        [MenuItem("Reward System/Create Reward System (Scene)")]
        public static void CreateRewardSystem()
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGo = new GameObject("RewardCanvas");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
                canvasGo.AddComponent<GraphicRaycaster>();

                Undo.RegisterCreatedObjectUndo(canvasGo, "Create Reward Canvas");
            }

            GameObject rootGo = new GameObject("RewardSystem", typeof(RewardSystemManager));
            Undo.RegisterCreatedObjectUndo(rootGo, "Create Reward System");
            rootGo.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = rootGo.GetComponent<RectTransform>();
            Stretch(rootRect);

            RewardSystemManager manager = rootGo.GetComponent<RewardSystemManager>();

            // ---- Burst effects (one per major reward track) ----
            RewardBurstEffect burstEffect = CreateBurstEffect(rootRect, "BurstArea", out RectTransform burstRect,
                out RectTransform popupRect, out CanvasGroup popupCg, out QuizTextElement amountText,
                out Image symbolImage, out Image singleImage);

            RewardBurstEffect coinBurst = CreateBurstEffect(rootRect, "BurstArea_Coins", out RectTransform coinsBurstRect,
                out RectTransform coinsPopupRect, out CanvasGroup coinsPopupCg, out QuizTextElement coinsAmountText,
                out Image coinsSymbolImage, out Image coinsSingleImage);

            // ---- Total rows per reward type ----
            RewardTypeData xp = CreateTotalRow(burstRect, RewardType.XP, "Xperial Points", "XP",
                new Vector2(0f, 1f), new Vector2(20f, -20f));
            RewardTypeData coins = CreateTotalRow(burstRect, RewardType.Coins, "Coins", "Coins",
                new Vector2(1f, 1f), new Vector2(-20f, -20f));

            // ---- Wire up everything through serialized properties ----
            WireManager(manager, new System.Collections.Generic.List<RewardTypeData> { xp, coins });
            manager.EditorSetBurstEffect(burstEffect);
            manager.EditorSetCoinBurstEffect(coinBurst);

            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(burstEffect);
            EditorUtility.SetDirty(coinBurst);
            Selection.activeGameObject = rootGo;
            Debug.Log("Reward System created. Assign the symbol sprites and totals in the Inspector.");
        }

        private static RewardBurstEffect CreateBurstEffect(RectTransform parent, string burstName,
            out RectTransform burstRect, out RectTransform popupRect, out CanvasGroup popupCg,
            out QuizTextElement amountText, out Image symbolImage, out Image singleImage)
        {
            // ---- Burst area (full screen) ----
            GameObject burstGo = new GameObject(burstName, typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(burstGo, "Create Burst Area");
            burstGo.transform.SetParent(parent, false);
            burstRect = burstGo.GetComponent<RectTransform>();
            Stretch(burstRect);

            RewardBurstEffect burstEffect = burstGo.AddComponent<RewardBurstEffect>();

            // ---- Center popup (+10 + symbol) ----
            GameObject popupGo = new GameObject("RewardPopup", typeof(RectTransform), typeof(CanvasGroup));
            Undo.RegisterCreatedObjectUndo(popupGo, "Create Reward Popup");
            popupGo.transform.SetParent(burstRect, false);
            popupRect = popupGo.GetComponent<RectTransform>();
            popupRect.anchorMin = new Vector2(0.5f, 0.5f);
            popupRect.anchorMax = new Vector2(0.5f, 0.5f);
            popupRect.pivot = new Vector2(0.5f, 0.5f);
            popupRect.sizeDelta = new Vector2(260f, 120f);
            popupGo.SetActive(false);

            popupCg = popupGo.GetComponent<CanvasGroup>();
            popupCg.blocksRaycasts = false;
            popupCg.interactable = false;

            // FX CanvasGroup wrapping symbol + text (driven by RewardBurstEffect.fxCanvasGroup)
            GameObject fxGo = new GameObject("PopupFx", typeof(RectTransform), typeof(CanvasGroup));
            Undo.RegisterCreatedObjectUndo(fxGo, "Create Popup FX Group");
            fxGo.transform.SetParent(popupRect, false);
            RectTransform fxRect = fxGo.GetComponent<RectTransform>();
            Stretch(fxRect);
            CanvasGroup fxCg = fxGo.GetComponent<CanvasGroup>();
            fxCg.blocksRaycasts = false;
            fxCg.interactable = false;
            fxCg.alpha = 0f;

            // symbol image inside the fx group
            GameObject symbolGo = new GameObject("RewardSymbol", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(symbolGo, "Create Reward Symbol");
            symbolGo.transform.SetParent(fxRect, false);
            symbolImage = symbolGo.AddComponent<Image>();
            symbolImage.raycastTarget = false;
            RectTransform symbolRect = symbolGo.GetComponent<RectTransform>();
            symbolRect.sizeDelta = new Vector2(72f, 72f);
            symbolRect.anchoredPosition = new Vector2(70f, 0f);
            symbolRect.anchorMin = new Vector2(0.5f, 0.5f);
            symbolRect.anchorMax = new Vector2(0.5f, 0.5f);

            // "+quantity" text inside the fx group
            GameObject amountGo = new GameObject("AmountText", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(amountGo, "Create Amount Text");
            amountGo.transform.SetParent(fxRect, false);
            amountText = amountGo.AddComponent<QuizTextElement>();
            amountText.SetText("+0");
            amountText.SetFontSize(64);
            amountText.SetAlignment(TextAnchor.MiddleRight);
            RectTransform amountRect = amountGo.GetComponent<RectTransform>();
            amountRect.sizeDelta = new Vector2(160f, 100f);
            amountRect.anchoredPosition = new Vector2(-30f, 0f);
            amountRect.anchorMin = new Vector2(0.5f, 0.5f);
            amountRect.anchorMax = new Vector2(0.5f, 0.5f);

            // ---- Singularity icon (disabled template used to instantiate flashes) ----
            GameObject singleGo = new GameObject("SingularityIcon", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(singleGo, "Create Singularity Icon");
            singleGo.transform.SetParent(burstRect, false);
            singleImage = singleGo.AddComponent<Image>();
            singleImage.sprite = symbolImage.sprite;
            singleImage.raycastTarget = false;
            RectTransform singleRect = singleGo.GetComponent<RectTransform>();
            singleRect.sizeDelta = new Vector2(28f, 28f);
            singleRect.anchorMin = new Vector2(0.5f, 0.5f);
            singleRect.anchorMax = new Vector2(0.5f, 0.5f);
            singleGo.SetActive(false);

            WireBurst(burstEffect, popupRect, popupCg, amountText, symbolImage, burstRect, singleImage, fxCg);

            return burstEffect;
        }

        private static void WireManager(RewardSystemManager manager, System.Collections.Generic.List<RewardTypeData> types)
        {
            SerializedObject so = new SerializedObject(manager);
            SerializedProperty list = so.FindProperty("rewardTypes");
            list.ClearArray();

            for (int i = 0; i < types.Count; i++)
            {
                list.InsertArrayElementAtIndex(i);
                SerializedProperty el = list.GetArrayElementAtIndex(i);

                el.FindPropertyRelative("type").enumValueIndex = (int)types[i].type;
                el.FindPropertyRelative("displayName").stringValue = types[i].displayName;
                el.FindPropertyRelative("symbolImage").objectReferenceValue = types[i].symbolImage;
                el.FindPropertyRelative("totalArea").objectReferenceValue = types[i].totalArea;
                el.FindPropertyRelative("totalText").objectReferenceValue = types[i].totalText;
                el.FindPropertyRelative("startingTotal").intValue = types[i].startingTotal;
            }

            so.ApplyModifiedProperties();
        }

        private static void WireBurst(RewardBurstEffect effect, RectTransform popupRoot, CanvasGroup popupCg,
            QuizTextElement amountText, Image symbolImage, RectTransform burstArea, Image singularityPrefab, CanvasGroup fxCg)
        {
            SerializedObject so = new SerializedObject(effect);

            so.FindProperty("popupRoot").objectReferenceValue = popupRoot;
            so.FindProperty("popupCanvasGroup").objectReferenceValue = popupCg;
            so.FindProperty("amountText").objectReferenceValue = amountText;
            so.FindProperty("symbolImage").objectReferenceValue = symbolImage;
            so.FindProperty("burstArea").objectReferenceValue = burstArea;
            so.FindProperty("singularityPrefab").objectReferenceValue = singularityPrefab;
            so.FindProperty("fxCanvasGroup").objectReferenceValue = fxCg;

            so.ApplyModifiedProperties();
        }

        private static RewardTypeData CreateTotalRow(Transform parent, RewardType type, string displayName, string shortName,
            Vector2 anchor, Vector2 offset)
        {
            RewardTypeData data = new RewardTypeData();
            data.type = type;
            data.displayName = displayName;

            GameObject rowGo = new GameObject(type + "_Total", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(rowGo, "Create Total Row");
            rowGo.transform.SetParent(parent, false);
            RectTransform rowRect = rowGo.GetComponent<RectTransform>();
            rowRect.anchorMin = anchor;
            rowRect.anchorMax = anchor;
            rowRect.pivot = anchor;
            rowRect.anchoredPosition = offset;
            rowRect.sizeDelta = new Vector2(220f, 64f);

            // label text
            GameObject labelGo = new GameObject("Label", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(labelGo, "Create Total Label");
            labelGo.transform.SetParent(rowRect, false);
            QuizTextElement label = labelGo.AddComponent<QuizTextElement>();
            label.SetText(shortName);
            label.SetFontSize(28);
            label.SetAlignment(TextAnchor.MiddleLeft);
            RectTransform labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 0.5f);
            labelRect.anchorMax = new Vector2(0f, 0.5f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.sizeDelta = new Vector2(110f, 50f);

            // value text
            GameObject valueGo = new GameObject("Value", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(valueGo, "Create Total Value");
            valueGo.transform.SetParent(rowRect, false);
            QuizTextElement value = valueGo.AddComponent<QuizTextElement>();
            value.SetText("0");
            value.SetFontSize(34);
            value.SetAlignment(TextAnchor.MiddleRight);
            RectTransform valueRect = valueGo.GetComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(1f, 0.5f);
            valueRect.anchorMax = new Vector2(1f, 0.5f);
            valueRect.pivot = new Vector2(1f, 0.5f);
            valueRect.anchoredPosition = Vector2.zero;
            valueRect.sizeDelta = new Vector2(110f, 50f);

            // symbol image (left edge)
            GameObject symGo = new GameObject("Symbol", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(symGo, "Create Total Symbol");
            symGo.transform.SetParent(rowRect, false);
            Image symImage = symGo.AddComponent<Image>();
            symImage.raycastTarget = false;
            RectTransform symRect = symGo.GetComponent<RectTransform>();
            symRect.anchorMin = new Vector2(0f, 0.5f);
            symRect.anchorMax = new Vector2(0f, 0.5f);
            symRect.pivot = new Vector2(0f, 0.5f);
            symRect.anchoredPosition = new Vector2(8f, 0f);
            symRect.sizeDelta = new Vector2(40f, 40f);

            data.totalArea = rowRect;
            data.totalText = value;
            data.symbolImage = symImage.sprite;

            return data;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}