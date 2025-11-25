using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public Transform itemsParent;
    public Transform discoveryParent;
    public GameObject discoveryPrefab;

    [Header("Inventory Data Objects")]
    public GameObject dataParent;
    public Image inventoryImage;
    public TMP_Text inventoryName;
    public TMP_Text inventoryRarity;
    public TMP_Text inventoryDesc;

    [Header("Journal Data Objects")]
    public GameObject infoParent;
    public Image displayImage;
    public TMP_Text nameText;
    public TMP_Text rarityText;
    public TMP_Text descText;

    Inventory inventory;
    InventorySlot[] slots;
    public List<GameObject> discoverySlots = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ServerInitializer.instance.onServerInitialize += ServerLoaded;

        StartCoroutine(WaitForPlayerManager());
    }

    IEnumerator WaitForPlayerManager()
    {
        while (PlayerStateManager.instance == null)
        {
            yield return null;
        }
        PlayerStateManager.instance.localPlayerCallback += ServerLoaded;
    }

    void ServerLoaded()
    {
        inventory = Inventory.instance;
        inventory.onItemChangedCallback += UpdateUI;
        slots = itemsParent.GetComponentsInChildren<InventorySlot>();
        UpdateUI();
    }

    void UpdateUI()
    {
        // Updates UI for player's inventory
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < inventory.bugList.Count) // If there is a bug to be added
            {
                slots[i].AddBug(inventory.bugList[i], true); // Add the bug
            }
            else
            {
                slots[i].ClearSlot(); // Set the slot blank
            }
        }

        // Updates UI for the journal
        foreach(GameObject slot in discoverySlots)
        {
            Destroy(slot);
        }
        discoverySlots.Clear();

        for (int i = 0; i < inventory.discoveryList.Count; i++)
        {
            if (i < inventory.numberOfDiscoverableBugs)
            {
                GameObject newSlot = Instantiate(discoveryPrefab, discoveryParent);
                InventorySlot slot = newSlot.GetComponent<InventorySlot>();
                Button button = newSlot.GetComponentInChildren<Button>();
                button.onClick.AddListener(delegate { ShowDiscoveryInfo(slot); });
                slot.AddBug(inventory.discoveryList[i], false);
                discoverySlots.Add(newSlot);
            }
        }
    }

    public void ShowInfo(InventorySlot slot)
    {
        dataParent.SetActive(true);
        inventoryImage.sprite = slot.bug.icon;
        inventoryName.text = slot.bug.name;
        inventoryRarity.text = "Rarity: " + slot.bug.rarity;
        inventoryDesc.text = slot.bug.desc;
    }

    public void ShowDiscoveryInfo(InventorySlot slot)
    {
        infoParent.SetActive(true);
        displayImage.sprite = slot.bug.icon;
        nameText.text = slot.bug.name;
        rarityText.text = "Highest Rarity: " + slot.bug.rarity;
        descText.text = slot.bug.desc;
    }
}
