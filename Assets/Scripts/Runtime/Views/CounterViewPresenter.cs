using System.Collections.Generic;
using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Views
{
    /// <summary>
    /// Partie « monde » de la vue vendeur : buste du client, objet posé sur le comptoir,
    /// objet agrandi en mode EXAMINER avec ses calques d'indices.
    /// </summary>
    public class CounterViewPresenter : MonoBehaviour
    {
        [Header("Rendus de la vue vendeur")]
        [Tooltip("Buste du client (128×128).")]
        [SerializeField] private SpriteRenderer bust;

        [Tooltip("Petit objet posé sur le comptoir pendant la discussion.")]
        [SerializeField] private SpriteRenderer deskItem;

        [Tooltip("Objet agrandi en mode EXAMINER.")]
        [SerializeField] private SpriteRenderer examinedItem;

        [Header("Réglages")]
        [Tooltip("Agrandissement de l'objet en mode EXAMINER quand il n'a pas d'image d'examen dédiée " +
                 "(entier pour rester pixel-perfect : 4 → une icône 32×32 devient 128×128).")]
        [Range(1, 8)] [SerializeField] private int iconExamineScale = 4;

        private readonly List<SpriteRenderer> overlays = new List<SpriteRenderer>();
        private readonly List<TellBlinker> tellOverlays = new List<TellBlinker>();

        /// <summary>Affiche le client (buste + indices de visage) et l'objet sur le comptoir. Null = personne.</summary>
        public void ShowCustomer(Sprite portrait, Sprite itemIcon, IReadOnlyList<TellDefinition> tells = null, bool tellsAlwaysBlink = false)
        {
            bust.sprite = portrait;
            bust.gameObject.SetActive(portrait != null);
            deskItem.sprite = itemIcon;
            deskItem.gameObject.SetActive(itemIcon != null);

            int count = tells?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                if (i >= tellOverlays.Count) tellOverlays.Add(CreateTellOverlay(i));
                tellOverlays[i].Show(tells[i], tellsAlwaysBlink);
            }
            for (int i = count; i < tellOverlays.Count; i++) tellOverlays[i].Show(null);
            HideExamine();
        }

        private TellBlinker CreateTellOverlay(int index)
        {
            var go = new GameObject($"TellOverlay_{index}");
            go.transform.SetParent(bust.transform, false);
            var overlay = go.AddComponent<SpriteRenderer>();
            overlay.sortingOrder = bust.sortingOrder + 1 + index;
            return go.AddComponent<TellBlinker>();
        }

        /// <summary>Affiche l'objet agrandi, teinté selon l'outil, avec les calques d'indices révélés.</summary>
        public void ShowExamine(Sprite sprite, bool isDedicatedExamineSprite, Color tint, IReadOnlyList<Sprite> clueOverlays)
        {
            bust.gameObject.SetActive(false);
            examinedItem.gameObject.SetActive(sprite != null);
            examinedItem.sprite = sprite;
            examinedItem.color = tint;
            int scale = isDedicatedExamineSprite ? 1 : iconExamineScale;
            examinedItem.transform.localScale = new Vector3(scale, scale, 1f);

            for (int i = 0; i < clueOverlays.Count; i++)
            {
                if (i >= overlays.Count) overlays.Add(CreateOverlay(i));
                overlays[i].sprite = clueOverlays[i];
                overlays[i].gameObject.SetActive(clueOverlays[i] != null);
                // Les indices sont dessinés sur l'icône 32×32 : on les agrandit pour une image d'examen dédiée (128×128).
                float overlayScale = isDedicatedExamineSprite ? iconExamineScale : 1f;
                overlays[i].transform.localScale = new Vector3(overlayScale, overlayScale, 1f);
            }
            for (int i = clueOverlays.Count; i < overlays.Count; i++) overlays[i].gameObject.SetActive(false);
        }

        /// <summary>Repasse en mode discussion (buste visible).</summary>
        public void HideExamine()
        {
            examinedItem.gameObject.SetActive(false);
            if (bust.sprite != null) bust.gameObject.SetActive(true);
        }

        private SpriteRenderer CreateOverlay(int index)
        {
            var go = new GameObject($"ClueOverlay_{index}");
            go.transform.SetParent(examinedItem.transform, false);
            var overlay = go.AddComponent<SpriteRenderer>();
            overlay.sortingOrder = examinedItem.sortingOrder + 1 + index;
            return overlay;
        }
    }
}
