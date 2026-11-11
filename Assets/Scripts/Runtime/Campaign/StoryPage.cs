using System;
using UnityEngine;

namespace CursedCommerce.Campaign
{
    /// <summary>Une page de l'histoire : un texte et, si on veut, une illustration au-dessus.</summary>
    [Serializable]
    public class StoryPage
    {
        [Tooltip("Texte de la page (affiché lettre par lettre).")]
        [TextArea(3, 8)] public string text = "";

        [Tooltip("Illustration facultative au-dessus du texte (ex. 320×120).")]
        public Sprite image;
    }
}
