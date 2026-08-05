using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject memoryPrefab;

    public Vector2 arenaSize = new Vector2(20f, 20f);

    private int score = 0;

    private void Awake() {
        Instance = this;
    }
    void Start()
    {
        SpawnMemory();
    }

    public void CollectMemory() {
        score++;

        Debug.Log("Score: " + score);

        SpawnMemory();

        // Later:
        // Reset timer
        // Spawn fire
        // Increase difficulty
    }

    void SpawnMemory() {
        Vector3 position = new Vector3(
            Random.Range(-arenaSize.x, arenaSize.x),
            0,
            Random.Range(-arenaSize.y, arenaSize.y));

        Instantiate(memoryPrefab, position, Quaternion.identity);
    }
}
