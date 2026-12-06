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
        int listTotal = swipePartList.Count;
    }

    IEnumerator DefineSwipeRight()
    {
        for (int i = 0; i < 3; i++)
        {
            Debug.Log("IENUM right");
            GameObject thisSwipe = swipePartList[i];
            thisSwipe.SetActive(true);
            yield return new WaitForSeconds(0.2f);
        }
    }

    IEnumerator DefineSwipeLeft()
    {
        yield return null;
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
