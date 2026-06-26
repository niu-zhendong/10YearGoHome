using UnityEngine;

namespace TenYearGoHome.Data
{
    [CreateAssetMenu(menuName = "Ten Year Go Home/Player Action", fileName = "PlayerAction")]
    public sealed class PlayerActionDefinition : ScriptableObject
    {
        [SerializeField] private string id = "action";
        [SerializeField] private string displayName = "操作";
        [SerializeField, TextArea(2, 3)] private string feedback = "你做出了选择。";
        [SerializeField] private JourneyResourceSet effect;
        [SerializeField, Min(0f)] private float cooldownSeconds = 1.5f;

        public string Id => id;
        public string DisplayName => displayName;
        public string Feedback => feedback;
        public JourneyResourceSet Effect => effect;
        public float CooldownSeconds => cooldownSeconds;
    }
}
