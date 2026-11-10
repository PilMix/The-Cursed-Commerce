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

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        /// <summary>Affiche cet indice (null = rien).</summary>
        public void Show(TellDefinition newTell)
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            tell = newTell;
            gameObject.SetActive(tell != null);
            if (tell == null) return;
            spriteRenderer.sprite = tell.overlay;
            visible = !tell.blinks;
            spriteRenderer.enabled = visible;
            timer = tell.blinks ? Random.Range(tell.hiddenSeconds.x, tell.hiddenSeconds.y) * 0.5f : 0f;
        }

        private void Update()
        {
            if (tell == null || !tell.blinks) return;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            visible = !visible;
            spriteRenderer.enabled = visible;
            timer = visible ? tell.visibleSeconds : Random.Range(tell.hiddenSeconds.x, tell.hiddenSeconds.y);
        }
    }
}
