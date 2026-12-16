using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("Interface do Pause")]
    [SerializeField] private GameObject pauseMenuPanel;

    private bool isPaused = false;

    public void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true); 
        Time.timeScale = 0f;            
    }
    public void ResumeGame()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false); 
        Time.timeScale = 1f;             
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
}