using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.EnhancedTouch; //Unity Enhanced Touch reccomended
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch; //so it doesn't return errors


public class PlayerTouch : MonoBehaviour
{
    public int score; // Stores active score
    public int touchTimes; // Number of times player touches the screen

    [SerializeField] GameObject completion;

    //Player Tap Destroy Object
    [SerializeField] PoolingRegularTaps poolerRegularTaps;
    [SerializeField] PoolingDoubleTaps poolerDoubleTaps;

    //For double tap implementation
    [SerializeField] GameObject DoubleTap;

    //Swipe script access
    [SerializeField] SwipeAttacks Swiper;


    protected void OnEnable() //Allows script to use EnhancedTouch.Touch
    {
        EnhancedTouchSupport.Enable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
        touchTimes = 0;
        // Setting variables to 0 when game starts
    }


    void Update()
    {
        // Checking each touch on the screen
        foreach (Touch touch in Touch.activeTouches)
        {

            //Double tap check
            if (touch.isTap && touch.tapCount == 2)
            {
                Vector2 cameraPos = Camera.main.ScreenToWorldPoint(touch.screenPosition);
                poolerDoubleTaps.GetDoubleTap(cameraPos);

                //Vibrate on tap
                Handheld.Vibrate();
            }

            else if (touch.isTap && touch.tapCount != 2) // If the detected touch is a tap
            {
                Vector2 cameraPos = Camera.main.ScreenToWorldPoint(touch.screenPosition);

                // "Spawning" a regular tap from the pooling script at tap location
                poolerRegularTaps.GetRegularTap(cameraPos);

                //Debug.Log($"Screen pos of touch: {touch.screenPosition}"); // Checking for functionality

                //Vibrate on tap
                Handheld.Vibrate();

                touchTimes++; // Increasing touch number with each touch
            }

         
            //SWIPE
            // Touch is not a tap
            else if(!touch.isInProgress)
            {
                Vector2 touchVector = touch.screenPosition - touch.startScreenPosition;
                float swipeThreshold = 100.0f;
                if (touchVector.magnitude > swipeThreshold)
                {
                    // Do the swipe
                    Debug.Log("Swipe");
                }

                //Check x for right and left direction of swipes
                Vector2 swipeDirection = touchVector.normalized;

                if (swipeDirection.x > 0.5)
                {
                    //swipe right
                    Debug.Log("Swipe right");
                    Swiper.SwipeRight();
                }
                else if (swipeDirection.x < -0.5)
                {
                    //swipe left
                    Debug.Log("Swipe left");
                    Swiper.SwipeLeft();
                }
            }

            //Removing break line to see if taps are improved.
            completion.GetComponent<GameComplete>().score = score;
        }




        if (touchTimes >= 25) // Ending the game when the player has tapped 25 times
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

    }
}
