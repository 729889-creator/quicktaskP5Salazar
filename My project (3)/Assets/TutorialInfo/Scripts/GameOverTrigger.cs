using UnityEngine;
using UnityEngine.SceneManagement; // Needed if reloading the scene

public class GameOverTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is the player
        if (other.CompareTag("Player"))
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        Debug.Log("Game Over!");

        // Option A: Reload the current scene
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Option B: Enable a Game Over UI Panel (if you have one)
        // gameOverUI.SetActive(true);
    }
}