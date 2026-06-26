using UnityEngine;

namespace TenYearGoHome.Data
{
    [CreateAssetMenu(menuName = "Ten Year Go Home/Passenger", fileName = "Passenger")]
    public sealed class PassengerDefinition : ScriptableObject
    {
        [SerializeField] private string id = "passenger";
        [SerializeField] private string displayName = "乘客";
        [SerializeField] private string shortLabel = "客";
        [SerializeField] private JourneyResourceSet passiveDeltaPerSecond;

        public string Id => id;
        public string DisplayName => displayName;
        public string ShortLabel => shortLabel;
        public JourneyResourceSet PassiveDeltaPerSecond => passiveDeltaPerSecond;
    }
}
