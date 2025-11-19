using UnityEngine;

/*
 * This script is used to hold data for different bugs the player collects.
 */

[CreateAssetMenu(fileName = "New Bug", menuName = "Inventory/Bug")] // Allows creation of new Bugs through right-clicking in the explorer
public class Bug : ScriptableObject
{
    new public string name = "New Bug"; // Name of the bug
    public Sprite icon = null; // Image of the bug
    [TextArea]
    public string desc; // Description of the bug
    public int rarity; // Rarity of the bug
    public int minFleeTime; // Shortest time the bug will stay before fleeing
    public int maxFleeTime; // Longest time the bug will stay before fleeing
    public int bugId; // Id of the bug (for identification purposes
}
