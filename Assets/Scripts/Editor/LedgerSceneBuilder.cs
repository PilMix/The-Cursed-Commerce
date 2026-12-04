using System.Linq;
using CursedCommerce.Interface;
using CursedCommerce.Views;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CursedCommerce.EditorTools
{
    /// <summary>Monte le registre (livre) et la feuille du comptoir dans la scène Game. Utilisé par Claude via MCP.</summary>
    public static class LedgerSceneBuilder
    {
        private static readonly Color Ink = new Color(0.24f, 0.15f, 0.1f);
        private static readonly Color Red = new Color(0.5f, 0.12f, 0.1f);
        private static readonly Color Faded = new Color(0.45f, 0.32f, 0.22f);

        public static string Build()
        {
            var oldPanel = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(m => m != null && m.GetType().Name == "JournalPanel");
            var existing = Object.FindObjectsByType<LedgerBook>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
            Transform uiCanvas;
            int sibling;
            Object game, input;
            if (oldPanel != null)
            {
                var oldSo = new SerializedObject(oldPanel);
                game = oldSo.FindProperty("game").objectReferenceValue;
                input = oldSo.FindProperty("input").objectReferenceValue;
                uiCanvas = oldPanel.transform.parent;
                sibling = oldPanel.transform.GetSiblingIndex();
                Undo.DestroyObjectImmediate(oldPanel.gameObject);
            }
            else if (existing != null)
            {
                var oldSo = new SerializedObject(existing);
                game = oldSo.FindProperty("game").objectReferenceValue;
                input = oldSo.FindProperty("input").objectReferenceValue;
                uiCanvas = existing.transform.parent;
                sibling = existing.transform.GetSiblingIndex();
                Undo.DestroyObjectImmediate(existing.gameObject);
            }
            else return "ni carnet ni registre trouvé";

            var bookSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Ledger/book.png");
            var tabSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Ledger/tab.png");
            var buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Shop/button.png");

            var ledger = new GameObject("Ledger", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(ledger, "Registre");
            ledger.transform.SetParent(uiCanvas, false);
            ledger.transform.SetSiblingIndex(sibling);
            Stretch((RectTransform)ledger.transform);
            var book = ledger.AddComponent<LedgerBook>();

            var root = new GameObject("Root", typeof(RectTransform), typeof(Image));
            root.transform.SetParent(ledger.transform, false);
            Stretch((RectTransform)root.transform);
            root.GetComponent<Image>().color = new Color(0.02f, 0.01f, 0.02f, 0.88f);

            Vector2 center = new Vector2(0f, -6f);
            var tabs = new Button[5];
            var tabLabels = new TMP_Text[5];
            for (int i = 0; i < 5; i++)
            {
                TextMeshProUGUI label;
                tabs[i] = MakeButton(root.transform, "Tab" + i, center + new Vector2(-44f + i * 55f, 166f), new Vector2(53f, 22f),
                    new Color(0.36f, 0.25f, 0.18f), tabSprite, out label);
                ((RectTransform)label.transform).offsetMin = new Vector2(2f, 8f);
                tabLabels[i] = label;
            }

            var bookImage = Rect(root.transform, "Book", center, new Vector2(528f, 320f)).gameObject.AddComponent<Image>();
            bookImage.sprite = bookSprite;

            var title = MakeText(root.transform, "Title", 16f, TextAlignmentOptions.Left, new Color(0.93f, 0.85f, 0.65f));
            Place(title, center + new Vector2(-170f, 170f), new Vector2(190f, 18f));

            TextMeshProUGUI closeLabel;
            var close = MakeButton(root.transform, "Close", center + new Vector2(235f, 171f), new Vector2(58f, 18f),
                new Color(0.45f, 0.2f, 0.18f), buttonSprite, out closeLabel);

            var so = new SerializedObject(book);
            MakePage(bookImage.transform, "LeftPage", -125f, so.FindProperty("leftPage"));
            MakePage(bookImage.transform, "RightPage", 125f, so.FindProperty("rightPage"));
            TextMeshProUGUI ignored;
            var previous = MakeButton(bookImage.transform, "Previous", new Vector2(-222f, -132f), new Vector2(26f, 16f),
                new Color(0.45f, 0.3f, 0.2f), buttonSprite, out ignored);
            ignored.text = "<";
            var next = MakeButton(bookImage.transform, "Next", new Vector2(222f, -132f), new Vector2(26f, 16f),
                new Color(0.45f, 0.3f, 0.2f), buttonSprite, out ignored);
            ignored.text = ">";

            so.FindProperty("game").objectReferenceValue = game;
            so.FindProperty("input").objectReferenceValue = input;
            so.FindProperty("root").objectReferenceValue = root;
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("previousButton").objectReferenceValue = previous;
            so.FindProperty("nextButton").objectReferenceValue = next;
            so.FindProperty("closeButton").objectReferenceValue = close;
            so.FindProperty("closeLabel").objectReferenceValue = closeLabel;
            var tabButtons = so.FindProperty("tabButtons");
            var tabTexts = so.FindProperty("tabLabels");
            tabButtons.arraySize = 5;
            tabTexts.arraySize = 5;
            for (int i = 0; i < 5; i++)
            {
                tabButtons.GetArrayElementAtIndex(i).objectReferenceValue = tabs[i];
                tabTexts.GetArrayElementAtIndex(i).objectReferenceValue = tabLabels[i];
            }
            so.ApplyModifiedProperties();
            root.SetActive(false);

            string sheet = BuildSheet(game, input, book);
            EditorSceneManager.MarkSceneDirty(ledger.scene);
            EditorSceneManager.SaveScene(ledger.scene);
            return "ok " + sheet;
        }

        private static string BuildSheet(Object game, Object input, LedgerBook book)
        {
            var old = Object.FindObjectsByType<LedgerProp>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var o in old) Undo.DestroyObjectImmediate(o.gameObject);

            GameObject counter = GameObject.Find("Counter");
            var counterRenderer = counter.GetComponent<SpriteRenderer>();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Props/ledger_sheet.png");
            var sheet = new GameObject("LedgerSheet", typeof(SpriteRenderer));
            Undo.RegisterCreatedObjectUndo(sheet, "Feuille du registre");
            sheet.transform.SetParent(counter.transform.parent, false);
            var renderer = sheet.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = counterRenderer.sharedMaterial;
            renderer.sortingLayerID = counterRenderer.sortingLayerID;
            renderer.sortingOrder = counterRenderer.sortingOrder + 1;
            // La feuille recouvre exactement celle dessinée sur le comptoir (pixel (6, 58) du comptoir, pivot en bas au centre).
            Vector2 counterPivot = counterRenderer.sprite.pivot;
            float x = 6f - counterPivot.x + sprite.pivot.x;
            float y = 58f - counterPivot.y + sprite.pivot.y;
            sheet.transform.position = counter.transform.position + new Vector3(x / 16f, y / 16f, 0f);
            sheet.AddComponent<BoxCollider2D>();
            var prop = sheet.AddComponent<LedgerProp>();
            var so = new SerializedObject(prop);
            so.FindProperty("game").objectReferenceValue = game;
            so.FindProperty("input").objectReferenceValue = input;
            so.FindProperty("viewManager").objectReferenceValue = Object.FindAnyObjectByType<ViewManager>();
            so.FindProperty("book").objectReferenceValue = book;
            so.FindProperty("viewCamera").objectReferenceValue = Camera.main;
            so.ApplyModifiedProperties();
            return "feuille " + sheet.transform.position + " pivot " + sprite.pivot;
        }

        private static void MakePage(Transform book, string name, float x, SerializedProperty view)
        {
            var page = Rect(book, name, new Vector2(x, 6f), new Vector2(222f, 258f));
            var layout = page.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 3f;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            var title = MakeText(page, "Title", 18f, TextAlignmentOptions.Center, Red);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 18f;
            var subtitle = MakeText(page, "Subtitle", 12.5f, TextAlignmentOptions.Center, Faded);
            subtitle.fontStyle = FontStyles.Italic;
            subtitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 12f;

            var imageObject = new GameObject("Image", typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(page, false);
            var image = imageObject.GetComponent<Image>();
            image.preserveAspect = true;
            image.raycastTarget = false;
            imageObject.AddComponent<LayoutElement>().preferredHeight = 92f;

            var body = MakeText(page, "Body", 13f, TextAlignmentOptions.TopLeft, Ink);
            body.enableAutoSizing = true;
            body.fontSizeMin = 9f;
            body.fontSizeMax = 13f;
            var bodyLayout = body.gameObject.AddComponent<LayoutElement>();
            bodyLayout.flexibleHeight = 1f;
            bodyLayout.minHeight = 40f;

            var number = MakeText(book, name + "Number", 12f, TextAlignmentOptions.Center, Faded);
            Place(number, new Vector2(x, -133f), new Vector2(60f, 14f));

            view.FindPropertyRelative("title").objectReferenceValue = title;
            view.FindPropertyRelative("subtitle").objectReferenceValue = subtitle;
            view.FindPropertyRelative("image").objectReferenceValue = image;
            view.FindPropertyRelative("body").objectReferenceValue = body;
            view.FindPropertyRelative("number").objectReferenceValue = number;
        }

        private static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private static void Place(TMP_Text text, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)text.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static TextMeshProUGUI MakeText(Transform parent, string name, float size, TextAlignmentOptions alignment, Color color)
        {
            var text = UiBuilder.Text(parent, name, string.Empty, size, alignment);
            text.fontSize = size;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        private static Button MakeButton(Transform parent, string name, Vector2 position, Vector2 size, Color tint, Sprite sprite,
            out TextMeshProUGUI label)
        {
            var rect = Rect(parent, name, position, size);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 6.25f;
            image.color = tint;
            var button = rect.gameObject.AddComponent<Button>();
            label = MakeText(rect, "Label", 12.5f, TextAlignmentOptions.Center, new Color(0.96f, 0.92f, 0.84f));
            var labelRect = (RectTransform)label.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(2f, 0f);
            labelRect.offsetMax = new Vector2(-2f, 1f);
            return button;
        }
    }
}
