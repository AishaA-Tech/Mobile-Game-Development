using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class TapAreaDestroy : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       

    }

    //Creating a method for self disable with delay
    private IEnumerator SelfDisable()
    {
        while (this.gameObject.activeSelf == true) //while game object is active
        {
            yield return new WaitForSeconds(1.0f);
            this.gameObject.SetActive(false);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (this.gameObject.activeSelf == true) //if the game oject is active
        {
            StartCoroutine(SelfDisable());
        }

    }
}
