using System.Collections.Generic;
using UnityEngine;

public class LocationPointer : MonoBehaviour
{
    public bool isOn {  get; private set; }

    [SerializeField] private GameObject worldPointer;
    [SerializeField] private SpriteRenderer[] worldPointerSpriteRenderers = new SpriteRenderer[2];
    [Space]
    [SerializeField] private GameObject uiPointer;
    [Space]
    [SerializeField] private GameObject pointer;
    [SerializeField] private GameObject arrow;
    [SerializeField] [Min(1)] private float closeRadiusOffset = 1.5f;
    [SerializeField] private float borderOffset = 0.5f;
    [SerializeField] private RectTransform locationPointerUI;
    [SerializeField] private CanvasGroup locationPointerCanvasGroupUI;
    [SerializeField] private RectTransform locationPointerArrow;
    [Space]
    [SerializeField] private Rocket rocket;

    private Passenger currentPassenger;
    private float uiCanvasGroupMaxTransparency;


    private Vector3 target;
    private Camera cam;
    private bool isPointerOn;

    private void Awake()
    {
        cam = Camera.main;
        uiCanvasGroupMaxTransparency = locationPointerCanvasGroupUI.alpha;
        worldPointerSpriteRenderers = worldPointer.GetComponentsInChildren<SpriteRenderer>(true);
        worldPointer.SetActive(false);
        uiPointer.SetActive(false);
    }

    private void OnEnable()
    {
        Passenger.OnPassengerEnterShip += ActivatePointer;
        Passenger.OnCompletedArrival += DeactivatePointer;
        Passenger.OnEjectStarted += DeactivatePointer;
    }

    private void OnDisable()
    {
        Passenger.OnPassengerEnterShip -= ActivatePointer;
        Passenger.OnCompletedArrival -= DeactivatePointer;
        Passenger.OnEjectStarted -= DeactivatePointer;
    }

    private void ActivatePointer(Passenger passenger, Destination destination)
    {
        worldPointer.SetActive(true);
        uiPointer.SetActive(true);

        target = passenger.Info.ArriveAt.gameObject.transform.position + destination.offset;
        isPointerOn = true;
        currentPassenger = passenger;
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

    private void UpdateTransparency()
    {
        var distance = Vector3.Distance(currentPassenger.Info.ArriveAt.transform.position, rocket.transform.position);

        if(distance < 2f)
        {
            locationPointerCanvasGroupUI.alpha = 0f;

            for (int i = 0; i < worldPointerSpriteRenderers.Length; i++)
            {
                var sr = worldPointerSpriteRenderers[i];
                Color col = sr.color;
                col.a = 0f;
                sr.color = col;
            }
        }
        else if(distance > 5f)
        {
            locationPointerCanvasGroupUI.alpha = uiCanvasGroupMaxTransparency;

            foreach(SpriteRenderer sr in worldPointerSpriteRenderers)
            {
                Color col = sr.color;
                col.a = 1f;
                sr.color = col;
            }
        }
        else
        {
            var range = Mathf.InverseLerp(2f, 5f, distance);
            var canvasGroupTransparency = Mathf.Lerp(0f, uiCanvasGroupMaxTransparency, range);

            locationPointerCanvasGroupUI.alpha = canvasGroupTransparency;

            foreach (SpriteRenderer sr in worldPointerSpriteRenderers)
            {
                Color col = sr.color;
                col.a = range;
                sr.color = col;
            }
        }
    }

    private void DeactivatePointer(Passenger passenger, Destination destination)
    {
        isPointerOn = false;
        currentPassenger = null;
        worldPointer.SetActive(false);
        uiPointer.SetActive(false);
    }

    private void DeactivatePointer(Passenger passenger)
    {
        DeactivatePointer(passenger, null);
    }

    private void LateUpdate()
    {
        if (isPointerOn)
        {
            UpdateTransparency();
            var locationPointerSpot = PlacePointer();
            var locationPointerRotation = RotatePointer();
            PlaceUIPointer(locationPointerSpot, locationPointerRotation);
        }
    }
}
