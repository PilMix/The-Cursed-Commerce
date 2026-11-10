using UnityEngine;

namespace CursedCommerce.Config
{
    /// <summary>Horaires et rythme d'une journée de boutique.</summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Settings + "Journée", fileName = "DaySchedule")]
    public class DayScheduleConfig : ScriptableObject
    {
        [Header("Rythme")]
        [Tooltip("Durée réelle, en secondes, d'une heure de jeu pendant l'ouverture de la boutique. " +
                 "45 s → une journée de boutique (10 h) dure 7 min 30.")]
        [Min(1f)] public float realSecondsPerGameHour = 45f;

        [Tooltip("Pas d'affichage de l'horloge, en minutes de jeu (10 → 10h00, 10h10, 10h20…).")]
        [Range(1, 60)] public int clockDisplayStepMinutes = 10;

        [Header("Horaires (heures de jeu, de 0 à 24)")]
        [Tooltip("Heure d'ouverture le matin.")]
        [Range(0, 24)] public int morningOpeningHour = 8;

        [Tooltip("Heure de fermeture pour la pause de midi. La porte se ferme, les clients présents finissent.")]
        [Range(0, 24)] public int morningClosingHour = 12;

        [Tooltip("Heure de réouverture après la pause.")]
        [Range(0, 24)] public int afternoonOpeningHour = 14;

        [Tooltip("Heure de fermeture du soir. La porte se ferme, les clients présents finissent, puis vient la nuit.")]
        [Range(0, 24)] public int afternoonClosingHour = 20;

        [Header("Durée de la partie")]
        [Tooltip("Nombre de journées à tenir pour gagner (1 mois = 30).")]
        [Min(1)] public int daysToWin = 30;

        private void OnValidate()
        {
            if (!(morningOpeningHour < morningClosingHour
                  && morningClosingHour <= afternoonOpeningHour
                  && afternoonOpeningHour < afternoonClosingHour))
            {
                Debug.LogError($"[{name}] Horaires incohérents : il faut ouverture matin < fermeture matin " +
                               "≤ ouverture après-midi < fermeture soir.", this);
            }
        }
    }
}
