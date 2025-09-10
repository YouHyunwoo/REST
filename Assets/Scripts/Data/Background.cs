using System.Collections.Generic;
using UnityEngine;

namespace Desktop.Data
{
    [CreateAssetMenu(fileName = "BackgroundData", menuName = "Desktop/Data/Background", order = 1)]
    public class BackgroundData : ScriptableObject
    {
        [Header("Light Mode")]
        public string LightModeImageUrl;

        [Header("Dark Mode")]
        public string DarkModeImageUrl;
    }
}