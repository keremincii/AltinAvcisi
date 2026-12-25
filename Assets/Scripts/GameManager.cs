using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject coinPrefab;     // PREFAB: altının kalıbı
    public Transform[] spawnPoints;   // ARRAY: altınların çıkacağı noktalar
    public float timeLeft = 60f;

    int score;
    bool gameOver;
    string message = "";

    void Start()
    {
        Time.timeScale = 1;

        // INSTANTIATE: her noktada bir altın üret
        for (int i = 0; i < spawnPoints.Length; i++)
            Instantiate(coinPrefab, spawnPoints[i].position, coinPrefab.transform.rotation);
    }

    void Update()
    {
        if (gameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        timeLeft -= Time.deltaTime;   // DELTATIME: saniye saniye geri sayım
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            EndGame("KAYBETTİN! Süre bitti");
        }
    }

    public void AddCoin()
    {
        score++;
        if (score == spawnPoints.Length)
            EndGame("KAZANDIN!");
    }

    public void EndGame(string result)
    {
        if (gameOver) return;
        gameOver = true;
        message = result + "\nYeniden başlamak için R";
        Time.timeScale = 0;   // oyunu durdur
    }

    // Ekrandaki yazılar
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = Screen.height / 20;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 10, Screen.width, 100),
            "Altın: " + score + "/" + spawnPoints.Length + "   Süre: " + Mathf.CeilToInt(timeLeft), style);

        style.fontSize = Screen.height / 12;
        style.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), message, style);
    }
}
