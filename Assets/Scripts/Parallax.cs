using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Range(0.0f,1.0f)]
    public float strength;

    private float startingX;
    private float startingY;
    private Camera cam;
    private float strengthOffset = 0.9f;

    private void Awake()
    {
        cam = Camera.main;

        startingX = transform.localPosition.x;
        startingY = transform.localPosition.y;
    }


    private void LateUpdate()
    {
        float distanceX = (cam.transform.position.x + startingX) * (strengthOffset + strength * 0.1f);
        float distanceY = (cam.transform.position.y + startingY) * (strengthOffset + strength * 0.1f);

        transform.position = new Vector2(distanceX, distanceY);
    }
}