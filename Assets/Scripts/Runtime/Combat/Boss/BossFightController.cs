using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Controls;
using CursedCommerce.Core;
using CursedCommerce.Customers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace CursedCommerce.Combat
{
    /// <summary>
    /// Combat de boss en écran dédié, façon jeu d'esquive : le boss lance des vagues de projectiles dans une boîte,
    /// le joueur bouge un cœur (flèches / ZQSD) pour les éviter ; entre deux vagues, il frappe avec une jauge
    /// de timing (Espace ou clic au bon moment). Chaque projectile reçu retire des PV au vendeur.
    /// Le temps de la boutique est suspendu pendant le combat.
    /// </summary>
    public class BossFightController : MonoBehaviour
    {
        [Header("Références")]
        [SerializeField] private GameController game;
        [SerializeField] private CustomerManager customers;
        [SerializeField] private GameInput input;

        [Header("Écran")]
        [Tooltip("Racine de l'écran de combat (activée pendant le combat).")]
        [SerializeField] private GameObject root;
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text bossName;
        [SerializeField] private Image bossHealthFill;
        [SerializeField] private TMP_Text bossHealthText;
        [SerializeField] private TMP_Text dialogue;
        [SerializeField] private TMP_Text prompt;
        [SerializeField] private TMP_Text playerHealth;
        [SerializeField] private TMP_Text resultText;

        [Tooltip("Boîte d'esquive (ancrée au centre, ses enfants sont positionnés depuis son centre).")]
        [SerializeField] private RectTransform box;
        [SerializeField] private Image heart;
        [Tooltip("Modèle (désactivé) des projectiles, enfant de la boîte.")]
        [SerializeField] private Image projectileTemplate;

        [Tooltip("Jauge de frappe (cachée pendant l'esquive).")]
        [SerializeField] private RectTransform gauge;
        [SerializeField] private RectTransform gaugeCursor;

        private enum Step { Idle, Intro, Dodge, Attack, AttackResult, Victory }

        private class Projectile
        {
            public Image image;
            public Vector2 position;
            public Vector2 velocity;
            public float radius;
            public int damage;
        }

        private readonly List<Projectile> active = new List<Projectile>();
        private readonly List<Projectile> pool = new List<Projectile>();
        private readonly List<string> introLines = new List<string>();

        private Step step = Step.Idle;
        private BossDefinition boss;
        private BossStrength strength;
        private List<BossPattern> patterns;
        private BossPattern pattern;
        private Customer fighter;
        private Action<bool> onFinished;
        private int health;
        private int introIndex;
        private int patternIndex;
        private int moneyWon;
        private float patternTime;
        private float spawnTimer;
        private float stepTimer;
        private float invulnerableTimer;
        private float flashTimer;
        private Color portraitColor = Color.white;
        private float spiralAngle;
        private float gaugeTime;
        private bool wallFromLeft;

        /// <summary>Un combat de boss est-il en cours ?</summary>
        public bool IsFighting => step != Step.Idle;

        private BossFightConfig Settings => game.Config.bossFight;
        private GameTexts Texts => game.Config.texts;
        private bool ConfirmPressed => input != null && (input.ConfirmPressedThisFrame || input.FirePressedThisFrame);

        private void Start()
        {
            if (projectileTemplate != null) projectileTemplate.gameObject.SetActive(false);
            if (root != null) root.SetActive(false);
        }

        /// <summary>
        /// Lance le combat contre le boss déguisé <paramref name="bossCustomer"/>.
        /// <paramref name="finished"/> reçoit true si le boss est vaincu.
        /// </summary>
        public void StartFight(Customer bossCustomer, Action<bool> finished)
        {
            if (IsFighting || bossCustomer == null || bossCustomer.Boss == null || game.IsRunEnded) return;
            fighter = bossCustomer;
            boss = bossCustomer.Boss;
            strength = bossCustomer.BossStrength;
            onFinished = finished;
            patterns = boss.PatternsFor(strength.finalForm);
            patternIndex = 0;
            health = strength.health;
            moneyWon = 0;

            introLines.Clear();
            introLines.AddRange(boss.introLines);
            if (strength.finalForm) introLines.AddRange(boss.finalIntroLines);

            game.InCombat = true;
            // Musique : forme finale du boss » musique du boss » musique de boss commune » musique de combat.
            AudioClip ownMusic = strength.finalForm && boss.finalFormMusic != null ? boss.finalFormMusic : boss.music;
            AudioManager.Music(a => ownMusic != null ? ownMusic : a.bossMusic != null ? a.bossMusic : a.combatMusic);
            root.SetActive(true);

            portrait.sprite = boss.portrait;
            portrait.enabled = boss.portrait != null;
            portraitColor = Color.white;
            portrait.color = portraitColor;
            string form = strength.finalForm ? Texts.bossFinalForm : string.Format(Texts.bossWeekFormat, strength.week);
            bossName.text = boss.displayName + "  <size=70%>" + form + "</size>";
            bossName.color = boss.accentColor;
            bossHealthFill.color = boss.accentColor;
            if (heart != null)
            {
                Sprite heartSprite = Settings.heartSprite;
                if (heartSprite != null) heart.sprite = heartSprite;
                heart.rectTransform.sizeDelta = Vector2.one * Settings.heartSize;
                heart.rectTransform.anchoredPosition = Vector2.zero;
                heart.enabled = true;
            }
            box.sizeDelta = Settings.boxSize;
            gauge.gameObject.SetActive(false);
            resultText.text = string.Empty;
            ClearProjectiles();
            RefreshBars();

            introIndex = 0;
            if (introLines.Count == 0) BeginDodge();
            else
            {
                ShowIntroLine();
                step = Step.Intro;
            }
        }

        private void Update()
        {
            if (step == Step.Idle) return;
            if (game.IsRunEnded)
            {
                Close(false); // le vendeur est mort : l'écran de fin prend le relais
                return;
            }
            if (Time.timeScale <= 0f) return; // menu pause

            float dt = Time.deltaTime;
            playerHealth.text = string.Format(Texts.bossPlayerHealthFormat, game.State.health, game.State.maxHealth);
            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                portrait.color = flashTimer > 0f ? new Color(1f, 0.4f, 0.4f) : portraitColor;
            }

            switch (step)
            {
                case Step.Intro:
                    if (ConfirmPressed)
                    {
                        introIndex++;
                        if (introIndex >= introLines.Count) BeginDodge();
                        else ShowIntroLine();
                    }
                    break;
                case Step.Dodge:
                    UpdateDodge(dt);
                    break;
                case Step.Attack:
                    UpdateAttack(dt);
                    break;
                case Step.AttackResult:
                    stepTimer -= dt;
                    if (stepTimer <= 0f)
                    {
                        if (health <= 0) BeginVictory();
                        else BeginDodge();
                    }
                    break;
                case Step.Victory:
                    if (ConfirmPressed) Close(true);
                    break;
            }
        }

        private void ShowIntroLine()
        {
            dialogue.text = introLines[introIndex];
            prompt.text = Texts.bossContinuePrompt;
        }

        // ------------------------------------------------------------ Esquive

        private void BeginDodge()
        {
            gauge.gameObject.SetActive(false);
            resultText.text = string.Empty;
            if (patterns.Count == 0)
            {
                BeginAttack();
                return;
            }
            pattern = patterns[patternIndex % patterns.Count];
            patternIndex++;
            patternTime = 0f;
            spawnTimer = 0f;
            dialogue.text = pattern.flavorText;
            prompt.text = Texts.bossDodgePrompt;
            step = Step.Dodge;
        }

        private void UpdateDodge(float dt)
        {
            Vector2 half = box.rect.size / 2f;
            float heartRadius = Settings.heartSize / 2f;

            // Déplacement du cœur, sans sortir de la boîte.
            Vector2 move = input != null ? input.MoveVector : Vector2.zero;
            if (move.sqrMagnitude > 1f) move.Normalize();
            Vector2 heartPos = heart.rectTransform.anchoredPosition + move * Settings.heartSpeed * dt;
            heartPos.x = Mathf.Clamp(heartPos.x, -half.x + heartRadius, half.x - heartRadius);
            heartPos.y = Mathf.Clamp(heartPos.y, -half.y + heartRadius, half.y - heartRadius);
            heart.rectTransform.anchoredPosition = heartPos;

            // Clignotement pendant l'invincibilité.
            if (invulnerableTimer > 0f) invulnerableTimer -= dt;
            heart.enabled = invulnerableTimer <= 0f || Mathf.FloorToInt(invulnerableTimer * 12f) % 2 == 0;

            patternTime += dt;
            if (patternTime < pattern.durationSeconds)
            {
                spawnTimer -= dt;
                if (spawnTimer <= 0f)
                {
                    spawnTimer += pattern.spawnIntervalSeconds;
                    Spawn(pattern, half, heartPos);
                }
            }

            MoveProjectiles(dt, half, heartPos, heartRadius * Settings.hitboxScale);

            bool waveOver = patternTime >= pattern.durationSeconds
                            && (active.Count == 0 || patternTime >= pattern.durationSeconds + Settings.maxDrainSeconds);
            if (waveOver && step == Step.Dodge)
            {
                ClearProjectiles();
                heart.enabled = true;
                BeginAttack();
            }
        }

        private void Spawn(BossPattern wave, Vector2 half, Vector2 heartPos)
        {
            float size = wave.projectileSize;
            float speed = wave.speed * strength.speedMultiplier;
            int damage = Mathf.Max(1, Mathf.RoundToInt(wave.damage * strength.damageMultiplier));
            Sprite sprite = wave.projectileSprite != null ? wave.projectileSprite
                : boss.projectileSprite != null ? boss.projectileSprite : Settings.defaultProjectileSprite;

            switch (wave.kind)
            {
                case BossPatternKind.Rain:
                    for (int i = 0; i < wave.countPerSpawn; i++)
                    {
                        var from = new Vector2(Random.Range(-half.x, half.x), half.y + size);
                        Launch(from, Vector2.down * speed, size, damage, sprite);
                    }
                    break;

                case BossPatternKind.Aimed:
                    for (int i = 0; i < wave.countPerSpawn; i++)
                    {
                        Vector2 from = RandomEdgePoint(half, size);
                        Vector2 direction = (heartPos - from).normalized;
                        Launch(from, direction * speed, size, damage, sprite);
                    }
                    break;

                case BossPatternKind.Fan:
                {
                    var origin = new Vector2(Random.Range(-half.x * 0.8f, half.x * 0.8f), half.y + size);
                    for (int i = 0; i < wave.countPerSpawn; i++)
                    {
                        float t = wave.countPerSpawn == 1 ? 0.5f : (float)i / (wave.countPerSpawn - 1);
                        float angle = Mathf.Lerp(-160f, -20f, t) * Mathf.Deg2Rad;
                        Launch(origin, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed, size, damage, sprite);
                    }
                    break;
                }

                case BossPatternKind.Wall:
                {
                    wallFromLeft = !wallFromLeft;
                    float gap = 2f * half.y * wave.gapPercent / 100f;
                    float gapCenter = Random.Range(-half.y + gap / 2f, half.y - gap / 2f);
                    float x = wallFromLeft ? -half.x - size : half.x + size;
                    Vector2 velocity = (wallFromLeft ? Vector2.right : Vector2.left) * speed;
                    for (float y = -half.y + size / 2f; y <= half.y; y += size * 1.15f)
                    {
                        if (Mathf.Abs(y - gapCenter) < gap / 2f) continue;
                        Launch(new Vector2(x, y), velocity, size, damage, sprite);
                    }
                    break;
                }

                case BossPatternKind.Spiral:
                {
                    spiralAngle += wave.turnDegrees;
                    var origin = new Vector2(0f, half.y + size);
                    float center = -90f + Mathf.Sin(spiralAngle * Mathf.Deg2Rad) * 70f;
                    for (int i = 0; i < wave.countPerSpawn; i++)
                    {
                        float angle = (center + (i - (wave.countPerSpawn - 1) / 2f) * 25f) * Mathf.Deg2Rad;
                        Launch(origin, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed, size, damage, sprite);
                    }
                    break;
                }
            }
        }

        private static Vector2 RandomEdgePoint(Vector2 half, float margin)
        {
            switch (Random.Range(0, 4))
            {
                case 0: return new Vector2(Random.Range(-half.x, half.x), half.y + margin);
                case 1: return new Vector2(Random.Range(-half.x, half.x), -half.y - margin);
                case 2: return new Vector2(-half.x - margin, Random.Range(-half.y, half.y));
                default: return new Vector2(half.x + margin, Random.Range(-half.y, half.y));
            }
        }

        private void Launch(Vector2 from, Vector2 velocity, float size, int damage, Sprite sprite)
        {
            Projectile projectile;
            if (pool.Count > 0)
            {
                projectile = pool[pool.Count - 1];
                pool.RemoveAt(pool.Count - 1);
            }
            else
            {
                projectile = new Projectile { image = Instantiate(projectileTemplate, projectileTemplate.transform.parent) };
                projectile.image.name = "Projectile";
            }
            projectile.position = from;
            projectile.velocity = velocity;
            projectile.radius = size / 2f;
            projectile.damage = damage;
            if (sprite != null) projectile.image.sprite = sprite;
            projectile.image.color = boss.projectileColor;
            projectile.image.rectTransform.sizeDelta = Vector2.one * size;
            projectile.image.rectTransform.anchoredPosition = from;
            projectile.image.gameObject.SetActive(true);
            active.Add(projectile);
        }

        private void MoveProjectiles(float dt, Vector2 half, Vector2 heartPos, float heartRadius)
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Projectile projectile = active[i];
                projectile.position += projectile.velocity * dt;
                projectile.image.rectTransform.anchoredPosition = projectile.position;

                float limit = projectile.radius * 6f;
                bool outside = Mathf.Abs(projectile.position.x) > half.x + limit || Mathf.Abs(projectile.position.y) > half.y + limit;
                if (outside)
                {
                    Recycle(i);
                    continue;
                }
                if (invulnerableTimer <= 0f
                    && BossRules.Overlap(projectile.position, projectile.radius * Settings.hitboxScale, heartPos, heartRadius))
                {
                    game.Hurt(projectile.damage, DamageSource.Attack); // le HUD joue le son et le voile rouge
                    invulnerableTimer = Settings.invulnerabilitySeconds;
                    Recycle(i);
                    if (game.State.IsDead) return;
                }
            }
        }

        private void Recycle(int index)
        {
            Projectile projectile = active[index];
            active.RemoveAt(index);
            projectile.image.gameObject.SetActive(false);
            pool.Add(projectile);
        }

        private void ClearProjectiles()
        {
            for (int i = active.Count - 1; i >= 0; i--) Recycle(i);
        }

        // ------------------------------------------------------------ Frappe

        private void BeginAttack()
        {
            gauge.gameObject.SetActive(true);
            gaugeTime = 0f;
            dialogue.text = string.Empty;
            prompt.text = Texts.bossAttackPrompt;
            PlaceCursor(0f);
            step = Step.Attack;
        }

        private void UpdateAttack(float dt)
        {
            gaugeTime += dt / Mathf.Max(0.05f, Settings.gaugeCrossSeconds);
            PlaceCursor(Mathf.Clamp01(gaugeTime));
            if (ConfirmPressed) ResolveAttack(gaugeTime);
            else if (gaugeTime >= 1f) ResolveAttack(-1f); // trop tard : raté
        }

        private void PlaceCursor(float t)
        {
            float width = gauge.rect.width;
            gaugeCursor.anchoredPosition = new Vector2(Mathf.Lerp(-width / 2f, width / 2f, t), 0f);
        }

        private void ResolveAttack(float cursor01)
        {
            int damage = Mathf.RoundToInt(BossRules.AttackDamage(cursor01, boss.playerDamage, Settings.missZonePercent)
                                          * ShopServices.BossStrikeMultiplier(game.State, game.Config.weapon));
            health = Mathf.Max(0, health - damage);
            if (damage > 0)
            {
                resultText.text = string.Format(Texts.bossHitFormat, damage);
                flashTimer = 0.25f;
                AudioManager.Play(a => a.gunshot);
            }
            else
            {
                resultText.text = Texts.bossMiss;
                AudioManager.Play(a => a.qteFail);
            }
            RefreshBars();
            prompt.text = string.Empty;
            stepTimer = Settings.attackResultSeconds;
            step = Step.AttackResult;
        }

        private void RefreshBars()
        {
            bossHealthFill.fillAmount = strength.health > 0 ? (float)health / strength.health : 0f;
            bossHealthText.text = string.Format(Texts.bossHealthFormat, health, strength.health);
        }

        // ------------------------------------------------------------ Fin

        private void BeginVictory()
        {
            ClearProjectiles();
            gauge.gameObject.SetActive(false);
            portraitColor = new Color(1f, 1f, 1f, 0.35f);
            portrait.color = portraitColor;
            dialogue.text = boss.defeatLine;
            prompt.text = Texts.bossContinuePrompt;

            float bounty = game.CampaignDirector != null ? game.CampaignDirector.BountyMultiplier : 1f;
            moneyWon = Mathf.RoundToInt(boss.moneyReward * strength.rewardMultiplier * bounty);
            game.State.AddMoney(moneyWon);
            game.State.ChangeReputation(boss.reputationReward);
            game.Report.RecordKill(moneyWon, true);
            game.CountKill(boss.name);
            resultText.text = string.Format(Texts.bossRewardFormat, moneyWon);
            AudioManager.Play(a => a.coins);
            step = Step.Victory;
        }

        private void Close(bool won)
        {
            step = Step.Idle;
            ClearProjectiles();
            root.SetActive(false);
            game.InCombat = false;
            game.RefreshMusic();

            Customer defeated = fighter;
            fighter = null;
            if (won && !game.IsRunEnded)
            {
                game.ShowMessage(string.Format(Texts.bossVictoryFormat, boss.displayName, moneyWon));
                customers.Vanish(defeated);
            }
            Action<bool> callback = onFinished;
            onFinished = null;
            callback?.Invoke(won);
        }

        private void OnValidate()
        {
            if (game == null || customers == null || input == null || root == null)
            {
                Debug.LogWarning($"[{name}] BossFightController : une référence de la scène n'est pas assignée.", this);
            }
        }
    }
}
