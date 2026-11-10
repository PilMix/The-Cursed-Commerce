using System;
using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Customers;
using CursedCommerce.Items;
using UnityEngine;

namespace CursedCommerce.Tutorial
{
    /// <summary>Ce qu'une étape du tutoriel attend du joueur avant de passer à la suivante.</summary>
    public enum TutorialTrigger
    {
        /// <summary>Le joueur clique sur « OK ».</summary>
        ClickOk,

        /// <summary>Le visiteur de l'étape (ou le dernier visiteur) arrive au comptoir.</summary>
        CustomerAtCounter,

        /// <summary>Le joueur passe en vue vendeur (bouton PARLER).</summary>
        CounterViewOpened,

        /// <summary>Le joueur passe en mode EXAMINER.</summary>
        ExamineModeOpened,

        /// <summary>Le visiteur s'en va ou meurt (transaction, refus, tir…).</summary>
        CustomerGone
    }

    /// <summary>Un visiteur préparé à l'avance pour le tutoriel.</summary>
    [Serializable]
    public class TutorialVisitor
    {
        [Tooltip("Type de client (normal, mimic…).")]
        public CustomerTypeDefinition type;

        [Tooltip("Objet qu'il veut acheter ou qu'il apporte.")]
        public ItemDefinition item;

        [Tooltip("Coché = il vient vendre ; décoché = il vient acheter.")]
        public bool sells;

        [Tooltip("État de l'objet apporté (s'il vend). Vide = « Authentique » si possible.")]
        public ItemConditionDefinition condition;

        [Tooltip("Caractère (vide = normal).")]
        public CustomerPersonality personality;

        [Tooltip("Indices de visage imposés (vide = aucun).")]
        public List<TellDefinition> tells = new List<TellDefinition>();

        [Tooltip("Empêche ce visiteur d'attaquer pendant la discussion (pour laisser le temps d'apprendre).")]
        public bool noTalkAttack = true;
    }

    /// <summary>Une étape : un message d'aide, éventuellement un visiteur, et ce qu'on attend du joueur.</summary>
    [Serializable]
    public class TutorialStep
    {
        [Tooltip("Message affiché dans la bulle d'aide.")]
        [TextArea(2, 5)] public string message;

        [Tooltip("Faire entrer un visiteur au début de l'étape.")]
        public bool spawnVisitor;

        public TutorialVisitor visitor = new TutorialVisitor();

        [Tooltip("Ce qu'on attend du joueur pour passer à l'étape suivante.")]
        public TutorialTrigger waitFor = TutorialTrigger.ClickOk;
    }

    /// <summary>
    /// Tutoriel du jour 1 (nouvelle partie) : une suite d'étapes éditables dans l'Inspector.
    /// Pendant le tutoriel, l'horloge est arrêtée ; à la fin, la journée continue normalement.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Tutoriel", fileName = "Tutorial")]
    public class TutorialDefinition : ScriptableObject
    {
        public List<TutorialStep> steps = new List<TutorialStep>();
    }
}
