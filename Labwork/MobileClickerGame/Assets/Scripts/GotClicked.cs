using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class GotClicked : MonoBehaviour
{
    //Public score variable to access
    private GameObject playerTouch;
    private int score;
    public bool GameOver; //if game is over


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTouch = GameObject.FindWithTag("PlayerTouch"); // Reference to update score
        score = playerTouch.GetComponent<PlayerTouch>().score;
        GameOver = playerTouch.GetComponent<PlayerTouch>().GameOver;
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
        Debug.Log("Detect Game Over anim");
        GameOver = true;
        yield return new WaitForSeconds(2.0f);
        playerTouch.GetComponent<PlayerTouch>().GameOver = GameOver;
    }

    private void IsGameOver()
    {
        if (this.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Monster_stage4"))
        {
            StartCoroutine(GameOverDelay());
        }
    }

    // Update is called once per frame
    void Update()
    {
        score = playerTouch.GetComponent<PlayerTouch>().score;
        IsGameOver();
    }
}
