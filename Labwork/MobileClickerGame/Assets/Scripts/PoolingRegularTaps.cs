using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PoolingRegularTaps : MonoBehaviour
{

    //Object that we are pooling
    [SerializeField] GameObject regularTapArea;

    //Collection for object to be stored inside
    List<GameObject> poolRegularTaps = new List<GameObject>();

    //Debugging purposes
    int spawnedTotal = 0;
    int pooledTotal = 0;

    private GameObject SpawnRegularTaps(GameObject regularTapPrefab, List<GameObject> pool, Vector3 location)
    {
        Debug.LogWarning($"Total items spawned: {spawnedTotal}\n" +
            $"Total items pooled: {pooledTotal}"); // Debugging

        //Looking through the collection for an empty space (inactive object)
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i].activeInHierarchy == false)
            // If an empty space is found this space is returned (object is set to active and used)
            {
                pool[i].transform.position = location;
                pool[i].gameObject.SetActive(true);
                pooledTotal++;
                return pool[i];
            }
        }
        /* If the empty space (inactive object) is not found, 
           another clickable is created and added to the collection */
        GameObject objectToSpawn = Instantiate(regularTapPrefab, location, Quaternion.identity);
        pool.Add(objectToSpawn);
        spawnedTotal++;
        return objectToSpawn; //
    }

    // Other scripts can access and utilise the pool/collection
    public GameObject GetRegularTap(Vector3 location)
    {
        return SpawnRegularTaps(regularTapArea, poolRegularTaps, location);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
