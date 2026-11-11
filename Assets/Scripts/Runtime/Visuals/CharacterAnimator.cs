using System;
using System.Collections.Generic;
using UnityEngine;

namespace CursedCommerce.Visuals
{
    /// <summary>
    /// Joue les animations d'un personnage (attente, marche, mort) en changeant le sprite de son SpriteRenderer.
    /// Sans jeu d'animations, il ne fait rien (le sprite fixe reste affiché).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CharacterAnimator : MonoBehaviour
    {
        [Tooltip("Jeu d'animations (facultatif : un client le reçoit de son type).")]
        [SerializeField] private CharacterAnimationSet animations;

        private SpriteRenderer spriteRenderer;
        private float time;
        private bool dying;
        private bool deathDone;
        private Action onDeathDone;
        private List<Sprite> reaction;
        private float reactionTime;

        /// <summary>Sursaut (images de blessure jouées une fois).</summary>
        public void PlayHurt() => PlayReaction(animations != null ? animations.hurtFrames : null);

        /// <summary>Tir (images de tir jouées une fois).</summary>
        public void PlayShoot() => PlayReaction(animations != null ? animations.shootFrames : null);

        private void PlayReaction(List<Sprite> frames)
        {
            if (frames == null || frames.Count == 0 || dying) return;
            reaction = frames;
            reactionTime = 0f;
        }

        /// <summary>Jeu d'animations joué (null = sprite fixe).</summary>
        public CharacterAnimationSet Animations
        {
            get => animations;
            set
            {
                animations = value;
                time = 0f;
            }
        }

        /// <summary>
        /// Corps assorti au buste (attente, marche, et mort si <see cref="BodyDeath"/>) ; null = celui de
        /// <see cref="Animations"/>. Les réactions et, sinon, la mort viennent de <see cref="Animations"/>.
        /// </summary>
        public CharacterAnimationSet Body { get; set; }

        /// <summary>La mort se joue avec le corps assorti (faux pour un zombie : il meurt en zombie).</summary>
        public bool BodyDeath { get; set; } = true;

        private CharacterAnimationSet Moves => Body != null ? Body : animations;
        private CharacterAnimationSet DeathSet => BodyDeath && Body != null && Body.deathFrames.Count > 0 ? Body : animations;

        /// <summary>Le personnage se déplace (marche) ou non (attente).</summary>
        public bool Moving { get; set; }

        /// <summary>Animations suspendues : le sprite est imposé par ailleurs (ex. client qui fixe le vendeur).</summary>
        public bool Frozen { get; set; }

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            time = UnityEngine.Random.value * 2f; // les clients ne respirent pas tous en même temps
        }

        /// <summary>
        /// Joue la mort une fois, laisse le corps au sol, puis appelle <paramref name="finished"/>
        /// (immédiatement s'il n'y a pas d'images de mort).
        /// </summary>
        public void PlayDeath(Action finished)
        {
            if (animations == null || DeathSet.deathFrames.Count == 0)
            {
                finished?.Invoke();
                return;
            }
            dying = true;
            deathDone = false;
            time = 0f;
            onDeathDone = finished;
        }

        private void Update()
        {
            if (animations == null) return;
            time += Time.deltaTime;

            if (dying)
            {
                CharacterAnimationSet set = DeathSet;
                List<Sprite> death = set.deathFrames;
                float playSeconds = death.Count / set.deathFps;
                int index = Mathf.Min(death.Count - 1, Mathf.FloorToInt(time * set.deathFps));
                Show(death[index]);
                if (!deathDone && time >= playSeconds + set.corpseSeconds)
                {
                    deathDone = true;
                    Action callback = onDeathDone;
                    onDeathDone = null;
                    callback?.Invoke();
                }
                return;
            }

            if (reaction != null)
            {
                reactionTime += Time.deltaTime;
                int frame = Mathf.FloorToInt(reactionTime * animations.reactionFps);
                if (frame < reaction.Count)
                {
                    Show(reaction[frame]);
                    return;
                }
                reaction = null;
            }

            if (Frozen) return;
            CharacterAnimationSet moves = Moves;
            bool walk = Moving && moves.walkFrames.Count > 0;
            List<Sprite> frames = walk ? moves.walkFrames : moves.idleFrames;
            if (frames.Count == 0) return;
            float fps = walk ? moves.walkFps : moves.idleFps;
            Show(frames[Mathf.FloorToInt(time * fps) % frames.Count]);
        }

        private void Show(Sprite sprite)
        {
            if (sprite != null && spriteRenderer.sprite != sprite) spriteRenderer.sprite = sprite;
        }
    }
}
