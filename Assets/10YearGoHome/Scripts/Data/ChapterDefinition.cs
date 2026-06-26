using System.Collections.Generic;
using UnityEngine;

namespace TenYearGoHome.Data
{
    [CreateAssetMenu(menuName = "Ten Year Go Home/Chapter", fileName = "Chapter")]
    public sealed class ChapterDefinition : ScriptableObject
    {
        [SerializeField, Min(1)] private int year = 1;
        [SerializeField] private string title = "孤身上路";
        [SerializeField, TextArea(2, 4)] private string openingLine = "年关将近，导航亮起，回家的路开始了。";
        [SerializeField, Min(1f)] private float distanceKm = 100f;
        [SerializeField] private JourneyResourceSet startingResources = new JourneyResourceSet(100f, 100f, 100f, 80f);
        [SerializeField, Range(0f, 1f)] private float eventChancePerSecond = 0.05f;
        [SerializeField] private List<PassengerDefinition> passengers = new List<PassengerDefinition>();
        [SerializeField] private List<CargoDefinition> cargo = new List<CargoDefinition>();
        [SerializeField] private List<JourneyEventDefinition> extraEvents = new List<JourneyEventDefinition>();

        public int Year => year;
        public string Title => title;
        public string OpeningLine => openingLine;
        public float DistanceKm => distanceKm;
        public JourneyResourceSet StartingResources => startingResources;
        public float EventChancePerSecond => eventChancePerSecond;
        public IReadOnlyList<PassengerDefinition> Passengers => passengers;
        public IReadOnlyList<CargoDefinition> Cargo => cargo;
        public IReadOnlyList<JourneyEventDefinition> ExtraEvents => extraEvents;
    }
}
