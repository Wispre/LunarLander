using UnityEngine;
using UnityEngine.InputSystem;

public class HandleEndGame : MonoBehaviour
{
	public Rigidbody2D PlayerRB;
	public RocketMovement Movement;
	public PlayerInput PlayerIn;
    public GameObject InputCanvas;
    public GameTimer Timer;

    [Space(10)]
    public GameObject EndGameCanvas;

    private void Awake()
    {
        EndGameCanvas.SetActive(false);
    }

    private void OnEnable()
    {
        GameTimer.OnGameTimerFinished += ShowEndGame;
        Timer.StartTimer();
    }

    private void OnDisable()
    {
        GameTimer.OnGameTimerFinished -= ShowEndGame;
    }

    private void ShowEndGame()
    {
        PlayerRB.bodyType = RigidbodyType2D.Kinematic;
        Movement.enabled = false;
        PlayerIn.enabled = false;
        InputCanvas.SetActive(false);
    }
}