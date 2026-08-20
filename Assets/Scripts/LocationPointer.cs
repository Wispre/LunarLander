using UnityEngine;

public class LocationPointer : MonoBehaviour
{
    public bool isOn {  get; private set; }

    [SerializeField] private GameObject worldPointer;
    [SerializeField] private GameObject uiPointer;
    [Space]
    [SerializeField] private GameObject pointer;
    [SerializeField] private GameObject arrow;
    [SerializeField] [Min(1)] private float closeRadiusOffset = 1.5f;
    [SerializeField] private float borderOffset = 0.5f;
    [SerializeField] private RectTransform locationPointerUI;
    [SerializeField] private RectTransform locationPointerArrow;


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
        worldPointer.SetActive(true);
        uiPointer.SetActive(true);

        target = passenger.Info.ArriveAt.gameObject.transform.position + destination.offset;
        isPointerOn = true;
    }

    private Vector3 PlacePointer()
    {
        var camPos = cam.transform.position;
        var spot = ((camPos - target).normalized * closeRadiusOffset) + target;

        var leftCameraBorderX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x;
        var rightCameraBorderX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x;
        var topCameraBorderY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y;
        var bottomCameraBorderY = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).y;

        if (spot.x > rightCameraBorderX - borderOffset)
        {
            spot.x = rightCameraBorderX - borderOffset;
        }
        else if (spot.x < leftCameraBorderX + borderOffset)
        {
            spot.x = leftCameraBorderX + borderOffset;
        }

        if (spot.y > topCameraBorderY - borderOffset)
        {
            spot.y = topCameraBorderY - borderOffset;
        }
        else if (spot.y < bottomCameraBorderY + borderOffset)
        {
            spot.y = bottomCameraBorderY + borderOffset;
        }
        
        pointer.transform.position = spot;

        return spot;
    }

    private void PlaceUIPointer(Vector3 spot, Quaternion rotation)
    {
        var spotForUI = cam.WorldToScreenPoint(spot);

        locationPointerUI.position = spotForUI;
        locationPointerArrow.rotation = rotation;
    }

    private Quaternion RotatePointer()
    {
        var facingDirection = (target - cam.transform.position).normalized;
        var rotZ = Quaternion.LookRotation(Vector3.forward, facingDirection);

        var finalRot = Quaternion.Euler(0, 0, rotZ.eulerAngles.z);
        arrow.transform.rotation = finalRot;
        
        return finalRot;
    }

    private void LateUpdate()
    {
        if (isPointerOn)
        {
            var locationPointerSpot = PlacePointer();
            var locationPointerRotation = RotatePointer();
            PlaceUIPointer(locationPointerSpot, locationPointerRotation);
        }
    }
}
