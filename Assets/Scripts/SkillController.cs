using UnityEngine;
using UnityEngine.UI;

public class SkillController : MonoBehaviour
{
    public Button skillButton;
    public Image cooldownOverlay;
    public float cooldownTime = 10f;
    public int scorePerAlien = 15;

    private bool isCooldown = false;

    private void Start()
    {
        skillButton.onClick.AddListener(UseSkill);
        cooldownOverlay.fillAmount = 0f;
    }

    private void UseSkill()
    {
        if (isCooldown) return;

        Debug.Log("Skill used!");
        GameManager gm = Object.FindFirstObjectByType<GameManager>();

        StartCoroutine(Cooldown());
    }


    private System.Collections.IEnumerator Cooldown()
    {
        isCooldown = true;
        float time = 0f;
        cooldownOverlay.fillAmount = 1f;

        while (time < cooldownTime)
        {
            time += Time.deltaTime;
            cooldownOverlay.fillAmount = 1 - (time / cooldownTime);
            yield return null;
        }

        cooldownOverlay.fillAmount = 0f;
        isCooldown = false;
    }
}
