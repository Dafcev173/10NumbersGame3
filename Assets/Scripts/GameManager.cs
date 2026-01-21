using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Settings")]
    public int maxLives = 3;
    public float gameTime = 60f;

    [Header("Ball Settings")]
    public GameObject ballPrefab;
    public float spawnInterval = 2f;

    [Header("Grid Settings")]
    public int gridRows = 3;        // Број на редови
    public int gridColumns = 5;     // Број на колони
    public float gridStartX = -6f;  // Лева граница
    public float gridStartY = 3f;   // Горна граница
    public float spacingX = 3f;     // Растојание меѓу топчиња по X
    public float spacingY = 2.5f;   // Растојание меѓу топчиња по Y

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI livesText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    private int score = 0;
    private int lives;
    private float currentTime;
    private bool gameActive = true;

    private Ball firstSelectedBall = null;
    private Ball secondSelectedBall = null;
    private List<Ball> activeBalls = new List<Ball>();
    private List<Vector3> gridPositions = new List<Vector3>();
    private List<bool> occupiedPositions = new List<bool>();

    void Awake()//само еден GameManager има во сцената
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        lives = maxLives;
        currentTime = gameTime;
        UpdateUI();

        // Скриј го Game Over панелот на почеток
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        // Генерирај Grid позиции
        GenerateGridPositions();

        // Спавнувај почетни топчиња
        for (int i = 0; i < Mathf.Min(8, gridRows * gridColumns); i++)
        {
            SpawnBall();
        }

        // Започни да спавнуваш топчиња
        StartCoroutine(SpawnBallsCoroutine());

        // Започни тајмер
        StartCoroutine(GameTimerCoroutine());
    }

    void GenerateGridPositions()
    {
        gridPositions.Clear();
        occupiedPositions.Clear();

        for (int row = 0; row < gridRows; row++)
        {
            for (int col = 0; col < gridColumns; col++)
            {
                float x = gridStartX + (col * spacingX);
                float y = gridStartY - (row * spacingY);

                gridPositions.Add(new Vector3(x, y, 0));
                occupiedPositions.Add(false); // Сите позиции се слободни на почеток
            }
        }

        Debug.Log($"Генерирани {gridPositions.Count} Grid позиции ({gridRows}x{gridColumns})");
    }

    IEnumerator SpawnBallsCoroutine()
    {
        while (gameActive)
        {
            yield return new WaitForSeconds(spawnInterval);

            // Спавнувај само ако има слободни места
            if (activeBalls.Count < gridPositions.Count)
            {
                SpawnBall();
            }
        }
    }

    void SpawnBall()
    {
        if (ballPrefab == null)
        {
            Debug.LogError("Ball Prefab не е поставен во GameManager!");
            return;
        }

        // Најди слободна позиција
        int freePositionIndex = GetRandomFreePosition();

        if (freePositionIndex == -1)
        {
            Debug.LogWarning("Нема слободни позиции за спавнување!");
            return;
        }

        // Генерирај случаен број од 1 до 9
        int randomNumber = Random.Range(1, 10);

        // Земи ја позицијата од grid-от
        Vector3 spawnPosition = gridPositions[freePositionIndex];

        // Креирај топче
        GameObject newBallObj = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
        Ball newBall = newBallObj.GetComponent<Ball>();

        if (newBall != null)
        {
            newBall.SetNumber(randomNumber);
            activeBalls.Add(newBall);
            occupiedPositions[freePositionIndex] = true; // Означи позицијата како зафатена

            // Запомни ја позицијата во топчето за подоцна
            newBall.gameObject.name = $"Ball_{randomNumber}_Pos{freePositionIndex}";
            newBall.GetComponent<BallPositionTracker>()?.SetPositionIndex(freePositionIndex);

            // Ако нема BallPositionTracker, додади ја
            if (newBall.GetComponent<BallPositionTracker>() == null)
            {
                BallPositionTracker tracker = newBall.gameObject.AddComponent<BallPositionTracker>();
                tracker.SetPositionIndex(freePositionIndex);
            }

            Debug.Log($"Спавнато топче со број: {randomNumber} на позиција {freePositionIndex} ({spawnPosition})");
        }
        else
        {
            Debug.LogError("Ball префабот нема Ball скрипта!");
        }
    }

    int GetRandomFreePosition()
    {
        // Листа на сите слободни позиции
        List<int> freePositions = new List<int>();

        for (int i = 0; i < occupiedPositions.Count; i++)
        {
            if (!occupiedPositions[i])
            {
                freePositions.Add(i);
            }
        }

        if (freePositions.Count == 0)
            return -1;

        // Избери случајна слободна позиција
        return freePositions[Random.Range(0, freePositions.Count)];
    }

    public void SelectBall(Ball ball)
    {
        if (!gameActive) return;

        if (firstSelectedBall == null)
        {
            firstSelectedBall = ball;
            Debug.Log("Селектирано прво топче: " + ball.number);
        }
        else if (secondSelectedBall == null && ball != firstSelectedBall)
        {
            secondSelectedBall = ball;
            Debug.Log("Селектирано второ топче: " + ball.number);
            CheckCombination();
        }
    }

    public void DeselectBall(Ball ball)
    {
        if (firstSelectedBall == ball)
            firstSelectedBall = null;
        else if (secondSelectedBall == ball)
            secondSelectedBall = null;
    }

    void CheckCombination()
    {
        if (firstSelectedBall == null || secondSelectedBall == null)
            return;

        int sum = firstSelectedBall.number + secondSelectedBall.number;
        Debug.Log($"Проверка: {firstSelectedBall.number} + {secondSelectedBall.number} = {sum}");

        if (sum == 10)
        {
            Debug.Log("Добиени 10 поени!");
            score += 10;
            UpdateUI();

            // Креирај визуелен ефект пред да ги избришеш
            CreateSuccessEffect(firstSelectedBall.transform.position);
            CreateSuccessEffect(secondSelectedBall.transform.position);

            //Ослободи ги позициите
            FreeBallPosition(firstSelectedBall);
            FreeBallPosition(secondSelectedBall);

            // Отстрани ги од листата
            activeBalls.Remove(firstSelectedBall);
            activeBalls.Remove(secondSelectedBall);

            // Уништи ги топчињата
            Destroy(firstSelectedBall.gameObject);
            Destroy(secondSelectedBall.gameObject);
        }
        else
        {
            Debug.Log("Погрешно!");
            LoseLife();

            firstSelectedBall.Deselect();
            secondSelectedBall.Deselect();
        }

        firstSelectedBall = null;
        secondSelectedBall = null;
    }

    void CreateSuccessEffect(Vector3 position)
    {
        // visual ефект - зголеми и исчезни
        GameObject effect = new GameObject("SuccessEffect");
        effect.transform.position = position;

        SpriteRenderer sr = effect.AddComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("Circle"); 
        sr.color = new Color(1f, 1f, 0f, 0.8f); 
        sr.sortingOrder = 100;

        StartCoroutine(AnimateSuccessEffect(effect));
    }

    System.Collections.IEnumerator AnimateSuccessEffect(GameObject effect)
    {
        float duration = 0.5f;
        float elapsed = 0;
        Vector3 startScale = Vector3.one * 0.5f;
        Vector3 endScale = Vector3.one * 3f;

        SpriteRenderer sr = effect.GetComponent<SpriteRenderer>();
        Color startColor = sr.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            effect.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            sr.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }

        Destroy(effect);
    }

    void FreeBallPosition(Ball ball)
    {
        BallPositionTracker tracker = ball.GetComponent<BallPositionTracker>();
        if (tracker != null)
        {
            int posIndex = tracker.GetPositionIndex();
            if (posIndex >= 0 && posIndex < occupiedPositions.Count)
            {
                occupiedPositions[posIndex] = false;
                Debug.Log($"Ослободена позиција: {posIndex}");
            }
        }
    }

    public void BallFellOff(Ball ball)
    {
        if (activeBalls.Contains(ball))
        {
            FreeBallPosition(ball);
            activeBalls.Remove(ball);
            Destroy(ball.gameObject);
            Debug.Log("Топче падна надвор од екранот");
        }
    }

    void LoseLife()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    IEnumerator GameTimerCoroutine()
    {
        while (currentTime > 0 && gameActive)
        {
            currentTime -= Time.deltaTime;
            UpdateUI();
            yield return null;
        }

        if (gameActive)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (timerText != null)
            timerText.text = "Time: " + Mathf.CeilToInt(currentTime);

        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    void GameOver()
    {
        gameActive = false;
        Debug.Log("GAME OVER! Финален резултат: " + score);

        // Прикажи го Game Over панелот
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Прикажи го финалниот score
        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + score;
        }

        // НЕ стопирај го времето - копчињата не работат со Time.timeScale = 0
        // Time.timeScale = 0f;
    }

    // Функција за Play Again копчето
    public void RestartGame()
    {
        Debug.Log("RestartGame повикан!");

        // Врати го времето на нормално 
        Time.timeScale = 1f;

        // Рестартирај ја сцената
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    void OnDrawGizmos()
    {
        //  Grid позициите во Scene view
        if (gridPositions.Count == 0)
        {
            // Ако играта не е стартувана, генерирај ги привремено за визуелизација
            List<Vector3> tempPositions = new List<Vector3>();
            for (int row = 0; row < gridRows; row++)
            {
                for (int col = 0; col < gridColumns; col++)
                {
                    float x = gridStartX + (col * spacingX);
                    float y = gridStartY - (row * spacingY);
                    tempPositions.Add(new Vector3(x, y, 0));
                }
            }

            Gizmos.color = Color.green;
            foreach (Vector3 pos in tempPositions)
            {
                Gizmos.DrawWireSphere(pos, 0.5f);
            }
        }
        else
        {
            // Прикажи ги постоечките позиции
            for (int i = 0; i < gridPositions.Count; i++)
            {
                Gizmos.color = occupiedPositions[i] ? Color.red : Color.green;
                Gizmos.DrawWireSphere(gridPositions[i], 0.5f);
            }
        }
    }
}

// Helper класа за следење на позицијата на топчето
public class BallPositionTracker : MonoBehaviour
{
    private int positionIndex = -1;

    public void SetPositionIndex(int index)
    {
        positionIndex = index;
    }

    public int GetPositionIndex()
    {
        return positionIndex;
    }
}