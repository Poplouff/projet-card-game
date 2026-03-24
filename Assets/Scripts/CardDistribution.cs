using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
public class CardDistribution
{
    private List<Item> cardsShuffled;
    private List<Inventory> playersInventory;

    public void DistribCards(List<Inventory> playersInventory, List<Item> allCards)
    {
        var cardsShuffled = new List<Item>(allCards);
        ShuffleCards(cardsShuffled);

        int playerCount = playersInventory.Count;

        // 1) Distribution
        for (int i = 0; i < cardsShuffled.Count; i++)
        {
            playersInventory[i % playerCount].AddItem(cardsShuffled[i]);
        }

        // 2) Tri de chaque main APRÈS distribution
        foreach (var inventory in playersInventory)
        {
            inventory.SortHand();
        }
    }


    public void ShuffleCards(List<Item> cardsShuffled)
    {
        for (int i = 0; i < cardsShuffled.Count; i++)
        {
            int randomIndex = Random.Range(i, cardsShuffled.Count);
            Item temp = cardsShuffled[i];
            cardsShuffled[i] = cardsShuffled[randomIndex];
            cardsShuffled[randomIndex] = temp;
        }
    }
}