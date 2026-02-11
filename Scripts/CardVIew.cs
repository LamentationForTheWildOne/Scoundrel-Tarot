using UnityEngine;

public class CardVIew : MonoBehaviour
{
    public DeckController.Card cardData;

    public void SetCard(DeckController.Card card)
    {
        cardData = card;
        gameObject.name = card.ToString();

        // Hook visuals here later (sprite, text, etc.)
        Debug.Log($"Spawned {card}");
    }
}
