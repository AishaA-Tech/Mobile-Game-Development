using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score; // Stores game score
    public TextMeshProUGUI scoreDisplay; // Score text game object
    public GameObject playerTouch; // To get in game score

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Displaying current score on screen
        score = playerTouch.GetComponent<PlayerTouch>().score;
        scoreDisplay.text = "" + score;
    }
}
