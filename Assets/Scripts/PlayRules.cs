using System.Collections.Generic;

public static class PlayRules
{
    public static bool ValidatePlay(Pile pile, int currentLeadValue, int currentLeadCount, List<Item> cards, out string reason)
    {
        reason = "";

        if (cards == null || cards.Count == 0)
        {
            reason = "Aucune carte sélectionnée.";
            return false;
        }

        // Toutes même valeur
        int playedValue = cards[0].value;
        for (int i = 1; i < cards.Count; i++)
        {
            if (cards[i].value != playedValue)
            {
                reason = "Toutes les cartes doivent avoir la même valeur.";
                return false;
            }
        }

        int minValue = pile.GetMinValueToPlay(out bool canOnlyPlayThatCard, out int numberOfCardNeeded);

        // Première main du round (pile vide + aucun lead) => OK
        if (numberOfCardNeeded == 0 && currentLeadCount == 0)
            return true;

        // Si quelqu’un a déjà “mené” dans le round, on doit matcher le nombre
        if (currentLeadCount > 0 && cards.Count != currentLeadCount)
        {
            reason = $"Tu dois jouer {currentLeadCount} carte(s).";
            return false;
        }

        // Si aucun lead mais pile impose un nombre (cas possible selon ta Pile)
        if (currentLeadCount == 0 && numberOfCardNeeded != 0 && cards.Count != numberOfCardNeeded)
        {
            reason = $"Tu dois jouer {numberOfCardNeeded} carte(s).";
            return false;
        }

        int effectiveMin = (currentLeadCount > 0) ? currentLeadValue : minValue;

        // Exact/Only : si on suit un lead, tu utilisais PreviousValue==leadValue pour forcer exact
        bool effectiveCanOnly = (currentLeadCount > 0)
            ? (pile.PreviousValue == currentLeadValue)
            : canOnlyPlayThatCard;

        bool valueOk = effectiveCanOnly ? (playedValue == effectiveMin) : (playedValue >= effectiveMin);
        if (!valueOk)
        {
            reason = effectiveCanOnly
                ? $"Tu dois jouer exactement {effectiveMin}."
                : $"Tu dois jouer une valeur >= {effectiveMin}.";
            return false;
        }

        return true;
    }
}
