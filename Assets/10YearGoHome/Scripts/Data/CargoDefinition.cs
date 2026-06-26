using UnityEngine;

namespace TenYearGoHome.Data
{
    [CreateAssetMenu(menuName = "Ten Year Go Home/Cargo", fileName = "Cargo")]
    public sealed class CargoDefinition : ScriptableObject
    {
        [SerializeField] private string id = "cargo";
        [SerializeField] private string displayName = "年货";
        [SerializeField, Min(0f)] private float weight = 1f;
        [SerializeField] private JourneyResourceSet passiveDeltaPerSecond;

        public string Id => id;
        public string DisplayName => displayName;
        public float Weight => weight;
        public JourneyResourceSet PassiveDeltaPerSecond => passiveDeltaPerSecond;
    }
}
