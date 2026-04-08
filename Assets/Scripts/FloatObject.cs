using UnityEngine;

public class FloatObject : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float floatHeight = 50f; // UI needs bigger value (pixels)
    public float startOffset = 0f;

    private RectTransform rectTransform;
    private Vector2 startPos;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin((Time.time + startOffset) * floatSpeed) * floatHeight;

        rectTransform.anchoredPosition = new Vector2(startPos.x, newY);
    }
}