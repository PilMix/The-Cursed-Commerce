using System;
using System.Collections.Generic;
using CursedCommerce.Controls;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Views
{
    /// <summary>
    /// Mini-jeu de fouille en mode EXAMINER : pendant un temps limité, l'outil (loupe, lampe UV) suit la souris
    /// sur l'objet agrandi. Un indice caché n'apparaît que s'il reste un moment sous l'outil ; il est alors trouvé
    /// pour de bon (pour ce client). L'horloge de la boutique continue pendant la fouille.
    /// </summary>
    public class ExamineSearch : MonoBehaviour
    {
        [SerializeField] private CounterViewPresenter presenter;
        [SerializeField] private GameInput input;
        [SerializeField] private Camera viewCamera;

        [Tooltip("Image de l'outil qui suit la souris (cercle de loupe, halo de lampe).")]
        [SerializeField] private SpriteRenderer lens;

        private readonly List<ClueDefinition> clues = new List<ClueDefinition>();
        private readonly List<float> progress = new List<float>();
        private HashSet<ClueDefinition> found;
        private ExaminationToolDefinition tool;
        private Action<ClueDefinition> onFound;
        private Action onFinished;
        private float timeLeft;

        public bool IsSearching => tool != null;

        /// <summary>Secondes restantes de la fouille en cours.</summary>
        public float TimeLeft => timeLeft;

        private void Awake()
        {
            if (lens != null) lens.gameObject.SetActive(false);
        }

        /// <summary>
        /// Lance une fouille avec <paramref name="searchTool"/> sur les indices donnés (dans l'ordre des calques affichés).
        /// <paramref name="alreadyFound"/> est complété au fur et à mesure.
        /// </summary>
        public void Begin(ExaminationToolDefinition searchTool, IReadOnlyList<ClueDefinition> hiddenClues,
            HashSet<ClueDefinition> alreadyFound, Action<ClueDefinition> clueFound, Action finished)
        {
            Stop();
            tool = searchTool;
            found = alreadyFound;
            onFound = clueFound;
            onFinished = finished;
            timeLeft = searchTool.searchSeconds;
            clues.Clear();
            progress.Clear();
            clues.AddRange(hiddenClues);
            for (int i = 0; i < clues.Count; i++) progress.Add(found.Contains(clues[i]) ? 1f : 0f);
            if (lens != null)
            {
                lens.sprite = searchTool.lensSprite;
                lens.color = searchTool.lensColor;
                float diameter = searchTool.lensRadius * 2f;
                Vector2 spriteSize = lens.sprite != null ? (Vector2)lens.sprite.bounds.size : Vector2.one;
                lens.transform.localScale = new Vector3(diameter / Mathf.Max(0.01f, spriteSize.x), diameter / Mathf.Max(0.01f, spriteSize.y), 1f);
                lens.gameObject.SetActive(true);
            }
        }

        /// <summary>Arrête la fouille sans appeler la fin (changement de client, de mode…).</summary>
        public void Stop()
        {
            tool = null;
            if (lens != null) lens.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (tool == null) return;
            if (Time.timeScale <= 0f) return;
            float dt = Time.deltaTime;
            timeLeft -= dt;

            Vector3 pointer = viewCamera.ScreenToWorldPoint(input.PointerScreenPosition);
            pointer.z = 0f;
            if (lens != null) lens.transform.position = new Vector3(pointer.x, pointer.y, lens.transform.position.z);

            Bounds area = presenter.ExaminedBounds;
            for (int i = 0; i < clues.Count; i++)
            {
                ClueDefinition clue = clues[i];
                if (found.Contains(clue)) continue;
                Vector2 spot = new Vector2(area.min.x + clue.hotspot.x * area.size.x, area.min.y + clue.hotspot.y * area.size.y);
                float reach = tool.lensRadius + clue.hotspotRadius * area.size.x;
                bool under = ((Vector2)pointer - spot).sqrMagnitude <= reach * reach;
                // Sous l'outil, l'indice apparaît peu à peu ; il s'efface si on s'éloigne trop tôt.
                progress[i] = Mathf.Clamp01(progress[i] + (under ? dt : -dt * 2f) / Mathf.Max(0.05f, tool.findHoldSeconds));
                presenter.SetOverlayAlpha(i, progress[i]);
                if (progress[i] >= 1f)
                {
                    found.Add(clue);
                    onFound?.Invoke(clue);
                }
            }

            if (timeLeft <= 0f)
            {
                for (int i = 0; i < clues.Count; i++) presenter.SetOverlayAlpha(i, found.Contains(clues[i]) ? 1f : 0f);
                Action finished = onFinished;
                Stop();
                finished?.Invoke();
            }
        }
    }
}
