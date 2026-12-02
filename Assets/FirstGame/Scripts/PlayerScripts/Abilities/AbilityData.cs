using UnityEngine;

namespace FirstGame.Players.Abilities
{
    [CreateAssetMenu(fileName = "AbilityData", menuName = "FirstGame/Ability Data")]
    public class AbilityData : ScriptableObject
    {
        [Header("Localization Keys")]
        [SerializeField] private string _nameKey;
        [SerializeField] private string _descriptionKey;

        [Header("Visuals")]
        [SerializeField] private Sprite _icon;

        public string NameKey => _nameKey;
        public string DescriptionKey => _descriptionKey;
        public Sprite Icon => _icon;
    }
}