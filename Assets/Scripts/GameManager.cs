using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int kills;

    private void Awake()
    {
        Instance = this;
    }

    public void AddKill()
    {
        kills++;
        Debug.Log("Kills: " + kills);
    }

    public void PlayerDied()
    {
        Debug.Log("Game Over");

        Invoke(nameof(RestartLevel), 3f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }
}
