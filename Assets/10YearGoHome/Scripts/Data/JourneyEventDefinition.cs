using UnityEngine;

namespace TenYearGoHome.Data
{
    [CreateAssetMenu(menuName = "Ten Year Go Home/Journey Event", fileName = "JourneyEvent")]
    public sealed class JourneyEventDefinition : ScriptableObject
    {
        [SerializeField] private string id = "event";
        [SerializeField, TextArea(2, 4)] private string message = "路上发生了一点状况。";
        [SerializeField] private JourneyResourceSet instantEffect;
        [SerializeField, Range(0f, 10f)] private float weight = 1f;
        [SerializeField, Min(1)] private int unlockYear = 1;
        [SerializeField] private PassengerDefinition requiredPassenger;

        public string Id => id;
        public string Message => message;
        public JourneyResourceSet InstantEffect => instantEffect;
        public float Weight => Mathf.Max(0f, weight);
        public int UnlockYear => Mathf.Max(1, unlockYear);
        public PassengerDefinition RequiredPassenger => requiredPassenger;
    }
}
