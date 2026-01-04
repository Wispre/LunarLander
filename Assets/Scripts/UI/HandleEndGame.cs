using UnityEngine;
using UnityEngine.InputSystem;

public class HandleEndGame : MonoBehaviour
{
	public Rigidbody2D PlayerRB;
	public RocketMovement Movement;
	public PlayerInput PlayerIn;
    public GameObject InputCanvas;
    public GameTimer Timer;
    [SerializeField] private GameObject EndGameUI;

    [Space(10)]
    public GameObject EndGameCanvas;

    private void Awake()
    {
        EndGameCanvas.SetActive(false);
    }

    private void Start()
    {
        RocketStats.Instance.OnHealthDepleted += RocketStats_OnHealthDepleted;
    }

    private void RocketStats_OnHealthDepleted()
    {
        ShowEndGame();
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
        PlayerRB.gameObject.SetActive(false);

        InputCanvas.SetActive(false);
        EndGameUI.SetActive(true);
        
    }
}