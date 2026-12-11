using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{

    public GameObject gameOverUI;
    public GameObject VictoryUI;
    public GameObject PauseUI;
    public GameObject OpcoesUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gameOver()
    {
        gameOverUI.SetActive(true);
    }

    public void GameWin()
    {
        VictoryUI.SetActive(true);
    }

    public void Pause()
    {
        PauseUI.SetActive(true);
    }

    public void Opcoes()
    {
        PauseUI.SetActive(false);
        OpcoesUI.SetActive(true);
    }

    public void OpcoesMenu()
    {
        OpcoesUI.SetActive(true);
    }

    public void VoltarMenu()
    {
        OpcoesUI.SetActive(false);
    }

    public void Voltar()
    {
        PauseUI.SetActive(true);
        OpcoesUI.SetActive(false);
    }

    public void Fechar()
    {
        PauseUI.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }

    public void Jogar()
    {
        SceneManager.LoadScene("FelpudoGame");
        Time.timeScale = 1f;
    }
}