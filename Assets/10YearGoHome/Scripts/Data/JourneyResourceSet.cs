using System;
using UnityEngine;

namespace TenYearGoHome.Data
{
    [Serializable]
    public struct JourneyResourceSet
    {
        [Range(-200f, 200f)] public float time;
        [Range(-200f, 200f)] public float fuel;
        [Range(-200f, 200f)] public float vehicleCondition;
        [Range(-200f, 200f)] public float mood;

        public static JourneyResourceSet Zero => new JourneyResourceSet();

        public JourneyResourceSet(float time, float fuel, float vehicleCondition, float mood)
        {
            this.time = time;
            this.fuel = fuel;
            this.vehicleCondition = vehicleCondition;
            this.mood = mood;
        }

        public static JourneyResourceSet operator +(JourneyResourceSet a, JourneyResourceSet b)
        {
            return new JourneyResourceSet(
                a.time + b.time,
                a.fuel + b.fuel,
                a.vehicleCondition + b.vehicleCondition,
                a.mood + b.mood);
        }

        public static JourneyResourceSet operator *(JourneyResourceSet value, float multiplier)
        {
            return new JourneyResourceSet(
                value.time * multiplier,
                value.fuel * multiplier,
                value.vehicleCondition * multiplier,
                value.mood * multiplier);
        }
    }
}
