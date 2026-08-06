using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject firePrefab;
    [SerializeField] private GameObject memoryPrefab;
    [SerializeField] private Transform ghost;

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
    private List<GameObject> fires = new List<GameObject>();

    private int score = 0;

    private bool timerStarted = false;
    private bool gameOver = false;

    private void Awake() {
        Instance = this;
    }
    void Start()
    {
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

    public void CollectMemory() {
        score++;

        Debug.Log("Score: " + score);

        currentTime = maxTime;

        SpawnMemory();

        SpawnFires();

        // Later:
        // Increase difficulty
    }

    void SpawnMemory() {
        Vector3 position = GetRandomSpawnPosition();

        currentMemory = Instantiate(memoryPrefab, position, Quaternion.identity);
    }

    Vector3 GetRandomSpawnPosition() {
        Vector3 pos;

        do {
            float t = Random.value;

            Vector3 left = Vector3.Lerp(bottomLeft.position, topLeft.position, t);
            Vector3 right = Vector3.Lerp(bottomRight.position, topRight.position, t);

            pos = Vector3.Lerp(left, right, Random.value);

        } while (Vector3.Distance(pos, ghost.position) < 3f);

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
                    position = GetRandomSpawnPosition();

                } while (
                    Vector3.Distance(position, ghost.position) < 3f ||
                    Vector3.Distance(position, currentMemory.transform.position) < 3f
                );

                GameObject fire = Instantiate(firePrefab, position, Quaternion.identity);

                fires.Add(fire);
            }
        }
    }

    public void GameOver() {

        if (gameOver)
            return;

        gameOver = true;

        Debug.Log("Game Over");

        Time.timeScale = 0f;
    }

    int GetFireCount() {
        if (score < 3)
            return 0;

        return 1 + (score - 3) / 3;
    }
}
