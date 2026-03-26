using UnityEngine;
using System;

public class TrackingBullet : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    public int scorePerAlien = 15;
    public Action OnHitAlien;

    public void SetTarget(Transform t)
    {
        target = t;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Alien alien = other.GetComponent<Alien>();
        if (alien != null)
        {
            OnHitAlien?.Invoke();
            Destroy(gameObject); // huỷ viên đạn
        }
    }

}
