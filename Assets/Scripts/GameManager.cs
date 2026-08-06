using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject firePrefab;
    [SerializeField] private GameObject memoryPrefab;
    [SerializeField] private GameObject painfulMemoryPrefab;
    [SerializeField] private Transform ghost;

    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI gameOverScoreText;

    [Header("Corners")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform topRight;
    [SerializeField] private Transform bottomLeft;
    [SerializeField] private Transform bottomRight;

    [SerializeField] private Renderer ghostRenderer;
    private Material ghostMaterial;

    [SerializeField] private float maxTime = 10f;
    private float currentTime;

    private GameObject currentMemory;
    private GameObject currentPainMemory;
    private List<GameObject> fires = new List<GameObject>();

    private int points = 0;
    private int score = 0;

    private bool timerStarted = false;
    private bool gameOver = false;

    private void Awake() {
        Instance = this;
    }
    void Start()
    {
        gameOverUI.SetActive(false);
        ghostMaterial = ghostRenderer.material;
        currentTime = maxTime;
        SpawnMemory();
    }

    void Update() {

        if (gameOver)
            return;

        if (!timerStarted)
            return;

        currentTime -= Time.deltaTime;

        float percent = currentTime / maxTime;
        ghostMaterial.SetFloat("_Fade", percent);

        Debug.Log(currentTime);

        if (currentTime <= 0) {
            GameOver();
        }
    }
    public void StartTimer() {
        timerStarted = true;
    }

    public void CollectMemory(int scoreToAdd) {
        points++;
        score += scoreToAdd;

        scoreText.text = "Score: " + score.ToString();

        currentTime = maxTime;

        if (currentMemory != null)
            Destroy(currentMemory);

        if (currentPainMemory != null)
            Destroy(currentPainMemory);

        SpawnMemory();

        if (points>=1)
            SpawnPainfulMemory();

        SpawnFires();
    }

    void SpawnMemory() {
        Vector3 position = GetRandomSpawnPosition(3f);

        currentMemory = Instantiate(memoryPrefab, position, Quaternion.identity);
    }

    void SpawnPainfulMemory() {
        Vector3 position;

        do {
            position = GetRandomSpawnPosition(1f);

        } while (Vector3.Distance(position, currentMemory.transform.position) < 1f);

        currentPainMemory = Instantiate(painfulMemoryPrefab, position, Quaternion.identity);
    }

    Vector3 GetRandomSpawnPosition(float distanceFromGhost) {
        Vector3 pos;

        do {
            float t = Random.value;

            Vector3 left = Vector3.Lerp(bottomLeft.position, topLeft.position, t);
            Vector3 right = Vector3.Lerp(bottomRight.position, topRight.position, t);

            pos = Vector3.Lerp(left, right, Random.value);

        } while (Vector3.Distance(pos, ghost.position) < distanceFromGhost);

        return pos;
    }

    void SpawnFires() {
        foreach (GameObject fire in fires) {
            Destroy(fire);
        }

        fires.Clear();

        int fireCount = GetFireCount();

        //50% chance of spawning fires
        if (Random.value > 0.5f) {
            for (int i = 0; i < fireCount; i++) {
                Vector3 position;

                do {
                    position = GetRandomSpawnPosition(3f);

                } while (Vector3.Distance(position, currentPainMemory.transform.position) < 3f);

                GameObject fire = Instantiate(firePrefab, position, Quaternion.identity);

                fires.Add(fire);
            }
        }
    }

    public void GameOver() {

        if (gameOver)
            return;

        gameOver = true;
        gameOverScoreText.text = scoreText.text;
        scoreText.text = "";
        gameOverUI.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Retry() {

        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    int GetFireCount() {
        if (points < 3)
            return 0;

        return 1 + (points - 3) / 3;
    }
}
