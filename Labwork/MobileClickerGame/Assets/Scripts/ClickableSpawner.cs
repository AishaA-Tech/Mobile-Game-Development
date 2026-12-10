using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class ClickableSpawner : MonoBehaviour

    // New script attempting new technique of spawning in objects and fixing object overlapping.
{
    [SerializeField] List<GameObject> clickableList = new List<GameObject>();
    [SerializeField] GameObject playerTouch; // To get GameOver

    private bool GameOver; // If Game Over


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() 
    {
        GameOver = false; // Can be false as private bool

        // Starting the spawn waves
        StartCoroutine(SpawnClickables());
    }

    IEnumerator SpawnClickables() // Self explanation
    {

        int clickables = 0; // Amount of things spawned
        // No longer using spawn waves but checking if game over

        while (!GameOver) // Will stop spawning when game over
        {
            while (clickables < 5 && !GameOver) // Will stop spawning when game over
            {
                // Spawning random clickable by enabling
                int listTotal = clickableList.Count;
                int randomSpot = Random.Range(0, listTotal);
                GameObject spawnThis = clickableList[randomSpot];

                // "Spawning" an object from the pooling script at a random location
                spawnThis.SetActive(true);

                clickables++;
                yield return new WaitForSeconds(0.5f); // Waiting time
            }
            clickables = 0; // Resetting so another wave of spawns is possible
            yield return new WaitForSeconds(0.8f); // Waiting time

        }
    }

    // Update is called once per frame
    void Update()
    {
        GameOver = playerTouch.GetComponent<PlayerTouch>().GameOver; // Getting the current state of the bool
    }
}
