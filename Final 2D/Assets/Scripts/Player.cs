using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Animator _anims;
    [SerializeField] private SpriteRenderer _sr;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 

    private void Update()
    {
        _rb.linearVelocity = new Vector2(

            Input.GetAxis("Horizontal") * _speed, _rb.linearVelocity.y
            
            
            ); 

      
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded) 
        {

            

            _isGrounded = false;

            

            _rb.linearVelocity = new Vector2(

                _rb.linearVelocity.x, _jump


                );



            _anims.SetTrigger("Jumping");


        }

        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft) 
        {

            _sr.flipX = true;
            _facingLeft = true;
        
        
        }

        else if ((Input.GetAxis("Horizontal") > 0 && _facingLeft)) 
        {

            _sr.flipX = false;
            _facingLeft = false;


        }



        _anims.SetBool("Walking", _rb.linearVelocity.x != 0.0f);




        if (Input.GetKeyDown(KeyCode.Space)) 
        {


            Kick();
        
        
        }




    }



    private void OnCollisionEnter2D(Collision2D collision)
    {

        string tag = collision.gameObject.tag;

        if (tag == ("Ground")) 
        {



            _isGrounded = true;
        
        
        }




    }


    private void OnCollisionExit(Collision collision)
    {
        string tag = collision.gameObject.tag;

        if (tag == ("Ground")) 
        {

            _isGrounded = false;
        
        
        }
    }








    // ------------------------------------------------------------------------
    private void Kick()
    {
        // Set animation parameter.

        // Either activate left or right kick based on character facing



        _anims.SetTrigger("Kicking");

        if (_facingLeft == true) 
        {

            _kickLeft.SetActive(true);
        
        
        }

        else 
        {

            _kickRight.SetActive(true);
        
        
        }


    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
}
