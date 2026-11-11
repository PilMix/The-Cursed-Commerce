using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Customers
{
    /// <summary>Une visite d'un client régulier : le jour, ce qu'il dit, ce qu'il veut, et ce qu'il est devenu.</summary>
    [Serializable]
    public class RegularVisit
    {
        [Tooltip("Jour de la visite (jour de la partie, 1 = premier jour).")]
        [Min(1)] public int day = 2;

        [Tooltip("Ce qu'il dit en arrivant au comptoir. {0} = l'objet (avec article), {1} = son prix demandé (vendeur).")]
        [TextArea(2, 4)] public string greeting = "";

        [Tooltip("Ce qu'il dit après une transaction conclue (facultatif).")]
        [TextArea(1, 3)] public string thanks = "";

        [Tooltip("Simple visite, sans achat ni vente (ex. l'huissier) : il parle, puis s'en va quand on lui dit au revoir.")]
        public bool noTrade;

        [Tooltip("Il vient vendre (sinon il vient acheter).")]
        public bool isSeller;

        [Tooltip("Objet acheté ou apporté.")]
        public ItemDefinition item;

        [Tooltip("État de l'objet apporté (vide = état standard).")]
        public ItemConditionDefinition condition;

        [Tooltip("Ce qu'il est devenu : vide = client normal ; type zombie ou mimic = il est revenu changé.")]
        public CustomerTypeDefinition becomes;

        [Tooltip("Indices de visage visibles (s'il est devenu une entité).")]
        public List<TellDefinition> tells = new List<TellDefinition>();

        [Tooltip("Heure d'arrivée (heure de jeu).")]
        [Range(8f, 19.5f)] public float arrivalHour = 10f;
    }

    /// <summary>
    /// Un client régulier : un personnage nommé qui revient à des jours fixés, avec un petit fil d'histoire.
    /// Créer = Create > Cursed Commerce > Client régulier, puis le glisser dans GameConfig > Regulars.
    /// S'il est abattu, il ne revient plus.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Client régulier", fileName = "Regular_")]
    public class RegularCustomerDefinition : ContentDefinition
    {
        [Tooltip("Nom affiché devant ses répliques.")]
        public string displayName = "Mme Lenoir";

        [Tooltip("Son buste (256×256).")]
        public Sprite portrait;

        [Tooltip("Son caractère pour la négociation (vide = neutre).")]
        public CustomerPersonality personality;

        [Tooltip("Ses visites, dans l'ordre.")]
        public List<RegularVisit> visits = new List<RegularVisit>();

        /// <summary>Visite prévue ce jour-là, ou null.</summary>
        public RegularVisit VisitOn(int day)
        {
            foreach (RegularVisit visit in visits)
            {
                if (visit != null && visit.day == day && (visit.item != null || visit.noTrade)) return visit;
            }
            return null;
        }
    }
}
