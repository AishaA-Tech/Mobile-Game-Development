using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;


public class GameComplete : MonoBehaviour
{
    public int FinalScore; // Attempt to prevent losing value of score
    public TextMeshProUGUI FinalScoreTxt; // Holds final score text game object
    public GameObject PlayerTouch; // To get in game score

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
 
    }

    // Update is called once per frame
    void Update()
    {
        // Displaying final score on screen
        FinalScoreTxt.text = "" + FinalScore;
    }
}
