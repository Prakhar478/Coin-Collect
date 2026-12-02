using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TMP_Text coinText;
    public TMP_Text timerText;
    public TMP_Text winText;
    public GameObject restartButton;

    public float timeLeft = 60f;

    private int coinsCollected = 0;
    private int totalCoins;

    private bool gameOver = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        coinText.text = "Coins : 0 / " + totalCoins;
        timerText.text = "Time : " + Mathf.Ceil(timeLeft);
        winText.text = "";
        restartButton.SetActive(false);
    }

    void Update()
    {
        if (gameOver)
            return;
        timeLeft -= Time.deltaTime;
        timerText.text = "Time : " + Mathf.Ceil(timeLeft);
        if (timeLeft <= 0)
        {
            timerText.text = "Time : 0";
            winText.text = "TIME UP!";
            gameOver = true;
            restartButton.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void AddCoin()
    {
        if (gameOver)
            return;
        coinsCollected++;
        coinText.text = "Coins : " + coinsCollected + " / " + totalCoins;
        if (coinsCollected >= totalCoins)
        {
            winText.text = "YOU WIN!";
            gameOver = true;
            restartButton.SetActive(true);
            Time.timeScale = 0f;
            
        }
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}