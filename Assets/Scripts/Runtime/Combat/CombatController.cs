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
    /// Combat en QTE quand une entité attaque : une suite de QTE de plus en plus rapides.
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
        private Key currentKey;
        private float stepTimer;
        private int damageTaken;
        private Action<bool> onFinished;

        public bool IsFighting => step != Step.Idle;

        private QteConfig Qte => game.Config.qte;
        private GameTexts Texts => game.Config.texts;

        private void Start()
        {
            panel.Hide();
        }

        /// <summary>
        /// Lance un combat contre <paramref name="attacker"/>. <paramref name="totalDamage"/> = dégâts si tous les QTE
        /// sont ratés. <paramref name="finished"/> reçoit true si la créature a été abattue.
        /// </summary>
        public void StartCombat(Customer attacker, int totalDamage, DamageSource damageSource, Action<bool> finished)
        {
            if (IsFighting || attacker == null || game.IsRunEnded) return;
            CustomerTypeDefinition type = attacker.Type;
            target = attacker;
            source = damageSource;
            onFinished = finished;
            damageTaken = 0;
            sequence = new QteSequence(type.qteCount, type.qteFirstWindowSeconds, type.qteSpeedupFactor, totalDamage);

            game.InCombat = true;
            AudioManager.Music(a => a.combatMusic);
            viewManager.SwitchTo(ViewId.Counter);
            panel.Show(Texts.combatTitle);
            NextPrompt();
        }

        private void NextPrompt()
        {
            currentKey = Qte.keys[Random.Range(0, Qte.keys.Count)];
            string keyName = Keyboard.current != null ? Keyboard.current[currentKey].displayName : currentKey.ToString();
            panel.SetPrompt(keyName.ToUpperInvariant(), string.Format(Texts.qteProgressFormat, sequence.Index + 1, sequence.Count));
            panel.SetTimer(1f);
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
                    UpdatePrompt();
                    break;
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

        private void UpdatePrompt()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard[currentKey].wasPressedThisFrame)
            {
                Resolve(true);
                return;
            }
            if (keyboard != null && Qte.wrongKeyFails && keyboard.anyKey.wasPressedThisFrame)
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
            panel.SetResult(Texts.qteMiss);
            AudioManager.Play(a => a.qteFail);
            damageTaken += sequence.DamagePerFailure;
            game.State.TakeDamage(sequence.DamagePerFailure, source);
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

            if (!game.IsRunEnded)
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
