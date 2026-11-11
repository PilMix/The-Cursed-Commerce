using CursedCommerce.Customers;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Une entité supplémentaire et sa part des arrivées.</summary>
    [System.Serializable]
    public class ExtraEntity
    {
        public CustomerTypeDefinition type;

        [Tooltip("Premier jour où elle peut venir.")]
        [Min(1)] public int fromDay = 15;

        [Tooltip("Part des arrivées (%) à son premier jour et au dernier jour de la campagne.")]
        [Range(0, 50)] public float percentFirstDay = 3f;
        [Range(0, 50)] public float percentLastDay = 6f;

        [Tooltip("Rumeur annoncée le matin de sa première apparition (vide = aucune).")]
        [TextArea(1, 3)] public string introMessage = "";
    }

    /// <summary>Fréquentation de la boutique : nombre de clients par jour, effet de la réputation.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Fréquentation", fileName = "Traffic")]
    public class TrafficConfig : ScriptableObject
    {
        [Header("Types de clients")]
        [Tooltip("Client normal (acheteur ou vendeur).")]
        public CustomerTypeDefinition normalCustomer;

        [Tooltip("Zombie : visible, fonce vers le comptoir.")]
        public CustomerTypeDefinition zombieCustomer;

        [Tooltip("Mimic : ressemble à un client normal, se trahit au comptoir.")]
        public CustomerTypeDefinition mimicCustomer;

        [Header("Part des entités parmi les arrivées (%, progression linéaire du jour 1 au dernier jour)")]
        [Range(0, 100)] public int zombiePercentFirstDay = 10;
        [Range(0, 100)] public int zombiePercentLastDay = 20;
        [Range(0, 100)] public int mimicPercentFirstDay = 8;
        [Range(0, 100)] public int mimicPercentLastDay = 15;

        [Header("Arrivée progressive des zombies et des mimics")]
        [Tooltip("Premier jour où des zombies peuvent venir.")]
        [Min(1)] public int zombieFromDay = 4;
        [TextArea(1, 3)] public string zombieIntroMessage = "";

        [Tooltip("Premier jour où des mimics peuvent venir (le tutoriel en montre un dès le jour 1).")]
        [Min(1)] public int mimicFromDay = 2;
        [TextArea(1, 3)] public string mimicIntroMessage = "";

        [TextArea(1, 3)] public string doubleIntroMessage = "";

        [Header("Autres entités (vampire, parasité, fantôme, hurleur…)")]
        [Tooltip("Entités en plus des zombies et des mimics, chacune avec sa part des arrivées et son premier jour.")]
        public System.Collections.Generic.List<ExtraEntity> extraEntities = new System.Collections.Generic.List<ExtraEntity>();

        [Tooltip("Type « Double » : copie un client régulier qui n'est pas censé venir aujourd'hui.")]
        public CustomerTypeDefinition doubleCustomer;

        [Tooltip("Chance qu'un Double vienne dans la journée (%), à partir du jour indiqué.")]
        [Range(0, 100)] public int doubleChancePercent = 15;

        [Min(1)] public int doubleFromDay = 18;

        public float ExtraPercent(ExtraEntity extra, int day, int daysToWin, int delayDays = 0)
        {
            if (extra == null || extra.type == null || day < extra.fromDay + delayDays) return 0f;
            return Mathf.Lerp(extra.percentFirstDay, extra.percentLastDay, Progress(day, daysToWin));
        }

        [Header("Zombies abattus")]
        [Tooltip("Chaque zombie abattu ajoute ce % à la part de zombies parmi les arrivées, jusqu'à la fin de la journée.")]
        [Range(0, 50)] public int zombiePercentBonusPerKill = 5;

        [Header("Vagues de zombies (déguisés, ils rejoignent la file)")]
        [Tooltip("Probabilité (%) qu'abattre un zombie déclenche une vague d'autres zombies.")]
        [Range(0, 100)] public int waveChancePercent = 25;

        [Tooltip("Nombre de zombies d'une vague (min / max), au jour 1.")]
        public Vector2Int waveSizeFirstDay = new Vector2Int(2, 3);

        [Tooltip("Nombre de zombies d'une vague (min / max), au dernier jour.")]
        public Vector2Int waveSizeLastDay = new Vector2Int(3, 5);

        [Tooltip("Intervalle entre deux zombies d'une même vague (secondes réelles).")]
        [Min(0f)] public float waveSpawnIntervalSeconds = 1.2f;

        /// <summary>Avancement de la partie entre 0 (jour 1) et 1 (dernier jour).</summary>
        public static float Progress(int day, int daysToWin)
        {
            return daysToWin <= 1 ? 0f : Mathf.Clamp01((day - 1f) / (daysToWin - 1f));
        }

        public float ZombiePercent(int day, int daysToWin) => Mathf.Lerp(zombiePercentFirstDay, zombiePercentLastDay, Progress(day, daysToWin));
        public float MimicPercent(int day, int daysToWin) => Mathf.Lerp(mimicPercentFirstDay, mimicPercentLastDay, Progress(day, daysToWin));

        /// <summary>Taille de vague tirée au hasard pour ce jour (valeur aléatoire entre 0 et 1).</summary>
        public int WaveSize(int day, int daysToWin, float random01)
        {
            float progress = Progress(day, daysToWin);
            float min = Mathf.Lerp(waveSizeFirstDay.x, waveSizeLastDay.x, progress);
            float max = Mathf.Lerp(waveSizeFirstDay.y, waveSizeLastDay.y, progress);
            return Mathf.Max(1, Mathf.RoundToInt(Mathf.Lerp(min, max, random01)));
        }

        [Header("Nombre de clients par jour (réputation à 50)")]
        [Tooltip("Clients attendus le jour 1.")]
        [Min(0)] public int customersFirstDay = 12;

        [Tooltip("Clients attendus le dernier jour (progression linéaire entre les deux).")]
        [Min(0)] public int customersLastDay = 20;

        [Header("Effet de la réputation")]
        [Tooltip("Multiplicateur du nombre de clients à réputation 0.")]
        [Min(0f)] public float reputationMultiplierAt0 = 0.5f;

        [Tooltip("Multiplicateur du nombre de clients à réputation 100 (à 50 : moyenne des deux).")]
        [Min(0f)] public float reputationMultiplierAt100 = 1.5f;

        [Header("Arrivées")]
        [Tooltip("Variation aléatoire de l'intervalle entre deux arrivées (%). 30 → entre 70 % et 130 % de l'intervalle moyen.")]
        [Range(0, 90)] public int arrivalJitterPercent = 30;

        [Tooltip("Nombre maximum de clients présents en même temps dans la boutique.")]
        [Min(1)] public int maxCustomersInShop = 6;

        /// <summary>Nombre de clients prévus pour ce jour et cette réputation.</summary>
        public int CustomersForDay(int day, int daysToWin, int reputation)
        {
            float progress = Progress(day, daysToWin);
            float baseCount = Mathf.Lerp(customersFirstDay, customersLastDay, progress);
            float multiplier = Mathf.Lerp(reputationMultiplierAt0, reputationMultiplierAt100, reputation / 100f);
            return Mathf.Max(0, Mathf.RoundToInt(baseCount * multiplier));
        }

        private void OnValidate()
        {
            if (normalCustomer == null) Debug.LogError($"[{name}] Type de client normal manquant.", this);
            if (zombieCustomer == null) Debug.LogWarning($"[{name}] Type zombie manquant : aucun zombie n'apparaîtra.", this);
            if (mimicCustomer == null) Debug.LogWarning($"[{name}] Type mimic manquant : aucun mimic n'apparaîtra.", this);
        }
    }
}
