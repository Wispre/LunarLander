using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Range(0.0f,1.0f)]
    public float Strength;

    private float startingX;
    private float startingY;
    private Camera cam;
    private float strengthOffset = 0.9f;

    private void Awake()
    {
        this.cam = Camera.main;

        this.startingX = this.transform.localPosition.x;
        this.startingY = this.transform.localPosition.y;
    }

    private void LateUpdate()
    {
        float distanceX = (this.cam.transform.position.x + this.startingX) * (this.strengthOffset + this.Strength * 0.1f);
        float distanceY = (this.cam.transform.position.y + this.startingY) * (this.strengthOffset + this.Strength * 0.1f);

        this.transform.position = new Vector2(distanceX, distanceY);
    }
}