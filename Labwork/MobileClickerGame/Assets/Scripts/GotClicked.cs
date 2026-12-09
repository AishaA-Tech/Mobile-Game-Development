using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class GotClicked : MonoBehaviour
{
    // Public score variable to access
    private GameObject playerTouch;
    private int score;
    public bool GameOver; // For if game is over


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTouch = GameObject.FindWithTag("PlayerTouch"); // Reference to update score
        score = playerTouch.GetComponent<PlayerTouch>().score;
        GameOver = playerTouch.GetComponent<PlayerTouch>().GameOver; // Getting the current state of the bool
    }

    // Tap area colliding with clickables
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tap"))
        {
            Debug.Log("Tap point"); // Checking for functionality
            other.gameObject.SetActive(false); // Disabling the object instead of destroying it
            this.gameObject.SetActive(false);
            CheckDisable();
           
        }

        else if (other.CompareTag("Swipe"))
        {
            Debug.Log("Swipe point"); // Checking for functionality
            this.gameObject.SetActive(false);
            CheckDisable();

        }

    }

    private void CheckDisable()
    {
        if (this.gameObject.activeSelf == false) //if the game oject is active
        {
            score++;
            playerTouch.GetComponent<PlayerTouch>().score = score; // Updating score
        }
    }

    IEnumerator GameOverDelay() //to let last animation play fully
    {
        GameOver = true; // Declaring game over
        yield return new WaitForSeconds(2.0f); // Allowing anim to fully play
        playerTouch.GetComponent<PlayerTouch>().GameOver = GameOver; // Updating current state
    }

    private void IsGameOver()
    {
        // Checking if the last animation plays
        if (this.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Monster_stage4"))
        {
            StartCoroutine(GameOverDelay()); // Using a coroutine to add delay
        }
    }

    // Update is called once per frame
    void Update()
    {
        score = playerTouch.GetComponent<PlayerTouch>().score;
        IsGameOver(); // A check
    }
}
