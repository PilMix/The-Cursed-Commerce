using System;
using CursedCommerce.Config;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using CursedCommerce.Interface;
using CursedCommerce.Views;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace CursedCommerce.Combat
{
    /// <summary>
    /// Combat en QTE quand une entité attaque : une suite de cibles à cliquer, de plus en plus rapides et petites.
    /// Tout réussir = la créature est abattue (prime). Chaque échec = une part des dégâts de l'attaque.
    /// Pendant le combat, le temps de la boutique est suspendu.
    /// </summary>
    public class CombatController : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private CustomerManager customers;
        [SerializeField] private ViewManager viewManager;
        [SerializeField] private QtePanel panel;

        private enum Step { Idle, Prompt, Pause, Result }

        private Step step = Step.Idle;
        private QteSequence sequence;
        private Customer target;
        private DamageSource source;
        private bool targetClicked;
        private float stepTimer;
        private int damageTaken;
        private Action<bool> onFinished;
        private bool fightAffectsAttacker = true; // false : on combat un objet, pas le client

        public bool IsFighting => step != Step.Idle;

        private QteConfig Qte => game.Config.qte;
        private GameTexts Texts => game.Config.texts;

        private void Start()
        {
            panel.Hide();
            panel.TargetClicked += () => targetClicked = true;
        }

        /// <summary>
        /// Lance un combat contre <paramref name="attacker"/>. <paramref name="totalDamage"/> = dégâts si tous les QTE
        /// sont ratés. <paramref name="finished"/> reçoit true si la créature a été abattue.
        /// </summary>
        public void StartCombat(Customer attacker, int totalDamage, DamageSource damageSource, Action<bool> finished,
            CustomerTypeDefinition qteProfile = null, bool affectsAttacker = true)
        {
            if (IsFighting || attacker == null || game.IsRunEnded) return;
            CustomerTypeDefinition type = qteProfile != null ? qteProfile : attacker.Type;
            fightAffectsAttacker = affectsAttacker;
            target = attacker;
            source = damageSource;
            onFinished = finished;
            damageTaken = 0;
            float qteScale = game.Difficulty != null ? game.Difficulty.qteTimeMultiplier : 1f;
            sequence = new QteSequence(type.qteCount, type.qteFirstWindowSeconds * qteScale, type.qteSpeedupFactor, totalDamage);

            game.InCombat = true;
            AudioManager.Music(a => a.combatMusic);
            viewManager.SwitchTo(ViewId.Counter);
            panel.Show(Texts.combatTitle);
            NextPrompt();
        }

        /// <summary>Nouvelle cible à cliquer, à une position au hasard, un peu plus petite à chaque coup.</summary>
        private void NextPrompt()
        {
            float size = Qte.targetSize * Mathf.Pow(Qte.targetShrinkPerStep, sequence.Index);
            panel.ShowTarget(new Vector2(Random.value, Random.value), size);
            panel.SetPrompt(Texts.qteClickPrompt, string.Format(Texts.qteProgressFormat, sequence.Index + 1, sequence.Count));
            panel.SetTimer(1f);
            targetClicked = false;
            step = Step.Prompt;
        }

        private void Update()
        {
            if (step == Step.Idle) return;
            if (game.IsRunEnded)
            {
                Finish(false);
                return;
            }

            switch (step)
            {
                case Step.Prompt:
                    break; // évalué dans LateUpdate, après le traitement des clics par l'interface
                case Step.Pause:
                    stepTimer -= Time.deltaTime;
                    if (stepTimer <= 0f)
                    {
                        if (sequence.IsFinished) ShowResult();
                        else NextPrompt();
                    }
                    break;
                case Step.Result:
                    stepTimer -= Time.deltaTime;
                    if (stepTimer <= 0f) Finish(sequence.AllSucceeded);
                    break;
            }
        }

        private void LateUpdate()
        {
            if (step != Step.Prompt || game.IsRunEnded || Time.timeScale <= 0f) return;

            if (targetClicked)
            {
                Resolve(true);
                return;
            }
            // Clic à côté de la cible = raté (si l'option est active).
            Mouse mouse = Mouse.current;
            if (Qte.wrongClickFails && mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                Resolve(false);
                return;
            }
            if (sequence.Tick(Time.deltaTime))
            {
                OnFailure();
                return;
            }
            panel.SetTimer(sequence.TimeLeft / sequence.CurrentWindow);
        }

        private void Resolve(bool success)
        {
            panel.HideTarget();
            sequence.Resolve(success);
            if (success)
            {
                panel.SetResult(Texts.qteHit);
                AudioManager.Play(a => a.qteSuccess);
            }
            else OnFailure();
            stepTimer = Qte.pauseBetweenSeconds;
            step = Step.Pause;
        }

        private void OnFailure()
        {
            panel.HideTarget();
            panel.SetResult(Texts.qteMiss);
            AudioManager.Play(a => a.qteFail);
            damageTaken += sequence.DamagePerFailure;
            game.Hurt(sequence.DamagePerFailure, source);
            stepTimer = Qte.pauseBetweenSeconds;
            step = Step.Pause;
        }

        private void ShowResult()
        {
            panel.SetPrompt(string.Empty, string.Empty);
            panel.SetResult(sequence.AllSucceeded ? Texts.combatWon : string.Format(Texts.combatSurvived, damageTaken));
            stepTimer = Qte.resultSeconds;
            step = Step.Result;
        }

        private void Finish(bool won)
        {
            step = Step.Idle;
            panel.Hide();
            game.InCombat = false;
            game.RefreshMusic();
            Customer fought = target;
            target = null;

            if (!game.IsRunEnded && fightAffectsAttacker)
            {
                if (won) customers.Shoot(fought, int.MaxValue / 2); // la créature est terrassée : mêmes effets qu'un tir mortel
                else customers.SendAway(fought);                    // elle s'enfuit
            }
            Action<bool> callback = onFinished;
            onFinished = null;
            callback?.Invoke(won);
        }
    }
}
