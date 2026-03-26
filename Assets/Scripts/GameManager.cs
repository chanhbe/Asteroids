using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public Player player;
    public ParticleSystem explosion;
    public float respawnTime = 3.0f;
    public float respawnInvulnerabilityTime = 3.0f;
    public int lives = 3;
    public int score = 0;
    public float difficultyMultiplier = 1.0f;
    public int currentLevel = 1;
    public int scorePerAlien = 15;
    public SpriteRenderer playerRenderer;
    private Coroutine flaskCoroutine;

    [Header("UI Elements")]
    public Text livesText;
    public Text scoreText;
    public GameObject gameOverCanvas;
    public Text gameOverScoreText;
    public GameObject startCanvas;
    public GameObject hudCanvas;
    public AlienSpawner alienSpawner;
    public GameObject infoPanel;
    public GameObject difficultyCanvas;
    public Sprite[] backgrounds;

    [Header("Skill")]
    public GameObject skillButton;

    [Header("Gem")]
    public GemSpawner gemManager;

    public static GameManager Instance { get; private set; }
    private bool isGameStarted = false;
    private SpriteRenderer backgroundRenderer;

    public bool IsGameStarted => isGameStarted;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        GameObject bg = GameObject.Find("Background");
        if (bg == null)
        {
            bg = new GameObject("Background");
            backgroundRenderer = bg.AddComponent<SpriteRenderer>();
            bg.transform.SetParent(this.transform);
            bg.transform.localPosition = Vector3.zero;
            bg.transform.localScale = new Vector3(50f, 50f, 1f);
            int backgroundLayer = LayerMask.NameToLayer("Background");
            if (backgroundLayer >= 0 && backgroundLayer < 32)
                bg.layer = backgroundLayer;
            else
                Debug.LogWarning("Layer 'Background' not found or invalid. Using default layer.");
        }
        else
        {
            backgroundRenderer = bg.GetComponent<SpriteRenderer>();
        }

        if (backgroundRenderer == null)
        {
            Debug.LogError("Failed to initialize SpriteRenderer for Background!");
            return;
        }

        Camera.main.cullingMask |= 1 << LayerMask.NameToLayer("Background");

        Time.timeScale = 0f;
        if (startCanvas != null) startCanvas.SetActive(true);
        if (hudCanvas != null) hudCanvas.SetActive(false);
        if (difficultyCanvas != null) difficultyCanvas.SetActive(false);

        GameObject skillBtn = GameObject.Find("SkillButton");
        if (skillBtn != null) skillBtn.SetActive(false);
    }

    public void StartGame()
    {
        if (isGameStarted)
            return;

        if (startCanvas != null && difficultyCanvas != null)
        {
            Debug.Log("Showing difficulty selection");
            startCanvas.SetActive(false);
            difficultyCanvas.SetActive(true);
        }
    }


    public void SetDifficulty(float difficulty)
    {
        difficultyMultiplier = difficulty;
        currentLevel = (int)difficulty;
        StartGameInternal();
    }

    public void StartGameInternal()
    {
        if (!isGameStarted)
        {
            if (gemManager != null)
                StartCoroutine(gemManager.GemSpawnCycle());

            Debug.Log("Starting game with difficulty: " + difficultyMultiplier + " at Level " + currentLevel);
            isGameStarted = true;
            Time.timeScale = 1f;
            if (hudCanvas != null) hudCanvas.SetActive(true);
            if (player != null && !player.gameObject.activeSelf) player.gameObject.SetActive(true);
            if (alienSpawner != null) alienSpawner.StartSpawning(difficultyMultiplier);
            UpdateBackground();
            currentLevel++;

            GameObject skillBtn = GameObject.Find("SkillButton");
            if (skillBtn != null) skillBtn.SetActive(true);
        }
    }

    public void ActivateChemistryFlask()
    {
        StopCoroutine(nameof(FlaskRoutine)); // đảm bảo không chạy trồng
        StartCoroutine(FlaskRoutine());
    }

    private IEnumerator FlaskRoutine()
    {
        SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
        Color originalColor = renderer.color;

        // 1. Làm mờ + ignore alien
        renderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0.5f);
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Alien"), true);

        float duration = 10f;
        float blinkStart = 7f;
        float blinkInterval = 0.2f;

        float startTime = Time.time;
        float blinkTimer = 0f;
        bool isBlinking = false;

        while (Time.time - startTime < duration)
        {
            float elapsed = Time.time - startTime;

            if (elapsed > blinkStart)
            {
                isBlinking = true;
                blinkTimer += Time.deltaTime;
                if (blinkTimer >= blinkInterval)
                {
                    renderer.enabled = !renderer.enabled;
                    blinkTimer = 0f;
                }
            }

            yield return null;
        }

        // 3. Trả lại bình thường
        if (isBlinking) renderer.enabled = true;
        renderer.color = originalColor;
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Alien"), false);
    }


    public void TriggerBombEffect()
    {
        Alien[] aliens = Object.FindObjectsByType<Alien>(FindObjectsSortMode.None);
        foreach (Alien alien in aliens)
        {
            this.explosion.transform.position = alien.transform.position;
            this.explosion.Play();
            Destroy(alien.gameObject);
            this.score += 50;
        }
        UpdateUI();
    }

    public void AddLife()
    {
        this.lives++;
        UpdateUI();
    }

    public void PlayAgain()
    {
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(false);
            isGameStarted = false;
            Time.timeScale = 0f;

            // Hiển thị difficultyCanvas thay vì startCanvas
            if (difficultyCanvas != null) difficultyCanvas.SetActive(true);
            if (hudCanvas != null) hudCanvas.SetActive(false);
            if (skillButton != null) skillButton.SetActive(false);

            lives = 3;
            score = 0;
            currentLevel = 1;
            UpdateUI();

            // Reset player
            player.transform.position = Vector3.zero;
            player.gameObject.SetActive(true);

            // Xóa tất cả alien, gem hiện tại
            foreach (Alien alien in FindObjectsByType<Alien>(FindObjectsSortMode.None))
                Destroy(alien.gameObject);
            foreach (Gem gem in FindObjectsByType<Gem>(FindObjectsSortMode.None))
                Destroy(gem.gameObject);
        }
    }


    private void UpdateBackground()
    {
        if (backgrounds != null && backgrounds.Length > 0)
        {
            // Sử dụng currentLevel để chọn background, trừ 1 vì index bắt đầu từ 0
            int index = currentLevel - 1;
            if (index >= backgrounds.Length) index = backgrounds.Length - 1;
            if (index < 0) index = 0;

            if (backgroundRenderer != null)
            {
                backgroundRenderer.sprite = backgrounds[index];
                Debug.Log($"Setting background to: {backgrounds[index].name} at index {index} for level {currentLevel}");

                // Điều chỉnh scale theo index (giữ nguyên logic hiện tại)
                float scale = 50f;
                if (index == 0) scale = 3f;
                else if (index == 1 || index == 2) scale = 1f;
                backgroundRenderer.transform.localScale = new Vector3(scale, scale, 1f);

                backgroundRenderer.sortingOrder = -10;
                backgroundRenderer.color = Color.white;
            }
            else
            {
                Debug.LogError("SpriteRenderer is missing!");
            }
        }
        else
        {
            Debug.LogError("Backgrounds array is null or empty!");
        }
    }

    public void AlienDestroyed(Alien alien)
    {
        if (isGameStarted)
        {
            this.explosion.transform.position = alien.transform.position;
            this.explosion.Play();

            if (alien.size < 0.8f) score += 100;
            else if (alien.size < 1.2f) score += 50;
            else score += 25;

            UpdateUI();
        }
    }

    public void PlayerDied()
    {
        if (isGameStarted)
        {
            this.explosion.transform.position = player.transform.position;
            this.explosion.Play();
            lives--;
            UpdateUI();
            if (lives <= 0) GameOver();
            else Invoke(nameof(Respawn), respawnTime);
        }
    }

    private void Respawn()
    {
        if (isGameStarted)
        {
            player.transform.position = Vector3.zero;
            player.gameObject.layer = LayerMask.NameToLayer("Ignore Collisions");
            player.gameObject.SetActive(true);
            Invoke(nameof(TurnOnCollision), respawnInvulnerabilityTime);
        }
    }

    private void TurnOnCollision()
    {
        if (isGameStarted)
        {
            player.gameObject.layer = LayerMask.NameToLayer("Player");
        }
    }

    private void GameOver()
    {
        if (isGameStarted)
        {
            UpdateUI();
            Time.timeScale = 0f;
            if (gameOverCanvas != null)
            {
                gameOverCanvas.SetActive(true);
                if (gameOverScoreText != null) gameOverScoreText.text = $"Score: {score}";
            }

            if (skillButton != null) skillButton.SetActive(false);
        }
    }

    private void UpdateUI()
    {
        if (livesText != null) livesText.text = $"x{lives}";
        if (scoreText != null) scoreText.text = $"{score}";
    }
}
