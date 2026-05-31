using UnityEngine;
using UnityEngine.UI;

public class ScrollingBackgroundMono : MonoBehaviour
{
    [SerializeField] private RawImage background;
    [SerializeField] private Vector2 scrollDirection = new Vector2(0.05f, 0f);

    private void Awake()
    {
        if (background == null)
            background = GetComponent<RawImage>();
    }

    private void Update()
    {
        if (background == null)
            return;

        Rect uvRect = background.uvRect;

        uvRect.x += scrollDirection.x * Time.deltaTime;
        uvRect.y += scrollDirection.y * Time.deltaTime;

        background.uvRect = uvRect;
    }
}