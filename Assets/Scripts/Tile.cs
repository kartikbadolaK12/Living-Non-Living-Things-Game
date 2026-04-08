using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    public int id;
    public bool isRemoved = false;

    private Image img;
    private Color originalColor;

    // ⭐ SELECT COLOR (change if you want)
    public Color selectedColor = new Color(0.6f, 0.9f, 1f);
    public Color correctColor = Color.green;
public Color wrongColor = Color.red;

    void Awake()
    {
        img = GetComponent<Image>();
        originalColor = img.color;
    }

    public void OnClick()
    {
        if (isRemoved) return;
        if (IsBlocked()) return;

        GameManager.Instance.SelectTile(this);
    }
public void ShowCorrect()
{
    img.color = correctColor;
}

public void ShowWrong()
{
    img.color = wrongColor;
}
    // ⭐ HIGHLIGHT
    public void Select()
    {
        img.color = selectedColor;
    }

    // ⭐ RESET COLOR
    public void ResetTile()
    {
        img.color = originalColor;
    }

    public bool IsBlocked()
    {
        if (GameManager.Instance.levelTop.Contains(this))
            return false;

        if (GameManager.Instance.levelMiddle.Contains(this))
        {
            int i = GameManager.Instance.levelMiddle.IndexOf(this);
            var topTile = GameManager.Instance.levelTop[i];

            if (topTile != null && !topTile.isRemoved)
                return true;
        }

        if (GameManager.Instance.levelBottom.Contains(this))
        {
            int i = GameManager.Instance.levelBottom.IndexOf(this);

            var midTile = GameManager.Instance.levelMiddle[i];
            var topTile = GameManager.Instance.levelTop[i];

            if ((midTile != null && !midTile.isRemoved) ||
                (topTile != null && !topTile.isRemoved))
                return true;
        }

        return false;
    }
}