using System;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    public GameState currentGameState { get; private set; }
    public GameState previousGameState { get; private set; }
    public event Action OnGameStateUpdate;
    public event Action OnGameStateUpdateLate;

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
            OnGameStateUpdateLate?.Invoke();
        }
    }

    private void SetStateShipDestroyed()
    {
        SetGameStateWithEvent(GameState.ShipDestroyed);
    }

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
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
