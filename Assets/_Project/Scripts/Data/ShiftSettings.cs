using UnityEngine;

namespace RushHourKitchen
{
    /// <summary>
    /// Tuning values for a single rush-hour shift.
    /// </summary>
    [CreateAssetMenu(fileName = "ShiftSettings", menuName = "Rush Hour Kitchen/Shift Settings")]
    public class ShiftSettings : ScriptableObject
    {
        private const float DefaultShiftDurationSeconds = 300f;
        private const int DefaultMaxCustomers = 12;
        private const float DefaultMaxPatienceSeconds = 60f;
        private const float DefaultTipMultiplier = 0.2f;

        private const float CurveStartTime = 0f;
        private const float CurvePeakTime = 0.5f;
        private const float CurveEndTime = 1f;
        private const float QuietSpawnIntervalSeconds = 12f;
        private const float RushSpawnIntervalSeconds = 4f;
        private const float WindDownSpawnIntervalSeconds = 10f;
        private const float MinimumSpawnIntervalSeconds = 0.5f;

        [Header("Shift")]
        [Tooltip("Length of one shift in seconds.")]
        [SerializeField, Min(1f)] private float shiftDurationSeconds = DefaultShiftDurationSeconds;

        [Header("Customers")]
        [Tooltip("Seconds between customer spawns. X = normalized shift time (0-1), Y = interval in seconds. Dip mid-shift for the rush.")]
        [SerializeField] private AnimationCurve spawnIntervalCurve = new AnimationCurve(
            new Keyframe(CurveStartTime, QuietSpawnIntervalSeconds),
            new Keyframe(CurvePeakTime, RushSpawnIntervalSeconds),
            new Keyframe(CurveEndTime, WindDownSpawnIntervalSeconds));

        [Tooltip("Maximum customers in the restaurant at once.")]
        [SerializeField, Min(1)] private int maxCustomers = DefaultMaxCustomers;

        [Tooltip("Seconds a customer will wait at any stage before walking out.")]
        [SerializeField, Min(1f)] private float maxPatienceSeconds = DefaultMaxPatienceSeconds;

        [Header("Scoring")]
        [Tooltip("Fraction of the bill paid as a tip for perfect service (0.2 = 20%).")]
        [SerializeField, Min(0f)] private float tipMultiplier = DefaultTipMultiplier;

        /// <summary>Length of one shift in seconds.</summary>
        public float ShiftDurationSeconds => shiftDurationSeconds;

        /// <summary>Maximum customers in the restaurant at once.</summary>
        public int MaxCustomers => maxCustomers;

        /// <summary>Seconds a customer will wait at any stage before walking out.</summary>
        public float MaxPatienceSeconds => maxPatienceSeconds;

        /// <summary>Fraction of the bill paid as a tip for perfect service.</summary>
        public float TipMultiplier => tipMultiplier;

        /// <summary>
        /// Returns the seconds to wait before the next customer spawn.
        /// </summary>
        /// <param name="normalizedShiftTime">Elapsed shift time from 0 (start) to 1 (end).</param>
        public float GetSpawnInterval(float normalizedShiftTime)
        {
            float clampedTime = Mathf.Clamp01(normalizedShiftTime);
            return Mathf.Max(MinimumSpawnIntervalSeconds, spawnIntervalCurve.Evaluate(clampedTime));
        }
    }
}
