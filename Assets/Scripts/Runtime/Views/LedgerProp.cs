using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Interface;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CursedCommerce.Views
{
    /// <summary>
    /// Feuille du registre posée sur le comptoir (vue boutique) : elle s'éclaire au survol de la souris, affiche une
    /// infobulle, et ouvre le registre au clic.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
    public class LedgerProp : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private GameInput input;
        [SerializeField] private ViewManager viewManager;
        [SerializeField] private LedgerBook book;
        [SerializeField] private Camera viewCamera;

        [Tooltip("Teinte de la feuille au survol.")]
        [SerializeField] private Color hoverColor = new Color(1f, 0.95f, 0.6f);

        private SpriteRenderer spriteRenderer;
        private Collider2D area;
        private bool hovered;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            area = GetComponent<Collider2D>();
            if (viewCamera == null) viewCamera = Camera.main;
        }

        private void Update()
        {
            bool usable = !game.IsRunEnded && !game.InCombat && Time.timeScale > 0f && !book.IsOpen
                          && viewManager.CurrentView == ViewId.Shop;
            bool over = false;
            if (usable && viewCamera != null)
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                Vector3 world = viewCamera.ScreenToWorldPoint(input.PointerScreenPosition);
                over = !overUi && area.OverlapPoint(world);
            }
            if (over != hovered)
            {
                hovered = over;
                spriteRenderer.color = over ? hoverColor : Color.white;
                if (over) TooltipView.Show(game.Config.texts.ledgerTooltip);
                else TooltipView.Hide();
            }
            if (over && input.FirePressedThisFrame)
            {
                hovered = false;
                spriteRenderer.color = Color.white;
                book.Open();
            }
        }
    }
}
