using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TMP_Text _commonpoints;
    [SerializeField] private TMP_Text _commonmultiplier;
    [SerializeField] private TMP_Text _uncommonpoints;
    [SerializeField] private TMP_Text _uncommonmultiplier;
    [SerializeField] private TMP_Text _rarepoints;
    [SerializeField] private TMP_Text _raremultiplier;
    [SerializeField] private TMP_Text _finalscore;
    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _commonpoints.text = "Common: " + commonPoints;
        _commonmultiplier.text = "x1";
        _uncommonpoints.text = "Uncommon:" + uncommonPoints;
        _uncommonmultiplier.text = "x2";
        _rarepoints.text = "Rare: " + rarePoints;
        _raremultiplier.text = "x3";
        _finalscore.text = "Final Score: " + finalPoints;

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
