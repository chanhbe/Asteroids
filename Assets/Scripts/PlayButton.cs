using UnityEngine;

public class PlayButton : MonoBehaviour
{
    public GameObject difficultyCanvas;
    public GameObject startCanvas;

    public void OnPlay()
    {
        Debug.Log("Play button pressed.");

        if (difficultyCanvas != null)
        {
            difficultyCanvas.SetActive(true);
            Debug.Log("Difficulty canvas set active");
        }
        else
        {
            Debug.LogWarning("Difficulty canvas is null!");
        }

        if (startCanvas != null)
        {
            startCanvas.SetActive(false);
        }
    }

}
