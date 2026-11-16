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
    /// Combat quand une entité attaque, façon Undertale : écran noir, la créature au centre, et une barre de timing.
    /// À chaque coup, un curseur va et vient : il faut l'arrêter (Espace ou clic) dans la zone, de plus en plus
    /// étroite et rapide.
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
        private TimingBar bar;
        private float inputGrace;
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
            // La créature tombe le masque : sa vraie forme (celle de la photo) si elle existe, sinon son buste.
            panel.SetMonster(type.photoTrueForm != null ? type.photoTrueForm : attacker.Portrait);
            NextPrompt();
        }

        /// <summary>Nouveau coup : zone placée au hasard, plus étroite et curseur plus rapide à chaque coup.</summary>
        private void NextPrompt()
        {
            float width = Mathf.Max(Qte.minZoneWidthPercent, Qte.zoneWidthPercent * Mathf.Pow(Qte.zoneShrinkPerStep, sequence.Index)) / 100f;
            float qteScale = game.Difficulty != null ? game.Difficulty.qteTimeMultiplier : 1f;
            float sweep = Qte.barSweepSeconds * Mathf.Pow(Qte.barSpeedupPerStep, sequence.Index) * qteScale;
            bar = new TimingBar(Random.Range(0.3f, 0.85f), width, sweep);
            panel.SetZone(bar.ZoneCenter, bar.ZoneWidth);
            panel.SetCursor(0f);
            panel.SetResult(string.Empty);
            panel.SetPrompt(Texts.qteBarPrompt, ProgressLine());
            panel.SetTimer(1f);
            inputGrace = 0.25f; // le clic qui a déclenché le combat ne compte pas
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

            bar.Tick(Time.deltaTime);
            panel.SetCursor(bar.Cursor);
            inputGrace -= Time.deltaTime;

            // Espace ou clic : on arrête le curseur. Dans la zone = touché, sinon raté.
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            bool pressed = (mouse != null && mouse.leftButton.wasPressedThisFrame) ||
                           (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame));
            if (pressed && inputGrace <= 0f)
            {
                Resolve(bar.IsInZone);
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
                panel.MonsterHit();
                panel.SetResult(Texts.qteHit);
                AudioManager.Play(a => a.qteSuccess);
            }
            else OnFailure();
            stepTimer = Qte.pauseBetweenSeconds;
            step = Step.Pause;
        }

        private void OnFailure()
        {
            panel.PlayerHit();
            panel.SetResult(Texts.qteMiss);
            AudioManager.Play(a => a.qteFail);
            damageTaken += sequence.DamagePerFailure;
            game.Hurt(sequence.DamagePerFailure, source);
            panel.SetPrompt(Texts.qteBarPrompt, ProgressLine());
            stepTimer = Qte.pauseBetweenSeconds;
            step = Step.Pause;
        }

        /// <summary>« Coup 2 / 3 · PV 70 / 100 ».</summary>
        private string ProgressLine()
        {
            int shown = Mathf.Min(sequence.Index + 1, sequence.Count);
            return string.Format(Texts.qteProgressFormat, shown, sequence.Count) + "   ·   " +
                   string.Format(Texts.combatHealthFormat, game.State.health, game.State.maxHealth);
        }

        private void ShowResult()
        {
            panel.SetPrompt(string.Empty, string.Empty);
            panel.HideBar();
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
                // Terrassée : mêmes effets qu'un tir mortel. Une créature insensible aux balles (fantôme…) ne peut pas
                // mourir ainsi : vaincue ou non, elle s'enfuit au lieu de rester plantée au comptoir.
                bool killed = won && fought != null && !fought.Type.immuneToBullets && customers.Shoot(fought, int.MaxValue / 2);
                if (!killed) customers.SendAway(fought);
            }
            Action<bool> callback = onFinished;
            onFinished = null;
            callback?.Invoke(won);
        }
    }
}
