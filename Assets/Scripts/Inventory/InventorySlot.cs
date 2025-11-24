using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : NetworkBehaviour
{
    public Bug bug;
    public Image icon;
    public Button removeButton;
    public int amount = 0;
    public InventoryUI inventoryUI;

    public void AddBug(Bug newBug, bool removable) // Gives the inventory slot the collected bug's data
    {
        bug = newBug;
        icon.sprite = newBug.icon;
        icon.enabled = true;
        if (removable)
        {
            removeButton.gameObject.SetActive(true);
        }
        else
        {
            removeButton.gameObject.SetActive(false);
        }
    }

    public void ClearSlot() // Makes the inventory slot blank
    {
        bug = null;
        icon.sprite = null;
        icon.enabled = false;
        removeButton.gameObject.SetActive(false);
    }

    public void OnRemoveButton() // Removes the bug from the inventory
    {
        Inventory.instance.Remove(bug);
    }

    public void BugInfo() // Displays the bug's info in the journal
    {
        if (bug != null)
        {
            inventoryUI.ShowInfo(this);
        }
    }
}
