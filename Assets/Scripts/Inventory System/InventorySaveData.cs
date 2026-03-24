using UnityEngine;

[System.Serializable]
public class InventorySaveData 
{
    public int itemID;
    public int slotIndex; //where the item is stored
    public int quantity = 1;
}
