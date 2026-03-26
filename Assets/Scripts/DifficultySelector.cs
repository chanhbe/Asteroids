using UnityEngine;

public class DifficultySelector : MonoBehaviour
{
    public GameObject difficultyCanvas;

    public void OnEasy()
    {
        Debug.Log("Selected Easy difficulty");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetDifficulty(1.0f); // tự gọi StartGameInternal bên trong
        }
        if (difficultyCanvas != null) difficultyCanvas.SetActive(false);
    }

    public void OnMedium()
    {
        Debug.Log("Selected Medium difficulty");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetDifficulty(2.0f);
        }
        if (difficultyCanvas != null) difficultyCanvas.SetActive(false);
    }

    public void OnHard()
    {
        Debug.Log("Selected Hard difficulty");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetDifficulty(3.0f);
        }
        if (difficultyCanvas != null) difficultyCanvas.SetActive(false);
    }
}
