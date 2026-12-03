using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class TapAreaDestroy : MonoBehaviour
{
    //Public score variable to access
    private GameObject playerTouch;
    private int score;
    public bool working;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTouch = GameObject.FindWithTag("PlayerTouch"); // Reference to update score
        score = playerTouch.GetComponent<PlayerTouch>().score;
        working = false; // Debugging purposes
    }

    // Tap area colliding with clickables
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Clickable"))
        {
            working = true; // Inidcating this part of the code is run
            score++;
            playerTouch.GetComponent<PlayerTouch>().score = score; // Updating score
            // Destroying both the tap and clickable
            Debug.Log(working); // Checking for functionality
            other.gameObject.SetActive(false); // Disabling the object instead of destroying it
            this.gameObject.SetActive(false);
        }

        else
        {
            StartCoroutine(DelayTime(1.0f));
            this.gameObject.SetActive(false);
        }
        
    }

    //Creating a method for delay needs
    public IEnumerator DelayTime(float delay)
    {
        yield return new WaitForSeconds(delay);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
