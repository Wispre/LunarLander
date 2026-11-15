using UnityEngine;
using UnityEngine.UI;

public class ColorChange : MonoBehaviour
{
    public Image img;

    public void ChangeColorNow()
    {
        img.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
    }
}
