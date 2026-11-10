using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Views
{
    /// <summary>Affiche un indice de visage sur le buste, en continu ou par intermittence selon sa définition.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class TellBlinker : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private TellDefinition tell;
        private float timer;
        private bool visible;
        private bool blinks;

        // Rythme imposé aux indices qui ne clignotent pas d'habitude, quand le client « cache mieux son jeu ».
        private const float ForcedVisibleSeconds = 0.4f;
        private static readonly Vector2 ForcedHiddenSeconds = new Vector2(1.5f, 3f);

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Affiche cet indice (null = rien). <paramref name="forceBlink"/> : intermittent même s'il ne l'est pas d'habitude.</summary>
        public void Show(TellDefinition newTell, bool forceBlink = false)
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            tell = newTell;
            gameObject.SetActive(tell != null);
            if (tell == null) return;
            spriteRenderer.sprite = tell.overlay;
            blinks = tell.blinks || forceBlink;
            visible = !blinks;
            spriteRenderer.enabled = visible;
            timer = blinks ? HiddenDuration() * 0.5f : 0f;
        }

        private float VisibleDuration() => tell.blinks ? tell.visibleSeconds : ForcedVisibleSeconds;

        private float HiddenDuration()
        {
            Vector2 range = tell.blinks ? tell.hiddenSeconds : ForcedHiddenSeconds;
            return Random.Range(range.x, range.y);
        }

        private void Update()
        {
            if (tell == null || !blinks) return;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            visible = !visible;
            spriteRenderer.enabled = visible;
            timer = visible ? VisibleDuration() : HiddenDuration();
        }
    }
}
