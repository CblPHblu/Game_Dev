using UnityEngine;

public class CrosshairDisplay : MonoBehaviour
{
    [SerializeField] private float size = 8f;
    [SerializeField] private float gap = 5f;
    [SerializeField] private float thickness = 2f;
    [SerializeField] private Color color = Color.white;

    private Texture2D pixel;

    private void Awake()
    {
        pixel = new Texture2D(1, 1);
        pixel.SetPixel(0, 0, Color.white);
        pixel.Apply();
    }

    private void OnGUI()
    {
        if (pixel == null)
        {
            return;
        }

        Color previousColor = GUI.color;
        GUI.color = color;

        float centerX = Screen.width * 0.5f;
        float centerY = Screen.height * 0.5f;

        DrawRect(centerX - gap - size, centerY - thickness * 0.5f, size, thickness);
        DrawRect(centerX + gap, centerY - thickness * 0.5f, size, thickness);
        DrawRect(centerX - thickness * 0.5f, centerY - gap - size, thickness, size);
        DrawRect(centerX - thickness * 0.5f, centerY + gap, thickness, size);

        GUI.color = previousColor;
    }

    private void DrawRect(float x, float y, float width, float height)
    {
        GUI.DrawTexture(new Rect(x, y, width, height), pixel);
    }
}
