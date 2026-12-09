using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [SerializeField] GameObject pauseUI;

    public void Pause() //Open pause menu
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0; // Freeze the game
    }

    public void Restart() // Let player restart game
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Home()
    {
        //for when a start screen is added
    }

    public void Resume()// Close pause menu
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1; // Unfreeze the game
    }
}
