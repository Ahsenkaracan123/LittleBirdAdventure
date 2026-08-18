using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject pauseButton;

    public MonoBehaviour kusHareketScripti;
    public MonoBehaviour odunHareketScripti;

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        pauseButton.SetActive(false);

        Time.timeScale = 0f;

        if (kusHareketScripti != null) kusHareketScripti.enabled = false;
        if (odunHareketScripti != null) odunHareketScripti.enabled = false;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);

        Time.timeScale = 1f;

        if (kusHareketScripti != null) kusHareketScripti.enabled = true;
        if (odunHareketScripti != null) odunHareketScripti.enabled = true;
    }

    
    public void OyunuBitir()
    {
        if (pauseButton != null)
        {
            pauseButton.SetActive(false); 
        }
    }
}