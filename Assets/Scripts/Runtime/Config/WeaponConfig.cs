using System;
using System.Collections.Generic;
using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Un palier d'amélioration de l'arme.</summary>
    [Serializable]
    public class WeaponUpgrade
    {
        [Tooltip("Prix de ce palier (€).")]
        [Min(0)] public int price = 150;

        [Tooltip("Nom affiché (ex. « Barillet élargi »).")]
        public string label = "Amélioration";

        [Tooltip("Dégâts ajoutés à chaque tir par ce palier.")]
        [Min(0)] public int damageBonus = 1;

        [Tooltip("Balles en plus dans le barillet.")]
        [Min(0)] public int magazineBonus;

        [Tooltip("Dégâts en plus des frappes contre les boss (%).")]
        [Range(0, 200)] public int bossStrikeBonusPercent;
    }

    /// <summary>Arme du vendeur : munitions, rechargement, dégâts, améliorations.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Arme", fileName = "Weapon")]
    public class WeaponConfig : ScriptableObject
    {
        [Header("Munitions")]
        [Tooltip("Nombre de balles dans le barillet.")]
        [Min(1)] public int magazineSize = 6;

        [Tooltip("Balles en réserve (hors barillet) au début d'une nouvelle partie.")]
        [Min(0)] public int startingReserveAmmo = 12;

        [Tooltip("Nombre de balles par achat (pause ou nuit).")]
        [Min(1)] public int ammoBundleSize = 6;

        [Tooltip("Prix d'un lot de balles (€).")]
        [Min(0)] public int ammoBundlePrice = 30;

        [Tooltip("Durée du rechargement, en secondes réelles.")]
        [Min(0f)] public float reloadSeconds = 1.5f;

        [Header("Dégâts")]
        [Tooltip("Dégâts d'un tir sans amélioration. Un client a 1 PV ; un zombie en a 2 (réglé avec les zombies).")]
        [Min(1)] public int baseDamage = 1;

        [Tooltip("Améliorations achetables, dans l'ordre. Chaque palier s'ajoute aux précédents.")]
        public List<WeaponUpgrade> upgrades = new List<WeaponUpgrade> { new WeaponUpgrade() };
    }
}
