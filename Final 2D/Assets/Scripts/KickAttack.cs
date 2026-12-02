using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    // Add a member variable to represent the timer.

    [SerializeField] public float _time;

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        // Setup timer


        _time = _lifetime;



    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out


    private void Update()
    {

        _time -= Time.deltaTime;
        if (_time <= 0.0f) 
        {

            gameObject.SetActive(false);
        
        
        
        }






    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Kickable _isKickable = collision.gameObject.GetComponent<Kickable>();


        if (_isKickable != null)
        {

            _isKickable.Kick(_kickAmount);
            gameObject.SetActive(false);



        }
    }
   

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
}