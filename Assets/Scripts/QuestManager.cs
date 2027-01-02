using System.Collections;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    private int questThreshold = 3;
    private int passengerCount = 0;

    private int questChance = 50;
    private float questCheckIntervalSeconds = 2f;
    private float timer = 0f;

    private bool isQuestStarted = false;
    private bool isCarryingPassenger = false;

    private void OnEnable()
    {
        Passenger.OnCompletedArrival += IncreaseCount;
        Passenger.OnPassengerEnterShip += UpdateCarryingPassengerBool;
    }

    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= IncreaseCount;
        Passenger.OnPassengerEnterShip -= UpdateCarryingPassengerBool;
    }

    private void ResetQuest()
    {
        passengerCount = 0;
        timer = 0f;
        isQuestStarted = false;
    }

    private void RollForQuest()
    {
        if (Random.Range(0, 101) < questChance)
        {
            isQuestStarted = true;
            Debug.Log("Quest In Progress");
        }
    }

    private void UpdateCarryingPassengerBool(Passenger passenger, Destination destination)
    {
        isCarryingPassenger = true;
    }

    private void IncreaseCount(Passenger passenger, Destination destination)
    {
        isCarryingPassenger = false;

        if (passengerCount >= questThreshold) return;

        passengerCount++;
    }

    private void Update()
    {
        if(passengerCount >= questThreshold && !isQuestStarted && isCarryingPassenger)
        {
            timer += Time.deltaTime;
            Debug.Log(timer);

            if (timer >= questCheckIntervalSeconds * 60f)
            {
                timer = 0f;
                RollForQuest();
            }
        }
    }
}
