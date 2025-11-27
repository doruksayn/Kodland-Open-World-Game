using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    public float timeLimit = 5f;
    private float timer = 0f;

    public int enemiesToKill = 2;
    public string winSceneName = "WinScene";
    public string loseSceneName = "LoseScene";

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (Enemy.killCount >= enemiesToKill)
        {
            Win();
        }
        else if (timer >= timeLimit)
        {
            Lose();
        }
    }

    void Win()
    {
        SceneManager.LoadScene(winSceneName);
    }

    void Lose()
    {
        SceneManager.LoadScene(loseSceneName);
    }
}
