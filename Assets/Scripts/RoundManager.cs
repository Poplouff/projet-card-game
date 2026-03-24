using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RoundManager : MonoBehaviour
{
    private List<InventoryController> ListInventory;

    [SerializeField] private Pile pile;
    [SerializeField] private TextMeshProUGUI turnText;

    private InventoryController playerTurn;
    private int player;

    private InventoryController lastPlayerToPlay = null;

    // per-round (ton “round”) pass tracking + ranking
    private Dictionary<InventoryController, bool> hasPassedThisTurn = new();
    private List<InventoryController> finishedPlayers = new();

    // current “main jouée à battre”
    private int currentLeadValue = 0;
    private int currentLeadCount = 0;

    // token anti double action
    private int currentTurnId = 0;
    private Dictionary<InventoryController, int> allowedTurnId = new();

    public event Action<List<InventoryController>> OnRoundEnd;

    public void StartRound(List<InventoryController> _listInventory, InventoryController firstPlayerToPlay)
    {
        ListInventory = _listInventory;
        playerTurn = firstPlayerToPlay;

        for (int i = 0; i < ListInventory.Count; i++)
            if (ListInventory[i] == playerTurn) player = i;

        hasPassedThisTurn.Clear();
        finishedPlayers.Clear();
        allowedTurnId.Clear();
        currentTurnId = 0;

        foreach (InventoryController inventoryController in ListInventory)
        {
            hasPassedThisTurn[inventoryController] = false;
            allowedTurnId[inventoryController] = 0;
            inventoryController.SetActive(false);
            inventoryController.NotYourTurn();
        }

        lastPlayerToPlay = null;
        currentLeadValue = 0;
        currentLeadCount = 0;

        if (playerTurn != null)
        {
            currentTurnId++;
            allowedTurnId[playerTurn] = currentTurnId;
            playerTurn.SetActive(true);
        }

        UpdateTurnText();

        if (playerTurn != null && playerTurn.IsEnemy)
            StartCoroutine(EnemyTurnCoroutine(playerTurn));
        else
            playerTurn.ActivateSlots(playerTurn.GetAllItems(), true);

        playerTurn.YourTurn();
    }

    public void NextPlayer() => UpdatePlayer();

    public InventoryController UpdatePlayer()
    {
        if (ListInventory == null || ListInventory.Count == 0)
            return null;

        if (finishedPlayers.Count >= Math.Max(0, ListInventory.Count - 1))
            return null;

        playerTurn.NotYourTurn();

        // désactive UI sélection du joueur humain actuel
        if (playerTurn != null && !playerTurn.IsEnemy)
            playerTurn.ActivateSlots(playerTurn.GetAllItems(), false);

        // désactive current
        if (playerTurn != null)
            playerTurn.SetActive(false);

        // next non-finished
        int attempts = 0;
        do
        {
            player = (player + 1) % ListInventory.Count;
            playerTurn = ListInventory[player];

            attempts++;
            if (attempts > ListInventory.Count)
                return null;
        }
        while (finishedPlayers.Contains(playerTurn));   

        // new token
        currentTurnId++;
        allowedTurnId[playerTurn] = currentTurnId;

        playerTurn.SetActive(true);
        UpdateTurnText();

        if (playerTurn.IsEnemy)
        {
            StartCoroutine(EnemyTurnCoroutine(playerTurn));
        }
        else
        {
            List<Item> playable = WhatCardsCanPlayerPlay(playerTurn);
            playerTurn.ActivateSlots(playable, true);
        }

        playerTurn.YourTurn();

        return playerTurn;
    }

    public void Pass(InventoryController controller)
    {
        if (controller == null) return;
        if (controller != playerTurn) return;
        if (!allowedTurnId.TryGetValue(controller, out var token) || token != currentTurnId) return;

        hasPassedThisTurn[controller] = true;
        playerTurn.ForceUnselect();
        UpdatePlayer();

        // fin de round : tous ont passé sauf un
        List<InventoryController> activeNotPassed = ListInventory.Where(p => !finishedPlayers.Contains(p) &&(!hasPassedThisTurn.ContainsKey(p) || !hasPassedThisTurn[p])).ToList();

        if (activeNotPassed.Count == 1)
        {
            var roundWinner = activeNotPassed[0];
            EndTurnAndStartWith(lastPlayerToPlay ?? roundWinner);
        }

        pile.SetPreviousValue(0);
    }

    private void EndTurnAndStartWith(InventoryController starter)
    {
        pile.NewPile();
        pile.SetPreviousValue(0);

        foreach (var key in ListInventory)
            if (!finishedPlayers.Contains(key))
                hasPassedThisTurn[key] = false;

        int idx = ListInventory.IndexOf(starter);
        if (idx >= 0)
        {
            player = idx;
            playerTurn = ListInventory[player];
        }

        currentLeadValue = 0;
        currentLeadCount = 0;
        lastPlayerToPlay = null;

        currentTurnId++;
        allowedTurnId[playerTurn] = currentTurnId;

        playerTurn.SetActive(true);
        UpdateTurnText();

        if (playerTurn.IsEnemy)
        {
            StartCoroutine(EnemyTurnCoroutine(playerTurn));
        }
        else
        {
            List<Item> playable = WhatCardsCanPlayerPlay(playerTurn);
            playerTurn.ActivateSlots(playable, true);
            playerTurn.YourTurn();
        }
    }


    public bool TryToPlay(InventoryController controller, out string reason)
    {
        reason = "";

        if (controller != playerTurn)
        {
            reason = "Ce n'est pas ton tour.";
            return false;
        }
        if (!allowedTurnId.TryGetValue(controller, out var token) || token != currentTurnId)
        {
            reason = "Action non autorisée sur ce tour.";
            return false;
        }

        var cards = controller.GetSelectedCards();
        return PlayRules.ValidatePlay(pile, currentLeadValue, currentLeadCount, cards, out reason);
    }

    public void Play(InventoryController controller)
    {
        if (controller != playerTurn) return;
        if (!allowedTurnId.TryGetValue(controller, out var token) || token != currentTurnId) return;

        if (!TryToPlay(controller, out var reason))
        {
            Debug.Log(reason);
            return;
        }

        var cards = controller.GetSelectedCards();

        foreach (var card in cards)
            controller.RemoveItem(card);

        pile.NewCardsOnTop(new List<Item>(cards));

        currentLeadValue = cards[0].value;
        currentLeadCount = cards.Count;

        lastPlayerToPlay = controller;

        if (currentLeadValue == 15)
        {
            pile.NewPile();

            currentLeadValue = 0;
            currentLeadCount = 0;
            lastPlayerToPlay = null;

            foreach (var p in ListInventory)
                if (!finishedPlayers.Contains(p))
                    hasPassedThisTurn[p] = false;

            EndTurnAndStartWith(controller); // (renomme si tu veux, mais ça fait le job)
            controller.ClearSelectedCards();
            return;
        }



        foreach (var key in ListInventory)
            if (!finishedPlayers.Contains(key))
                hasPassedThisTurn[key] = false;
            
        if (controller.GetAllItems().Count == 0)
        {
            PlayerFinished(controller);
            if (finishedPlayers.Count >= ListInventory.Count - 1)
            {
                EndFullRound();
                return;
            }
        }

        UpdatePlayer();
        controller.ClearSelectedCards();
    }

    public List<Item> WhatCardsCanPlayerPlay(InventoryController playerTurn)
    {
        List<Item> allItemInInv = playerTurn.GetAllItems();
        List<Item> cardsPlayable = new List<Item>();

        int minValue = pile.GetMinValueToPlay(out bool canOnlyPlayThatCard, out int numberOfCardNeeded);

        foreach (Item item in allItemInInv)
        {
            bool valueIsOk = canOnlyPlayThatCard ? (item.value == minValue) : (item.value >= minValue);
            if (!valueIsOk) continue;

            int howMany = NumberOfCardWithThisValue(item.value, playerTurn);
            if (howMany < numberOfCardNeeded) continue;

            if (!cardsPlayable.Contains(item))
                cardsPlayable.Add(item);
        }

        return cardsPlayable;
    }

    public int NumberOfCardWithThisValue(int value, InventoryController invToCheck)
    {
        int count = 0;
        foreach (var card in invToCheck.GetAllItems())
            if (card.value == value) count++;
        return count;
    }

    private void PlayerFinished(InventoryController controller)
    {
        if (controller == null) return;
        if (!finishedPlayers.Contains(controller))
            finishedPlayers.Add(controller);

        if (hasPassedThisTurn.ContainsKey(controller))
            hasPassedThisTurn.Remove(controller);
        if (allowedTurnId.ContainsKey(controller))
            allowedTurnId.Remove(controller);

        controller.SetActive(false);
        Debug.Log($"Player finished: {controller.name}");
    }

    private void EndFullRound()
    {
        List<InventoryController> ranking = new List<InventoryController>(finishedPlayers);
        ranking.AddRange(ListInventory.Where(p => !finishedPlayers.Contains(p)));

        foreach (var ctrl in ListInventory)
            ctrl.SetActive(false);

        OnRoundEnd?.Invoke(ranking);
        if (turnText != null) turnText.text = "Round terminé!";
    }

    private void UpdateTurnText()
    {
        if (turnText == null) return;
        if (playerTurn != null && pile != null)
            turnText.text = $"Turn : {playerTurn.gameObject.name}, Cards Played : {pile.GetPileCount()}";
        else
            turnText.text = "Turn : -";
    }

    private System.Collections.IEnumerator EnemyTurnCoroutine(InventoryController enemy)
    {
        yield return new WaitForSeconds(3f);
        EnemyPlayTurn(enemy);
    }

    private void EnemyPlayTurn(InventoryController enemy)
    {
        if (enemy == null) return;
        if (!allowedTurnId.TryGetValue(enemy, out var token) || token != currentTurnId) return;

        if (!EnemyAI.TryChooseCards(enemy, pile, currentLeadValue, currentLeadCount, out var cardsToPlay))
        {
            Pass(enemy);
            return;
        }

        foreach (var card in cardsToPlay)
            enemy.RemoveItem(card);

        pile.NewCardsOnTop(new List<Item>(cardsToPlay));
        enemy.ClearSelectedCards();

        lastPlayerToPlay = enemy;
        foreach (var key in ListInventory)
            if (!finishedPlayers.Contains(key))
                hasPassedThisTurn[key] = false;

        currentLeadValue = cardsToPlay[0].value;
        currentLeadCount = cardsToPlay.Count;

        if (enemy.GetAllItems().Count == 0)
        {
            PlayerFinished(enemy);
            if (finishedPlayers.Count >= ListInventory.Count - 1)
            {
                EndFullRound();
                return;
            }
        }

        UpdatePlayer();
    }
}
