using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    [SerializeField] float _timeTilErasure;

    private float _time;
   


    private void OnEnable() 

    {

        //Sets up timer

        _time = _timeTilErasure;
    
    
    
    
    }


    private void Update()
    {

        _time -= Time.deltaTime;
        
        if (_time <= 0) 
        {

            gameObject.SetActive(false);
            
        
        }




    }


  






















}
