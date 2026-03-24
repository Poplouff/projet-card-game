using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private Pile pile;
    [SerializeField] private Sprite[] sprites;

    [SerializeField] private GameObject endPanel;

    private CardDistribution distributor;
    private List<InventoryController> players;   // tes controllers
    private List<Inventory> inventories;         // tes inventories
    private List<Item> allCards;                 // ton deck
        
    private void Awake()
    {
        allCards = new List<Item>();
        inventories = new List<Inventory>();
        players = new List<InventoryController>();
        distributor = new();

        if (sprites.Length != 52)
        {
            Debug.LogError("Le deck doit contenir 52 sprites !");
        }
        int index = 0;

        for (int i = 1; i <= 13; i++)
        {
            for (int suit = 1; suit <= 4; suit++)
            {
                int value = i;
                if (value == 1) value = 14;
                else if (value == 2) value = 15;

                allCards.Add(new Item(sprites[index], value, suit));
                index++;
            }
        }
    }
    private void Start()
    {
        endPanel.SetActive(false);

        roundManager.OnRoundEnd += OnRoundEnd;
    }

    private void OnRoundEnd(List<InventoryController> ranking)
    {
        foreach (InventoryController player in players)
        {
            player.ForceUnselect();
            player.NotYourTurn();
            player.SetActive(false);
        }

        endPanel.SetActive(true);
    }

    public void Replay()
    {
        endPanel.SetActive(false);

        pile.NewPile();
        pile.SetPreviousValue(0);

        foreach (var inv in inventories)
            inv.Clear();

        distributor.DistribCards(inventories, allCards);

        foreach (InventoryController player in players)
        {
            player.SetActive(true);
            player.ForceUnselect();
            player.NotYourTurn();
            player.RefreshUI();
        }

        roundManager.StartRound(players, players[0]); // ou random
    }

    public void StartGame()
    {
        pile.NewPile();
        pile.SetPreviousValue(0);

        foreach (var inv in inventories)
            inv.Clear();

        distributor.DistribCards(inventories, allCards);

        foreach (var inventoryCtrl in players)
            inventoryCtrl.InitializeUI();

        if (players.Count == 0 || inventories.Count == 0)
        {
            Debug.LogError("players ou inventories est vide. Vérifie AddInventory/AddInventoryController.");
            return;
        }

        roundManager.StartRound(players, players[Random.Range(0, players.Count)]);
    }



    public void AddInventory(Inventory inventory)
    {
        inventories.Add(inventory);
    }

    public void AddInventoryController(InventoryController controller)
    {
        players.Add(controller);
    }
}
