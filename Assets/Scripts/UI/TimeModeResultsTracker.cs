using TMPro;
using UnityEngine;

public class TimeModeResultsTracker : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;

    public int completedTripsCount { get; private set; }
    public int faresCount { get; private set; }
    public int tipsCount { get; private set; }
    public int totalGoldGeneratedCount {  get; private set; }

    private void OnEnable()
    {
        Setup();
        mainPanel.SetActive(false);
        Passenger.OnCompletedArrival += UpdateCounts;
    }
    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= UpdateCounts;
    }

    private void UpdateCounts(Passenger passenger, Destination destination)
    {
        completedTripsCount++;
        faresCount += passenger.Info.Fare;
        tipsCount += passenger.Info.Trait.GetFareBonus();
    }

    private void Setup()
    {
        completedTripsCount = 0;
        faresCount = 0;
        tipsCount = 0;
        totalGoldGeneratedCount = 0;
    }
}
