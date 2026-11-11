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

        [Tooltip("Ombre projetée sur le mur derrière le client (entités), opacité réglée par le comptoir.")]
        [SerializeField] private SpriteRenderer wallShadow;

        [Tooltip("Icône de l'objet dans la fiche de la colonne de commandes (interface), en grand.")]
        [SerializeField] private UnityEngine.UI.Image itemCardIcon;

        [Tooltip("Apparences (GameConfig) : pour trouver le calque « yeux fermés » du buste affiché.")]
        [SerializeField] private Config.GameConfig config;

        [Tooltip("Temps entre deux clignements des yeux (secondes, min–max) et durée d'un clignement.")]
        [SerializeField] private Vector2 blinkInterval = new Vector2(2.5f, 5.5f);
        [SerializeField] private float blinkSeconds = 0.13f;

        private SpriteRenderer eyelids;
        private float blinkTimer;
        private float blinkLeft;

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
            if (itemCardIcon != null)
            {
                itemCardIcon.sprite = itemIcon;
                itemCardIcon.enabled = itemIcon != null;
            }
            SetupBlink(portrait);

            int count = tells?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                if (i >= tellOverlays.Count) tellOverlays.Add(CreateTellOverlay(i));
                tellOverlays[i].Show(tells[i], tellsAlwaysBlink);
            }
            for (int i = count; i < tellOverlays.Count; i++) tellOverlays[i].Show(null);
            HideExamine();
        }

        /// <summary>Prépare le clignement des yeux du buste affiché (calque de son apparence).</summary>
        private Sprite blinkPortrait;

        private void SetupBlink(Sprite portrait)
        {
            if (eyelids != null && portrait == blinkPortrait) return; // même client : le clignement continue
            blinkPortrait = portrait;
            Sprite lids = null;
            if (config != null && portrait != null)
            {
                foreach (Visuals.CharacterLook look in config.characterLooks)
                {
                    if (look != null && look.portrait == portrait) { lids = look.blinkSprite; break; }
                }
            }
            if (eyelids == null)
            {
                var go = new GameObject("Eyelids");
                go.transform.SetParent(bust.transform, false);
                eyelids = go.AddComponent<SpriteRenderer>();
                eyelids.sortingOrder = bust.sortingOrder + 1;
            }
            eyelids.sprite = lids;
            eyelids.enabled = false;
            blinkLeft = 0f;
            blinkTimer = Random.Range(blinkInterval.x, blinkInterval.y);
        }

        private void Update()
        {
            if (eyelids == null || eyelids.sprite == null || !bust.gameObject.activeInHierarchy) return;
            if (blinkLeft > 0f)
            {
                blinkLeft -= Time.deltaTime;
                if (blinkLeft <= 0f) eyelids.enabled = false;
                return;
            }
            blinkTimer -= Time.deltaTime;
            if (blinkTimer > 0f) return;
            eyelids.enabled = true;
            eyelids.color = bust.color; // suit la transparence (fantôme)
            blinkLeft = blinkSeconds;
            // parfois un double clignement
            blinkTimer = Random.value < 0.2f ? blinkSeconds * 2.5f : Random.Range(blinkInterval.x, blinkInterval.y);
        }

        private TellBlinker CreateTellOverlay(int index)
        {
            var go = new GameObject($"TellOverlay_{index}");
            go.transform.SetParent(bust.transform, false);
            var overlay = go.AddComponent<SpriteRenderer>();
            overlay.sortingOrder = bust.sortingOrder + 2 + index; // au-dessus des paupières : un mimic ne ferme pas ses yeux jaunes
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
                overlays[i].color = Color.white;
                // Les indices sont dessinés sur l'icône 32×32 : on les agrandit pour une image d'examen dédiée (128×128).
                float overlayScale = isDedicatedExamineSprite ? iconExamineScale : 1f;
                overlays[i].transform.localScale = new Vector3(overlayScale, overlayScale, 1f);
            }
            for (int i = clueOverlays.Count; i < overlays.Count; i++) overlays[i].gameObject.SetActive(false);
        }

        /// <summary>Nombre d'indices de visage visibles (les suivants restent cachés pour l'instant).</summary>
        public void SetVisibleTellCount(int count)
        {
            for (int i = 0; i < tellOverlays.Count; i++)
            {
                bool visible = i < count;
                if (tellOverlays[i].gameObject.activeSelf != visible) tellOverlays[i].gameObject.SetActive(visible);
            }
        }

        /// <summary>Opacité du buste (fantôme translucide).</summary>
        public void SetBustAlpha(float alpha)
        {
            Color color = bust.color;
            if (Mathf.Approximately(color.a, alpha)) return;
            color.a = alpha;
            bust.color = color;
        }

        /// <summary>Ombre sur le mur : sprite (null = aucune) et opacité.</summary>
        public void SetWallShadow(Sprite sprite, float alpha)
        {
            if (wallShadow == null) return;
            wallShadow.sprite = sprite;
            wallShadow.gameObject.SetActive(sprite != null && alpha > 0.01f);
            wallShadow.color = new Color(1f, 1f, 1f, alpha);
        }

        /// <summary>Zone occupée par l'objet examiné (monde), pour la fouille.</summary>
        public Bounds ExaminedBounds => examinedItem.bounds;

        /// <summary>Opacité d'un calque d'indice (0 = caché, 1 = visible) — fouille progressive.</summary>
        public void SetOverlayAlpha(int index, float alpha)
        {
            if (index < 0 || index >= overlays.Count) return;
            Color color = overlays[index].color;
            color.a = alpha;
            overlays[index].color = color;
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
