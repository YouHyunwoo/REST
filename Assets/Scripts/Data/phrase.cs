using UnityEngine;

namespace Desktop.Data
{
    [CreateAssetMenu(fileName = "PhraseData", menuName = "Desktop/Data/Phrase", order = 1)]
    public class Phrase : ScriptableObject
    {
        public string[] phrases;
    }
}