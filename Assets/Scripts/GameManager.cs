using System.Collections;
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
    [SerializeField] private GameObject ghost;
    [SerializeField] private GhostMovement ghostMovement;

    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject youWonUI;
    [SerializeField] private GameObject instructions2UI;
    [SerializeField] private GameObject instructions3UI;
    [SerializeField] private GameObject bludTalkUI;
    [SerializeField] private GameObject bludTalk2UI;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI gameOverScoreText;
    [SerializeField] private TextMeshProUGUI gameOverMessageText;
    [SerializeField] private TextMeshProUGUI youWonScoreText;
    [SerializeField] private TextMeshProUGUI youWonMessageText;
    [SerializeField] private TextMeshProUGUI youWonMessageSubtext;

    [Header("Corners")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform topRight;
    [SerializeField] private Transform bottomLeft;
    [SerializeField] private Transform bottomRight;

    [SerializeField] private AudioSource musicSource;
    private AudioSource sfxSource;

    [SerializeField] private AudioClip goodMemorySFX;
    [SerializeField] private AudioClip painfulMemorySFX;
    [SerializeField] private AudioClip fireDeathSFX;

    [SerializeField] private Renderer ghostRenderer;
    private Material ghostMaterial;

    [SerializeField] private float maxTime = 10f;
    private float currentTime;

    private GameObject currentMemory;
    private GameObject currentPainMemory;
    private List<GameObject> fires = new List<GameObject>();

    private int points = 0;
    private int score = 0;
    private int hiddenScore = 0;

    private bool timerStarted = false;
    private bool gameOver = false;

    [SerializeField] 
    private string[] fireDeathMessages = {
        "Blud became ghost BBQ",
        "Blud got flame-grilled",
        "Blud got cooked"
    };

    [SerializeField]
    private string[] voidDeathMessages = {
        "Blud was lost in the void",
        "Blud took the wrong exit",
        "Blud forgot where the void ends",
        "Blud drifted into another dimension",
        "Blud went to the after-afterlife"
    };

    [SerializeField]
    private string[] fadeDeathMessages = {
        "Blud forgot who he was",
        "Blud faded into nothing",
        "Blud ran out of memories"
    };

    private void Awake() {
        Instance = this;
        sfxSource = GetComponent<AudioSource>();
    }
    void Start()
    {
        gameOverUI.SetActive(false);
        youWonUI.SetActive(false);
        instructions2UI.SetActive(false);
        instructions3UI.SetActive(false);
        bludTalkUI.SetActive(false);
        bludTalk2UI.SetActive(false);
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

        musicSource.volume = Mathf.Lerp(0.1f, 0.5f, percent);

        if (currentTime <= 0) {
            GameOver(1);
        }
    }
    public void StartTimer() {
        timerStarted = true;
    }

    public void CollectMemory(bool isPainfulMemory) {
        points++;

        if (points >= 1 && points < 3) {
            instructions2UI.SetActive(true);
        } else {
            instructions2UI.SetActive(false);
        }

        if (points >= 3 && points < 5) {
            instructions3UI.SetActive(true);
        } else {
            instructions3UI.SetActive(false);
        }

        if (points >= 10 && points < 12) {
            bludTalkUI.SetActive(true);
        } else {
            bludTalkUI.SetActive(false);
        }

        if (points >= 20 && points < 22) {
            bludTalk2UI.SetActive(true);
        } else {
            bludTalk2UI.SetActive(false);
        }

        if (isPainfulMemory) {
            sfxSource.PlayOneShot(painfulMemorySFX);
            score += 20;
            hiddenScore--;
        } else {
            sfxSource.PlayOneShot(goodMemorySFX);
            score += 50;
            hiddenScore++;
        }
        Debug.Log("Hidden Score: " + hiddenScore);
        scoreText.text = "Score: " + score.ToString();

        currentTime = maxTime;

        if (currentMemory != null)
            Destroy(currentMemory);

        if (currentPainMemory != null)
            Destroy(currentPainMemory);

        if (points >= 30) {
            Debug.Log("You Won!");
            YouWon();
            return;
        }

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

        } while (Vector3.Distance(pos, ghost.transform.position) < distanceFromGhost);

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

    public void GameOver(int typeOfDeath) {

        if (gameOver)
            return;

        gameOver = true;
        gameOverScoreText.text = scoreText.text;
        scoreText.text = "";
        instructions2UI.SetActive(false);
        instructions3UI.SetActive(false);
        bludTalkUI.SetActive(false);
        bludTalk2UI.SetActive(false);

        switch (typeOfDeath) {
            case 1: gameOverMessageText.text = fadeDeathMessages[Random.Range(0, fadeDeathMessages.Length)];
                break;
            case 2:
                ghostMovement.StopMovement();
                StartCoroutine(FireDeathCoroutine());
                return;
            case 3: gameOverMessageText.text = voidDeathMessages[Random.Range(0, voidDeathMessages.Length)];
                break;
            default: gameOverMessageText.text = "Blud was lost in the void";
                break;
        }

        Destroy(ghost);
        gameOverUI.SetActive(true);

        Time.timeScale = 0f;
    }

    public void YouWon() {

        gameOver = true;
        youWonScoreText.text = scoreText.text;
        scoreText.text = "";

        if (hiddenScore > 29 ) {
            youWonMessageText.text = "Blud got resurrected";
            youWonMessageSubtext.text = "\"The good memories gave Blud another chance\"";
        } else if(hiddenScore > 15 && hiddenScore <= 29) {
            youWonMessageText.text = "Blud moved on peacefully";
            youWonMessageSubtext.text = "\"Blud accepted every memory and found peace\"";
        } else {
            youWonMessageText.text = "Blud started haunting people full-time";
            youWonMessageSubtext.text = "\"The painful memories consumed Blud\"";
        }

        Destroy(ghost);
        youWonUI.SetActive(true);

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

    private IEnumerator FireDeathCoroutine() {
        sfxSource.PlayOneShot(fireDeathSFX);

        gameOverMessageText.text =
            fireDeathMessages[Random.Range(0, fireDeathMessages.Length)];

        yield return new WaitForSeconds(fireDeathSFX.length);

        Destroy(ghost);

        gameOverUI.SetActive(true);

        Time.timeScale = 0f;
    }
}
