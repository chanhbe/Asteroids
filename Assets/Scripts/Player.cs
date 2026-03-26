using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour
{
    public GameManager gameManager; // Tham chiếu trực tiếp tới GameManager
    public Bullet bulletPrefab;
    public float thrustSpeed = 1.0f;
    public float turnSpeed = 1.0f;
    private Rigidbody2D _rigidbody;
    private bool _thrusting;
    private float _turnDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        if (bulletPrefab == null) Debug.LogError("Bullet Prefab not assigned to Player!");
    }

    private void Update()
    {
        _thrusting = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            _turnDirection = 1.0f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            _turnDirection = -1.0f;
        }
        else
        {
            _turnDirection = 0.0f;
        }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) // Sử dụng GetKeyDown để tránh lặp
        {
            Debug.Log("Shoot input detected at position: " + this.transform.position);
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        if (_thrusting)
        {
            _rigidbody.AddForce(this.transform.up * this.thrustSpeed);
        }
        if (_turnDirection != 0.0f)
        {
            _rigidbody.AddTorque(_turnDirection * this.turnSpeed);
        }
    }

    private void Shoot()
    {
        if (bulletPrefab != null)
        {
            Debug.Log("Spawning bullet at: " + this.transform.position + ", rotation: " + this.transform.rotation.eulerAngles);
            Bullet bullet = Instantiate(bulletPrefab, this.transform.position, this.transform.rotation);
            Vector2 direction =  this.transform.right;
            bullet.Project(direction);
        }
        else
        {
            Debug.LogError("Bullet Prefab is null, cannot shoot!");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Alien")
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = 0.0f;
            this.gameObject.SetActive(false);
            if (gameManager != null)
            {
                gameManager.PlayerDied();
            }
            else
            {
                Debug.LogError("GameManager not assigned to Player!");
            }
        }
    }

    public IEnumerator EnableGhostMode()
    {
        gameObject.layer = LayerMask.NameToLayer("Ignore Collisions");
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        sr.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);

        float duration = 10f;
        while (duration > 0)
        {
            duration -= Time.deltaTime;
            if (duration <= 3f)
            {
                sr.enabled = Mathf.FloorToInt(Time.time * 5f) % 2 == 0;
            }
            yield return null;
        }

        sr.enabled = true;
        sr.color = originalColor;
        gameObject.layer = LayerMask.NameToLayer("Player");
    }

}