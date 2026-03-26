using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillManager : MonoBehaviour
{
    [Header("Skill Settings")]
    public Button skillButton;
    public Image cooldownOverlay;
    public float cooldownTime = 10f;
    public GameObject trackingBulletPrefab;
    public Transform playerTransform;
    public ParticleSystem explosion;
    public int scorePerAlien = 15;

    private float cooldownTimer = 0f;
    private bool isOnCooldown = false;

    void Update()
    {
        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            cooldownOverlay.fillAmount = cooldownTimer / cooldownTime;

            if (cooldownTimer <= 0f)
            {
                isOnCooldown = false;
                skillButton.interactable = true;
                cooldownOverlay.fillAmount = 0f;
            }
        }
    }

    public void UseSkill()
    {
        if (isOnCooldown) return;

        Alien[] aliens = FindObjectsByType<Alien>(FindObjectsSortMode.None);

        int bulletsToFire = Mathf.Min(5, aliens.Length);

        for (int i = 0; i < bulletsToFire; i++)
        {
            Alien alien = aliens[i];
            if (alien == null) continue;

            GameObject bulletGO = Instantiate(trackingBulletPrefab, playerTransform.position, Quaternion.identity);
            TrackingBullet tb = bulletGO.GetComponent<TrackingBullet>();
            if (tb != null)
            {
                tb.SetTarget(alien.transform);
                tb.OnHitAlien += () =>
                {
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.AlienDestroyed(alien);
                    }

                    if (alien != null)
                    {
                        alien.DestroyAlien(); // Nếu bạn có thêm logic xoá riêng
                    }
                };

            }
        }

        // Bắt đầu cooldown
        isOnCooldown = true;
        cooldownTimer = cooldownTime;
        skillButton.interactable = false;
        cooldownOverlay.fillAmount = 1f;
    }
}
