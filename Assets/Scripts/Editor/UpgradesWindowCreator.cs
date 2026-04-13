using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace OmniumLessons
{
    public class UpgradesWindowCreator : EditorWindow
    {
        [MenuItem("Tools/Omnium/Create FINAL Stable UI")]
        public static void CreateUpgradesUI()
        {
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasGO = new GameObject("Canvas");
                canvas = canvasGO.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasGO.AddComponent<CanvasScaler>();
                canvasGO.AddComponent<GraphicRaycaster>();
            }

            // Цвета
            Color bgColor = new Color(0.1f, 0.1f, 0.12f, 1f);
            Color headerColor = new Color(0.14f, 0.14f, 0.18f, 1f);
            Color itemColor = new Color(0.18f, 0.18f, 0.22f, 1f);
            Color accentColor = new Color(0.55f, 0.45f, 0.9f, 1f);
            Color goldColor = new Color(1f, 0.8f, 0.2f, 1f);

            // 1. ОКНО
            GameObject windowGO = new GameObject("UpgradesWindow", typeof(Image), typeof(UpgradesWindow));
            windowGO.transform.SetParent(canvas.transform, false);
            RectTransform windowRect = windowGO.GetComponent<RectTransform>();
            windowRect.sizeDelta = new Vector2(550, 750);
            windowGO.GetComponent<Image>().color = bgColor;

            // 2. ШАПКА (Header)
            GameObject headerGO = new GameObject("Header", typeof(Image));
            headerGO.transform.SetParent(windowGO.transform, false);
            RectTransform headerRect = headerGO.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 80);
            headerGO.GetComponent<Image>().color = headerColor;
            CreateText(headerGO.transform, "Title", "UPGRADE SHOP", Vector2.zero, 26, Color.white, FontStyles.Bold);

            // 3. БАЛАНС (Footer)
            GameObject footerGO = new GameObject("Footer", typeof(Image));
            footerGO.transform.SetParent(windowGO.transform, false);
            RectTransform footerRect = footerGO.GetComponent<RectTransform>();
            footerRect.anchorMin = new Vector2(0, 0);
            footerRect.anchorMax = new Vector2(1, 0);
            footerRect.pivot = new Vector2(0.5f, 0);
            footerRect.sizeDelta = new Vector2(0, 70);
            footerGO.GetComponent<Image>().color = headerColor;
            CreateText(footerGO.transform, "Balance", "CURRENT BALANCE: 1500 XP", Vector2.zero, 20, goldColor, FontStyles.Bold);

            // 4. SCROLL VIEW
            GameObject scrollViewGO = new GameObject("ScrollView", typeof(ScrollRect));
            scrollViewGO.transform.SetParent(windowGO.transform, false);
            RectTransform scrollRectTransform = scrollViewGO.GetComponent<RectTransform>();
            scrollRectTransform.anchorMin = Vector2.zero;
            scrollRectTransform.anchorMax = Vector2.one;
            scrollRectTransform.offsetMin = new Vector2(10, 80);
            scrollRectTransform.offsetMax = new Vector2(-10, -90);

            GameObject viewportGO = new GameObject("Viewport", typeof(Image), typeof(Mask));
            viewportGO.transform.SetParent(scrollViewGO.transform, false);
            RectTransform viewportRect = viewportGO.GetComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.sizeDelta = Vector2.zero;
            viewportGO.GetComponent<Mask>().showMaskGraphic = false;

            GameObject contentGO = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGO.transform.SetParent(viewportGO.transform, false);
            RectTransform contentRect = contentGO.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 0);

            VerticalLayoutGroup vlg = contentGO.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(15, 15, 15, 15);
            vlg.spacing = 20;
            vlg.childControlHeight = false;
            vlg.childForceExpandHeight = false;

            ContentSizeFitter csf = contentGO.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect scrollRect = scrollViewGO.GetComponent<ScrollRect>();
            scrollRect.content = contentRect;
            scrollRect.viewport = viewportRect;
            scrollRect.horizontal = false;

            // 5. КАРТОЧКА НАВЫКА (ПРЕФАБ)
            GameObject skillGO = new GameObject("SkillItemPrefab", typeof(Image), typeof(HorizontalLayoutGroup), typeof(SkillItemUI));
            skillGO.transform.SetParent(contentGO.transform, false);
            RectTransform skillRect = skillGO.GetComponent<RectTransform>();
            skillRect.anchorMin = new Vector2(0, 1);
            skillRect.anchorMax = new Vector2(1, 1);
            skillRect.sizeDelta = new Vector2(0, 120);
            skillGO.GetComponent<Image>().color = itemColor;

            HorizontalLayoutGroup hlg = skillGO.GetComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(15, 15, 10, 10);
            hlg.spacing = 20;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true; // Важно для распределения места
            hlg.childForceExpandWidth = false;

            SkillItemUI skillComp = skillGO.GetComponent<SkillItemUI>();

            // --- БЛОК 1: Иконка ---
            GameObject iconGO = new GameObject("Icon", typeof(Image), typeof(LayoutElement));
            iconGO.transform.SetParent(skillGO.transform, false);
            iconGO.GetComponent<Image>().color = new Color(1, 1, 1, 0.15f);
            iconGO.GetComponent<LayoutElement>().preferredWidth = 80;
            iconGO.GetComponent<LayoutElement>().preferredHeight = 80;

            // --- БЛОК 2: Информация (Центр) ---
            GameObject infoGO = new GameObject("Info", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            infoGO.transform.SetParent(skillGO.transform, false);
            infoGO.GetComponent<LayoutElement>().flexibleWidth = 1; // Занимает всё свободное место
            
            VerticalLayoutGroup infoVlg = infoGO.GetComponent<VerticalLayoutGroup>();
            infoVlg.childAlignment = TextAnchor.MiddleLeft;
            infoVlg.childControlHeight = true;
            infoVlg.childForceExpandHeight = false;

            TextMeshProUGUI title = CreateText(infoGO.transform, "Title", "Skill Name", Vector2.zero, 20, Color.white, FontStyles.Bold);
            title.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI desc = CreateText(infoGO.transform, "Desc", "Description of current skill...", Vector2.zero, 14, new Color(0.7f,0.7f,0.7f), FontStyles.Normal);
            desc.alignment = TextAlignmentOptions.Left;

            // --- БЛОК 3: Покупка (Справа) ---
            GameObject buyGO = new GameObject("BuyBlock", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            buyGO.transform.SetParent(skillGO.transform, false);
            buyGO.GetComponent<LayoutElement>().preferredWidth = 120;

            VerticalLayoutGroup buyVlg = buyGO.GetComponent<VerticalLayoutGroup>();
            buyVlg.childAlignment = TextAnchor.MiddleRight;
            buyVlg.spacing = 5;

            TextMeshProUGUI costText = CreateText(buyGO.transform, "Cost", "500 XP", Vector2.zero, 18, goldColor, FontStyles.Bold);
            costText.alignment = TextAlignmentOptions.Right;

            GameObject btnGO = new GameObject("BuyButton", typeof(Image), typeof(Button));
            btnGO.transform.SetParent(buyGO.transform, false);
            btnGO.GetComponent<RectTransform>().sizeDelta = new Vector2(110, 40);
            btnGO.GetComponent<Image>().color = accentColor;
            CreateText(btnGO.transform, "Text", "BUY", Vector2.zero, 14, Color.white, FontStyles.Bold);

            // Связываем скрипты
            skillComp.GetType().GetField("titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(skillComp, title);
            skillComp.GetType().GetField("descriptionText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(skillComp, desc);
            skillComp.GetType().GetField("costText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(skillComp, costText);
            skillComp.GetType().GetField("buyButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(skillComp, btnGO.GetComponent<Button>());

            UpgradesWindow windowComp = windowGO.GetComponent<UpgradesWindow>();
            windowComp.GetType().GetField("scrollContent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(windowComp, contentRect);
            windowComp.GetType().GetField("skillPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(windowComp, skillComp);
            
            Selection.activeGameObject = windowGO;
            Debug.Log("STABLE ПОЛНОЕ ОБНОВЛЕНИЕ: Окно готово и оптимизировано.");
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, Vector2 pos, int size, Color color, FontStyles style)
        {
            GameObject textGO = new GameObject(name, typeof(TextMeshProUGUI));
            textGO.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = textGO.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            return tmp;
        }
    }
}
