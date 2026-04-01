using System;
using TMPro;
using UnityEngine;

public class Item : MonoBehaviour
{
    public int Id;
    public int quantity;

    private TMP_Text quantityText;


    private void Awake()
    {
        if (CompareTag("UI"))
        {
            quantityText = GetComponentInChildren<TMP_Text>();
        }
        else
        {
            ItemConverter converter = GetComponent<ItemConverter>();
            quantityText = converter.itemUIPrefab.GetComponentInChildren<TMP_Text>();
        }
        UpdateQuantityDisplay();
    }

    public void UpdateQuantityDisplay()
    {
        if (CompareTag("UI"))
        {
            quantityText = GetComponentInChildren<TMP_Text>();
        }
        else
        {
            ItemConverter converter = GetComponent<ItemConverter>();
            quantityText = converter.itemUIPrefab.GetComponentInChildren<TMP_Text>();
        }
        quantityText.text = quantity > 1 ? quantity.ToString() : "";
    }

    public void AddToStack(int amount = 1)
    {
        int oldQuantity = quantity;
        quantity += amount;
        UpdateQuantityDisplay();
    }

    public int RemoveFromStack(int amount = 1)
    {
        int removed = Mathf.Min(amount, quantity);
        quantity -= removed;
        UpdateQuantityDisplay();
        return removed;
    }

    public GameObject CloneItem(int newQuantity)
    {
        GameObject clone = Instantiate(gameObject);
        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = newQuantity;
        cloneItem.UpdateQuantityDisplay();
        return clone;
    }
}
