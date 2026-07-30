using UnityEngine;

public class DemolitionistTrait : ITipTrait
{
    public Rocket rocket;

    private int bumpTip = 3;
    private float minDamage = 4;
    private bool isComplete = false;
    private int fareBonus = 0;

    public void Setup()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();

        if(rocket != null)
        {
            Debug.Log($"Found {rocket.gameObject.name}. Equip trait {this.GetType()}");
        }
    }

    public void Activate()
    {
        rocket.OnRocketTakeDamage += CheckCollision;
    }

    public void Deactivate()
    {
        rocket.OnRocketTakeDamage -= CheckCollision;
        Reset();
    }
    private void CheckCollision(float amount)
    {
        if(amount >= minDamage)
        {
            fareBonus += bumpTip;
        }
    }

    public bool IsCompleted()
    {
        isComplete = true;
        return isComplete;
    }

    public int GetFareBonus()
    {
        return fareBonus;
    }

    public void Reset()
    {
        isComplete = false;
        fareBonus = 0;
    }
}