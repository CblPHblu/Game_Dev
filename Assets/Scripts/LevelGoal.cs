using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] private string objectiveText = "Open the door and reach the exit";
    [SerializeField] private string winText = "Level complete";

    private bool completed;
    private GUIStyle labelStyle;
    private GUIStyle winStyle;

    public bool IsCompleted => completed;

    public void CompleteLevel()
    {
        if (completed)
        {
            return;
        }

        completed = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (!completed || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnGUI()
    {
        EnsureStyles();

        if (!completed)
        {
            GUI.Label(new Rect(20f, 20f, 520f, 32f), objectiveText, labelStyle);
            return;
        }

        Rect panel = new Rect(Screen.width * 0.5f - 220f, Screen.height * 0.5f - 70f, 440f, 140f);
        GUI.Box(panel, GUIContent.none);
        GUI.Label(new Rect(panel.x, panel.y + 28f, panel.width, 42f), winText, winStyle);
        GUI.Label(new Rect(panel.x, panel.y + 82f, panel.width, 28f), "Press R to restart", labelStyle);
    }

    private void EnsureStyles()
    {
        if (labelStyle != null)
        {
            return;
        }

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 18,
            normal = { textColor = Color.white }
        };

        winStyle = new GUIStyle(labelStyle)
        {
            fontSize = 32,
            fontStyle = FontStyle.Bold
        };
    }
}
