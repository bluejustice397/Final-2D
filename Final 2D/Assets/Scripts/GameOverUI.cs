using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    //[SerializeField] private TMP_Text _commonpoints;
    //[SerializeField] private TMP_Text _uncommonpoints;
    //[SerializeField] private TMP_Text _rarepoints;
    //[SerializeField] private TMP_Text _finalscore;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
       // _commonpoints.text = "Common" + commonPoints;
        //_uncommonpoints.text = "Uncommon" + uncommonPoints;
        //_rarepoints.text = "Rare" + rarePoints;
        //_finalscore.text = "Final Score" + (commonPoints + (uncommonPoints * 2) + (rarePoints * 3));

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
