using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

public class SwipeAttacks : MonoBehaviour
{
    //List of on screen swipe parts
    [SerializeField] List<GameObject> swipePartList = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }

    IEnumerator DefineSwipeRight()
    {
        for (int i = 0; i < 3; i++)
        {
            //Activates half the screen swipe parts one by one
            Debug.Log("IENUM right");
            GameObject thisSwipe = swipePartList[i];
            thisSwipe.SetActive(true);
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator DefineSwipeLeft()
    {
        int totalList = swipePartList.Count; //Activating other half of screen swipe parts in opposite direction

        for (int i = (totalList - 1); i > 2 ; i--) //Backwards
        {
            //Activates half the screen swipe parts one by one
            Debug.Log("IENUM left");
            GameObject thisSwipe = swipePartList[i];
            thisSwipe.SetActive(true);
            yield return new WaitForSeconds(0.2f);
        }
    }

    public void SwipeRight()
    {
        StartCoroutine(DefineSwipeRight());
    }

    public void SwipeLeft()
    {
        StartCoroutine(DefineSwipeLeft());
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
