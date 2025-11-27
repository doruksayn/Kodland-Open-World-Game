using UnityEngine;
using UnityEngine.SceneManagement;

public class restartGame : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    public void RestartGame()
    {
        // Başlangıç sahnesinin adıyla değiştir
        SceneManager.LoadScene("SampleScene");
        Enemy.killCount = 0;
    }
}
