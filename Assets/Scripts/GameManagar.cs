using UnityEngine;
using UnityEngine.SceneManagement; // Sahne olaylarý için
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    private TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Event Subscription: Sahne yüklendiðinde bu fonksiyonu tetikle
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // Memory Leak olmamasý için event aboneliðini iptal et
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // Unity'nin yeni sahne yükleme standardý
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindUIText();
        UpdateUI();
    }

    private void FindUIText()
    {
        // "ScoreText" tag'ine sahip objeyi bul
        GameObject uiObj = GameObject.FindGameObjectWithTag("ScoreText");
        if (uiObj != null)
        {
            scoreText = uiObj.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            Debug.LogWarning("Sahne yüklendi ama 'ScoreText' tag'li obje bulunamadý!");
        }
    }

    public void AddScore(int amount)
    {
        Score += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + Score.ToString();
        }
    }
}