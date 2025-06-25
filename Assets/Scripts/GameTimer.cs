using System;
using System.Collections;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
	public static event Action OnGameTimerFinished;

	private float MaxGameTime = 180f;

	public void StartTimer()
	{
		StartCoroutine(TimerCountdown());
	}

	IEnumerator TimerCountdown()
	{
		var timer = MaxGameTime;

		while(timer > 0)
		{
			timer -= Time.deltaTime;
			yield return null;
		}

		OnGameTimerFinished?.Invoke();
	}
}
