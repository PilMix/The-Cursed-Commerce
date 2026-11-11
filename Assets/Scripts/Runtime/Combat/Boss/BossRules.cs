using UnityEngine;

namespace CursedCommerce.Combat
{
    /// <summary>Puissance d'un boss pour un combat donné (semaine du mois, forme finale, tours du mode infini).</summary>
    public struct BossStrength
    {
        public int health;
        public float speedMultiplier;
        public float damageMultiplier;
        public float rewardMultiplier;
        public int week;
        public bool finalForm;
    }

    /// <summary>Règles pures des boss (testables) : jours de boss, montée en puissance, dégâts de la jauge.</summary>
    public static class BossRules
    {
        /// <summary>
        /// Semaine du boss (1, 2, 3…) si un boss vient ce jour-là, sinon 0.
        /// Le compte repart à chaque mois : avec 30 jours et un boss tous les 7 jours → jours 7, 14, 21, 28.
        /// </summary>
        public static int BossWeek(int day, int daysPerMonth, int everyDays)
        {
            if (everyDays <= 0 || daysPerMonth <= 0) return 0;
            int dayInMonth = (Mathf.Max(1, day) - 1) % daysPerMonth + 1;
            return dayInMonth % everyDays == 0 ? dayInMonth / everyDays : 0;
        }

        /// <summary>Nombre de boss par mois (le dernier est la forme finale).</summary>
        public static int BossesPerMonth(int daysPerMonth, int everyDays)
        {
            return everyDays <= 0 ? 0 : daysPerMonth / everyDays;
        }

        /// <summary>
        /// Puissance du boss : +x % par semaine après la première (et par mois complet déjà bouclé en mode infini),
        /// bonus supplémentaires en forme finale.
        /// </summary>
        public static BossStrength Strength(BossDefinition boss, int week, bool finalForm, int infiniteLoop, int bossesPerMonth)
        {
            int steps = Mathf.Max(0, week - 1) + Mathf.Max(0, infiniteLoop) * Mathf.Max(1, bossesPerMonth);
            float health = boss.maxHealth * (1f + steps * boss.healthPercentPerWeek / 100f);
            float speed = 1f + steps * boss.speedPercentPerWeek / 100f;
            float reward = 1f + steps * boss.rewardPercentPerWeek / 100f;
            if (finalForm)
            {
                health *= 1f + boss.finalHealthBonusPercent / 100f;
                speed *= 1f + boss.finalSpeedBonusPercent / 100f;
                reward *= 1f + boss.finalRewardBonusPercent / 100f;
            }
            return new BossStrength
            {
                health = Mathf.Max(1, Mathf.RoundToInt(health)),
                speedMultiplier = speed,
                damageMultiplier = 1f + steps * boss.damagePercentPerWeek / 100f,
                rewardMultiplier = reward,
                week = week,
                finalForm = finalForm
            };
        }

        /// <summary>
        /// Dégâts d'une frappe selon la position du curseur dans la jauge (0 à 1, centre = 0,5 = coup parfait).
        /// Dans la zone ratée des bords : 0.
        /// </summary>
        public static int AttackDamage(float cursor01, Vector2Int damageRange, int missZonePercent)
        {
            if (cursor01 < 0f || cursor01 > 1f) return 0;
            float accuracy = 1f - Mathf.Abs(cursor01 - 0.5f) * 2f;
            float miss = Mathf.Clamp01(missZonePercent / 100f);
            if (accuracy < miss) return 0;
            float t = miss >= 1f ? 1f : (accuracy - miss) / (1f - miss);
            return Mathf.RoundToInt(Mathf.Lerp(damageRange.x, damageRange.y, t));
        }

        /// <summary>Deux cercles se touchent-ils ?</summary>
        public static bool Overlap(Vector2 a, float radiusA, Vector2 b, float radiusB)
        {
            float r = radiusA + radiusB;
            return (a - b).sqrMagnitude < r * r;
        }
    }
}
