using System.Runtime.CompilerServices;
using UnityEngine;

// Add an enum to represent an item's rarity.

public enum rarity { common, uncommon, rare}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
   // [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.
    public rarity _rarity;

    private bool _wasKicked;
    private GameController _gameController;


    

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindAnyObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.

        _wasKicked = true;

        // Add the input force to the rigidbody to make the item fly.

        _rigidbody.AddForce(new Vector2(force.x, force.y), ForceMode2D.Impulse);

        // Let the GameController know this object was kicked.

        _gameController.Kicked(gameObject, _rarity);

       
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
       if (_wasKicked == true) 
        {

            Explode();
        
        
        }
        
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.

       // Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);

        // Destroy this item.

        Destroy(gameObject);
    }

    


}
