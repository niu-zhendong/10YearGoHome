using System.Collections.Generic;
using UnityEngine;

namespace TenYearGoHome.Data
{
    [CreateAssetMenu(menuName = "Ten Year Go Home/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Core Loop")]
        [SerializeField, Min(0.1f)] private float tickSeconds = 1f;
        [SerializeField, Min(1f)] private float baseKmPerTickAt80 = 5.2f;
        [SerializeField] private JourneyResourceSet baseDeltaPerTick = new JourneyResourceSet(-2.2f, -2.7f, 0f, 0f);
        [SerializeField, Range(40f, 160f)] private float defaultSpeedKmh = 80f;
        [SerializeField, Range(40f, 160f)] private float minSpeedKmh = 40f;
        [SerializeField, Range(40f, 160f)] private float maxSpeedKmh = 120f;

        [Header("Scoring")]
        [SerializeField, Range(0f, 100f)] private float successBaseScore = 45f;
        [SerializeField, Range(0f, 100f)] private float failureBaseScore = 15f;

        [Header("Content")]
        [SerializeField] private List<ChapterDefinition> chapters = new List<ChapterDefinition>();
        [SerializeField] private List<JourneyEventDefinition> globalEvents = new List<JourneyEventDefinition>();
        [SerializeField] private List<PlayerActionDefinition> playerActions = new List<PlayerActionDefinition>();

        public float TickSeconds => tickSeconds;
        public float BaseKmPerTickAt80 => baseKmPerTickAt80;
        public JourneyResourceSet BaseDeltaPerTick => baseDeltaPerTick;
        public float DefaultSpeedKmh => defaultSpeedKmh;
        public float MinSpeedKmh => minSpeedKmh;
        public float MaxSpeedKmh => maxSpeedKmh;
        public float SuccessBaseScore => successBaseScore;
        public float FailureBaseScore => failureBaseScore;
        public IReadOnlyList<ChapterDefinition> Chapters => chapters;
        public IReadOnlyList<JourneyEventDefinition> GlobalEvents => globalEvents;
        public IReadOnlyList<PlayerActionDefinition> PlayerActions => playerActions;
    }
}
