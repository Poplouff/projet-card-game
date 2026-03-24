using System.Collections.Generic;
using System.Linq;

public static class EnemyAI
{
    // true => l'IA joue (cardsToPlay rempli)
    // false => l'IA passe
    public static bool TryChooseCards(InventoryController enemy, Pile pile, int currentLeadValue, int currentLeadCount, out List<Item> cardsToPlay)
    {
        cardsToPlay = null;

        if (enemy == null) return false;

        var hand = enemy.GetAllItems();
        if (hand == null || hand.Count == 0) return false;

        int minValue = pile.GetMinValueToPlay(out bool canOnlyPlayThatCard, out int numberOfCardNeeded);

        // Début de round : personne n'a encore mené => jouer le "meilleur groupe"
        if (currentLeadCount == 0)
        {
            var chosenGroup = hand.GroupBy(i => i.value).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).FirstOrDefault();

            if (chosenGroup == null) return false;

            cardsToPlay = chosenGroup.ToList();
            return true;
        }

        // Sinon : doit matcher currentLeadCount
        var candidateValues = hand.GroupBy(i => i.value).Where(g => g.Count() >= currentLeadCount).Select(g => g.Key);

        // règle valeur min / exact
        if (canOnlyPlayThatCard)
            candidateValues = candidateValues.Where(v => v == minValue);
        else
            candidateValues = candidateValues.Where(v => v >= currentLeadValue);

        if (!candidateValues.Any())
            return false;

        int chosenValue = candidateValues.OrderBy(v => v).First();
        cardsToPlay = hand.Where(i => i.value == chosenValue).Take(currentLeadCount).ToList();
        return true;
    }
}
