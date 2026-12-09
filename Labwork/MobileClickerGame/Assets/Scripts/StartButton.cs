using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public void StartGame()
    {
        Handheld.Vibrate(); // Vibration when game restarts
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
