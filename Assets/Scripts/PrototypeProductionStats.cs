using UnityEngine;

/// <summary>
/// Session production counters. A wheel is counted when it passes roller inspection
/// and starts travelling off the production line.
/// </summary>
public static class PrototypeProductionStats
{
    public static int ProducedWheels { get; private set; }
    public static float SessionStartedAt { get; private set; }
    public static float LastProducedAt { get; private set; }
    public static int DefectiveWheels { get; private set; }
    public static int Score { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetSession()
    {
        ProducedWheels = 0;
        SessionStartedAt = Time.time;
        LastProducedAt = SessionStartedAt;
        DefectiveWheels = 0;
        Score = 0;
    }

    public static void RegisterProducedWheel()
    {
        ProducedWheels++;
        Score += 10;
        LastProducedAt = Time.time;
    }

    public static void RegisterDefectiveWheel()
    {
        DefectiveWheels++;
        Score -= 10;
    }

    public static void RegisterDirectorShout()
    {
        Score -= 10;
    }

    public static float AverageWheelsPerMinute
    {
        get
        {
            float elapsedMinutes = Mathf.Max((Time.time - SessionStartedAt) / 60f, 1f / 60f);
            return ProducedWheels / elapsedMinutes;
        }
    }

    public static float SecondsSinceLastProducedWheel => Mathf.Max(0f, Time.time - LastProducedAt);
}
