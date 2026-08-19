using UnityEngine;

public class LocationPointer : MonoBehaviour
{
    public bool isOn {  get; private set; }

    [SerializeField] private GameObject pointer;
    [SerializeField] private GameObject arrow;
    [SerializeField] [Min(1)] private float closeRadiusOffset = 1;
    [SerializeField] private float borderOffset = 0.5f;


    private Vector3 target;
    private Camera cam;
    private bool isPointerOn;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void OnEnable()
    {
        Passenger.OnPassengerEnterShip += ActivatePointer;
    }

    private void OnDisable()
    {
        Passenger.OnPassengerEnterShip -= ActivatePointer;
    }

    private void ActivatePointer(Destination destination, Passenger passenger)
    {
        target = passenger.Info.ArriveAt.gameObject.transform.position + destination.offset;
        isPointerOn = true;
    }

    private void PlacePointer()
    {
        var camPos = cam.transform.position;
        var spot = ((camPos - target).normalized * closeRadiusOffset) + target;

        var leftCameraBorderX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x;
        var rightCameraBorderX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
        var topCameraBorderY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y;
        var bottomCameraBorderY = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y;

        if (spot.x > rightCameraBorderX)
        {
            spot.x = rightCameraBorderX - borderOffset;
        }
        else if (spot.x < leftCameraBorderX)
        {
            spot.x = leftCameraBorderX + borderOffset;
        }

        if (spot.y > topCameraBorderY)
        {
            spot.y = topCameraBorderY + borderOffset;
        }
        else if (spot.y < bottomCameraBorderY)
        {
            spot.y = bottomCameraBorderY - borderOffset;
        }

            pointer.transform.position = spot;
    }

    private void RotatePointer()
    {
        var facingDirection = (target - cam.transform.position).normalized;
        var rotZ = Quaternion.LookRotation(Vector3.forward, facingDirection);
        arrow.transform.rotation = Quaternion.Euler(0, 0, rotZ.eulerAngles.z);     
    }

    private void Update()
    {
        if (isPointerOn)
        {
            PlacePointer();
            RotatePointer();
        }
    }
}
