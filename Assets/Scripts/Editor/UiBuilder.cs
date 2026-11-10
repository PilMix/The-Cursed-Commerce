using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CursedCommerce.EditorTools
{
    /// <summary>
    /// Petites fonctions de construction d'interface (uGUI + TextMeshPro) utilisées par Claude via MCP
    /// pour monter les écrans dans les scènes. Une fois créés, les écrans se modifient normalement dans l'éditeur.
    /// </summary>
    public static class UiBuilder
    {
        /// <summary>Résolution de référence de l'interface (identique au rendu pixel-perfect).</summary>
        public static readonly Vector2 ReferenceResolution = new Vector2(640, 360);

        public static readonly Color PanelColor = new Color(0.08f, 0.06f, 0.1f, 0.92f);
        public static readonly Color ButtonColor = new Color(0.32f, 0.24f, 0.18f, 1f);
        public static readonly Color TextColor = new Color(0.95f, 0.92f, 0.85f, 1f);

        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = true;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        /// <summary>Rectangle positionné par ancres (0-1) et marges en pixels de référence.</summary>
        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return rect;
        }

        /// <summary>Panneau coloré centré de taille fixe.</summary>
        public static RectTransform CenteredPanel(Transform parent, string name, Vector2 size, Color color)
        {
            RectTransform rect = Rect(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), -size / 2f, size / 2f);
            rect.gameObject.AddComponent<Image>().color = color;
            return rect;
        }

        /// <summary>Panneau coloré qui remplit son parent.</summary>
        public static RectTransform FullPanel(Transform parent, string name, Color color)
        {
            RectTransform rect = Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            rect.gameObject.AddComponent<Image>().color = color;
            return rect;
        }

        public static VerticalLayoutGroup VerticalLayout(GameObject go, float spacing, int padding)
        {
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(padding, padding, padding, padding);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return layout;
        }

        public static HorizontalLayoutGroup HorizontalLayout(GameObject go, float spacing, int padding)
        {
            var layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(padding, padding, 2, 2);
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
            // Une rangée ne doit pas s'étirer en hauteur dans une colonne (sinon elle mange toute la place).
            var element = go.GetComponent<LayoutElement>();
            if (element == null) element = go.AddComponent<LayoutElement>();
            element.flexibleHeight = 0f;
            return layout;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float fontSize, TextAlignmentOptions alignment, float preferredHeight = -1f)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = TextColor;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            if (preferredHeight > 0f)
            {
                go.AddComponent<LayoutElement>().preferredHeight = preferredHeight;
            }
            return tmp;
        }

        public static Button Button(Transform parent, string name, string label, float height, out TextMeshProUGUI labelText)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = ButtonColor;
            go.AddComponent<LayoutElement>().preferredHeight = height;
            labelText = Text(go.transform, "Label", label, 11f, TextAlignmentOptions.Center);
            var labelRect = (RectTransform)labelText.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(4, 0);
            labelRect.offsetMax = new Vector2(-4, 0);
            return go.GetComponent<Button>();
        }
    }
}
