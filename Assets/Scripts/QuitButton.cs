using UnityEngine;
using UnityEngine.UI;

public class QuitButton : MonoBehaviour
{
    public GameManager gameManager; // Tham chiếu đến GameManager
    public void OnQuit()
    {
        Debug.Log("Quitting game");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}