using UnityEngine;
using UnityEngine.UI;

public class PlayAgainButton : MonoBehaviour
{
    public void OnPlayAgain()
    {
        if (GameManager.Instance != null)
        {
            Debug.Log("Play Again button clicked");
            GameManager.Instance.PlayAgain();
        }
        else
        {
            Debug.LogError("GameManager instance not found!");
        }
    }
}
