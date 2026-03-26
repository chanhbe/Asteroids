using UnityEngine;
using UnityEngine.UI; // Thêm directive để nhận diện Button

public class InfoButton : MonoBehaviour
{

    public GameManager gameManager; // Tham chiếu đến GameManager (dù không dùng trực tiếp)
    public GameObject infoPanel; // Gán trong Inspector

    public void OnInfo()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(true);
        }
    }
    public void OnClose()
    {
        if (infoPanel != null)
        {
            Debug.Log("Closing InfoPanel");
            infoPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("InfoPanel not assigned to InfoButton!");
        }
    }
}