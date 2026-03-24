using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private bool isEnemy;
    [Header("Layout")]
    [SerializeField] private float cardWidth = 30f;
    [SerializeField] private float spacingFactor = 1f;

    private Inventory inventory;
    private List<ItemSlotController> slotControllers = new();
    private List<Item> selectedSlots = new();
    [SerializeField] Button playCard;

    public bool IsEnemy { get { return isEnemy; } }
    public Inventory Inventory { get { return inventory; } }

    void Start()
    {
        inventory = new Inventory();
        gameManager.AddInventoryController(this);
        gameManager.AddInventory(inventory);
    }
    private void Update()
    {
        if (!isEnemy)
        {
            if (selectedSlots.Count > 0)
            {
                playCard.interactable = true;
            }
            else
            {
                playCard.interactable = false;
            }
        }
    }
    public List<Item> GetSelectedCards()
    {
        return selectedSlots;
    }

    // Expose all items in the underlying inventory
    public List<Item> GetAllItems()
    {
        return inventory.GetAllItem();
    }

    // Return the index of an item in the underlying inventory
    public int GetIndex(Item item)
    {
        return inventory.GetIndex(item);
    }

    // Remove an item by reference from the underlying inventory and refresh UI
    public void RemoveItem(Item item)
    {
        int index = inventory.GetIndex(item);
        if (index >= 0)
        {
            inventory.RemoveCard(index);
            BuildSlotControllers();
        }
    }

    // Clear selected cards and refresh the UI
    public void ClearSelectedCards()
    {
        selectedSlots.Clear();
        BuildSlotControllers();
    }

    // Enable or disable user interaction for this controller (used by RoundManager to control turns)
    public void SetActive(bool active)
    {
        // enemies should never be interactable
        if (isEnemy)
        {
            // disable all buttons
            if (playCard != null) playCard.interactable = false;
            foreach (var sc in slotControllers)
            {
                var btn = sc.GetComponent<Button>();
                if (btn != null) btn.interactable = false;
            }
            return;
        }

        // set play button state based on whether there are selected cards and active flag
        if (playCard != null)
            playCard.interactable = active && selectedSlots.Count > 0;

        // enable/disable slot buttons
        foreach (var sc in slotControllers)
        {
            var btn = sc.GetComponent<Button>();
            if (btn != null) btn.interactable = active;
        }
    }

    public void BuildSlotControllers()
    {
        ClearSlots();

        int cardCount = inventory.GetSlots().Count;
        if (cardCount == 0) return;

        float handWidth = content.rect.width;
        float maxSpacing = cardWidth * spacingFactor;
        float totalWidth = cardWidth + (cardCount - 1) * maxSpacing;

        float spacing = maxSpacing;
        if (totalWidth > handWidth && cardCount > 1)
        {
            spacing = (handWidth - cardWidth) / (cardCount - 1);
        }

        for (int i = 0; i < cardCount; i++)
        {
            GameObject go = Instantiate(slotPrefab, content);
            RectTransform rect = go.GetComponent<RectTransform>();
            ItemSlotController controller = go.GetComponent<ItemSlotController>();

            if (IsEnemy)
            {
                controller.Activate(false);
            }

            slotControllers.Add(controller);

            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            float x = -handWidth / 2f + cardWidth / 2f + i * spacing;
            rect.anchoredPosition = new Vector2(x, 0);
        }

        RefreshUI();
    }

    private void ClearSlots()
    {
        foreach (var slot in slotControllers)
        {
            Destroy(slot.gameObject);
        }
        slotControllers.Clear();
    }

    public void AddItem(Item item)
    {
        if (inventory.AddItem(item))
        {
            BuildSlotControllers();
        }
    }

    public void RemoveItem(int index)
    {
        inventory.RemoveCard(index);
        BuildSlotControllers();
    }

    public void InitializeUI()
    {
        BuildSlotControllers();
        RefreshUI();
    }



    public void ActivateSlots(List<Item> cards, bool activate)
    {
        foreach(Item card in cards)
        {
            inventory.GetCardSlot(card).canBePlayed = activate;
        }
        RefreshUI();
    }

    public void ForceUnselect()
    {
        foreach(ItemSlotController controller in slotControllers)
        {
            controller.ForceUnselect();
        }
    }

    public void NotYourTurn()
    {
        foreach(ItemSlotController controller in slotControllers)
        {
            controller.NotYourTurn();
        }
    }

    public void YourTurn()
    {
        foreach (ItemSlotController controller in slotControllers)
        {
            controller.YourTurn();
        }
    }

    public void RefreshUI()
    {
        List<InventorySlot> slots = inventory.GetSlots();

        for (int i = 0; i < slotControllers.Count; i++)
        {
            if (i < slots.Count && slots[i] != null && !slots[i].IsEmpty)
            {
                int capturedIndex = i;
                var slot = slots[i];

                slotControllers[i].SetSlot(slot, () =>
                {
                    slotControllers[capturedIndex].Select(selectedSlots);
                });

                slotControllers[i].Activate(slot.canBePlayed);
            }
            else
            {
                slotControllers[i].ClearSlot();
                slotControllers[i].Activate(false);
            }
        }
    }

}