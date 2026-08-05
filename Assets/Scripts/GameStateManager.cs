using System;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public GameState currentGameState { get; private set; }
    public GameState previousGameState { get; private set; }
    public event Action OnGameStateUpdate;

    [SerializeField] private Rocket rocket;

    public bool SetGameState(GameState state)
    {
        if (state == currentGameState) return false;

        previousGameState = currentGameState;
        currentGameState = state;
        return true;
    }

    public void SetGameStateWithEvent(GameState state)
    {
        if (SetGameState(state))
        {
            OnGameStateUpdate?.Invoke();
        }
    }

    private void SetStateShipDestroyed()
    {
        SetGameStateWithEvent(GameState.ShipDestroyed);
    }

    private void OnEnable()
    {
        rocket.OnRocketDestroyed += SetStateShipDestroyed;
    }

    private void OnDisable()
    {
        rocket.OnRocketDestroyed -= SetStateShipDestroyed;
    }
}

public enum GameState
{
    Casual,
    Timer,
    ShipDestroyed,
    DestroyedShipTeleportedBack
}
