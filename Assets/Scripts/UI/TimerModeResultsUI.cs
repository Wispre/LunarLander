using TMPro;
using UnityEngine;

public class TimerModeResultsUI : MonoBehaviour
{
    [SerializeField] private TimeModeResultsTracker tracker;

    [Header("Text")]
    [SerializeField] private TMP_Text completedTripsValue;
    [SerializeField] private TMP_Text faresValue;
    [SerializeField] private TMP_Text tipsValue;
    [SerializeField] private TMP_Text totalValue;

    private void OnEnable()
    {
        completedTripsValue.text = tracker.completedTripsCount.ToString();
        faresValue.text = "$ " + tracker.faresCount.ToString();
        tipsValue.text = "$ " + tracker.tipsCount.ToString();
        totalValue.text = "$ " + tracker.totalGoldGeneratedCount.ToString();
    }
}
