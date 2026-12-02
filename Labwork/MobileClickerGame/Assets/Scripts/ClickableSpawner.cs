using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class ClickableSpawner : MonoBehaviour

    // New script attempting new technique of spawning in objects and fixing object overlapping.
{
    [SerializeField] List<GameObject> clickableList = new List<GameObject>();
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() 
    {
        // NOT NEEDED, MANUALLY ADDING IN EDITOR
        /*foreach (GameObject Clickable in GameObject.FindGameObjectsWithTag("Clickable"))
        {
            cSlickableList.Add(Clickable);
        }*/
        
        // Starting the spawn waves
        StartCoroutine(SpawnClickables());
    }

    IEnumerator SpawnClickables() // Self explanation
    {

        int clickables = 0; // Amount of things spawned
        int spawnWaves = 0; // Amount of waves

        while (spawnWaves < 5)
        {
            while (clickables < 5)
            {
                // Spawning random clickable by enabling
                int listTotal = clickableList.Count;
                int randomSpot = Random.Range(0, listTotal);
                GameObject spawnThis = clickableList[randomSpot];

                // "Spawning" an object from the pooling script at a random location
                spawnThis.SetActive(true);

                clickables++;
                yield return new WaitForSeconds(1.0f); // Waiting time
            }
            spawnWaves++;
            clickables = 0; // Resetting so another wave of spawns is possible
            yield return new WaitForSeconds(1.0f); // Waiting time

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
