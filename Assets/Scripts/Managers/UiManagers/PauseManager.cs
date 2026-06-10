using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("Interface do Pause")]
    [SerializeField] private GameObject pauseMenuPanel; // O painel visual do menu de pause

    private bool isPaused = false;

    // Função para o botão de "Pausar"
    public void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true); // Mostra a tela de pause
        Time.timeScale = 0f;            // Congela o tempo do jogo
    }

    // Função para o botão de "Retomar/Voltar"
    public void ResumeGame()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false); // Esconde a tela de pause
        Time.timeScale = 1f;             // Descongela o tempo do jogo
    }

    // Opcional: Permite pausar e despausar apertando a tecla ESC no computador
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