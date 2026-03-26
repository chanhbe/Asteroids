using UnityEngine;
using System.Collections;

public enum GemType { Flask, Bomb, Heart }

public class Gem : MonoBehaviour
{
    public GemType gemType;
    public ParticleSystem explosionEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            switch (gemType)
            {
                case GemType.Flask:
                    GameManager.Instance.ActivateChemistryFlask();
                    break;

                case GemType.Bomb:
                    GameManager.Instance.TriggerBombEffect();
                    break;

                case GemType.Heart:
                    GameManager.Instance.AddLife();
                    break;
            }

            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }

            // Thông báo cho GemSpawner bắt đầu đếm lại 10s
            FindAnyObjectByType<GemSpawner>()?.NotifyGemCollected();

            Destroy(gameObject);
        }
    }
}
