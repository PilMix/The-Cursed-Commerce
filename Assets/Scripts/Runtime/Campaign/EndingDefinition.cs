using System.Collections.Generic;
using CursedCommerce.Config;
using CursedCommerce.Core;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>
    /// Une fin de campagne, choisie selon les choix du joueur. La campagne essaie ses fins dans l'ordre et prend la
    /// première dont toutes les conditions sont remplies. Créer = Create > Cursed Commerce > Fin de campagne.
    /// </summary>
    [CreateAssetMenu(menuName = AssetMenuPaths.Root + "Fin de campagne", fileName = "Ending_")]
    public class EndingDefinition : ScriptableObject
    {
        [Tooltip("Titre et message de l'écran de fin.")]
        public EndingText screen = new EndingText("LE BAIL EST ROMPU", "");

        [Tooltip("Pages d'histoire montrées avant l'écran de fin.")]
        public List<StoryPage> pages = new List<StoryPage>();

        [Header("Conditions (toutes doivent être remplies)")]
        [Tooltip("Au moins ce nombre d'objets maudits vendus à Givre & Fils (0 = pas de condition).")]
        [Min(0)] public int minSoldToRival;

        [Tooltip("Au plus ce nombre d'objets maudits vendus à Givre & Fils (-1 = pas de condition).")]
        public int maxSoldToRival = -1;

        [Tooltip("Au moins ce nombre de lettres d'Armand trouvées.")]
        [Min(0)] public int minLettersFound;

        [Tooltip("Au plus ce nombre d'innocents abattus (-1 = pas de condition).")]
        public int maxInnocentsKilled = -1;

        public bool Matches(RunState state)
        {
            if (state.soldToRival < minSoldToRival) return false;
            if (maxSoldToRival >= 0 && state.soldToRival > maxSoldToRival) return false;
            if (state.foundLetterIds.Count < minLettersFound) return false;
            if (maxInnocentsKilled >= 0 && state.innocentsKilled > maxInnocentsKilled) return false;
            return true;
        }
    }
}
