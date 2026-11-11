using System.Collections.Generic;
using CursedCommerce.Combat;
using CursedCommerce.Core;
using UnityEngine;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Le revolver du vendeur, vu à la première personne en vue vendeur : posé sur le comptoir, il tire
    /// (images de tir jouées une fois) et s'ouvre pendant le rechargement. Les images sont réglables ici.
    /// Le vendeur en vue boutique sursaute quand il est blessé et lève son arme quand il tire.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class RevolverView : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private Gun gun;

        [Tooltip("Animations du vendeur en vue boutique (facultatif) : sursaut et tir y sont joués.")]
        [SerializeField] private CharacterAnimator sellerAnimator;

        [Header("Images du revolver")]
        [Tooltip("Revolver au repos (1 ou 2 images, en boucle lente).")]
        [SerializeField] private List<Sprite> idleFrames = new List<Sprite>();

        [Tooltip("Coup de feu (joué une fois) : flamme, recul, retour.")]
        [SerializeField] private List<Sprite> fireFrames = new List<Sprite>();

        [Tooltip("Pendant le rechargement (barillet ouvert).")]
        [SerializeField] private Sprite reloadSprite;

        [Range(1f, 30f)] [SerializeField] private float fireFps = 14f;
        [Range(0.2f, 6f)] [SerializeField] private float idleFps = 1.5f;

        private SpriteRenderer spriteRenderer;
        private float fireTime = -1f;
        private float idleTime;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            if (gun != null) gun.Fired += OnFired;
            if (game != null) game.Hurted += () => { if (sellerAnimator != null) sellerAnimator.PlayHurt(); };
        }

        private void OnFired()
        {
            fireTime = 0f;
            if (sellerAnimator != null) sellerAnimator.PlayShoot();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (fireTime >= 0f && fireFrames.Count > 0)
            {
                fireTime += dt;
                int index = Mathf.FloorToInt(fireTime * fireFps);
                if (index < fireFrames.Count)
                {
                    spriteRenderer.sprite = fireFrames[index];
                    return;
                }
                fireTime = -1f;
            }
            if (gun != null && gun.IsReloading && reloadSprite != null)
            {
                spriteRenderer.sprite = reloadSprite;
                return;
            }
            if (idleFrames.Count == 0) return;
            idleTime += dt;
            spriteRenderer.sprite = idleFrames[Mathf.FloorToInt(idleTime * idleFps) % idleFrames.Count];
        }
    }
}
