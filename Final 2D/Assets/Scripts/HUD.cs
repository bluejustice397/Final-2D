using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
   // [SerializeField] private TMP_Text _pointsText;
    [SerializeField] private TMP_Text _timerText;
    //[SerializeField] private TMP_Text _commonText;
    //[SerializeField] private TMP_Text _uncommonText;
    //[SerializeField] private TMP_Text _rareText;
    // Add member variables for all of the Text you'll need to update.




    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();




    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.

       foreach (GameObject food in items) 
        {

            ChecklistItemUI newFood = Instantiate(_checklistItemPrefab, _checklistParent, false);
            newFood.SetItem(food);
            _checklistItems.Add(newFood);
        
        
        
        }
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!

        foreach (ChecklistItemUI checklistitem in _checklistItems) 
        {
        
            if (checklistitem._requiredItem == item) 
            {

                checklistitem.FoundItem();
                return;
            }
        
        
        
        }



    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        // Update all of the text.
        //_commonText.text = "Common" + commonPoints;
        //_uncommonText.text = "Uncommon" + uncommonPoints;
        //_rareText.text = "Rare" + rarePoints;
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        if (timeLeft < 0) timeLeft = 0;

        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);

        _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}