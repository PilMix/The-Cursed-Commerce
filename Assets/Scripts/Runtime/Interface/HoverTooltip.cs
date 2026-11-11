using UnityEngine;
using UnityEngine.EventSystems;

namespace CursedCommerce.Interface
{
    /// <summary>
    /// Infobulle : quand la souris passe sur cet élément d'interface, son texte s'affiche dans la bulle commune
    /// (<see cref="TooltipView"/>). Le texte peut être changé par le code (ex. outil verrouillé, icônes du HUD).
    /// </summary>
    public class HoverTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("Texte affiché au survol (vide = pas d'infobulle).")]
        [TextArea(1, 4)] public string text = "";

        private bool hovered;

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            if (!string.IsNullOrEmpty(text)) TooltipView.Show(text);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            TooltipView.Hide();
        }

        private void OnDisable()
        {
            if (hovered) TooltipView.Hide();
            hovered = false;
        }
    }
}
