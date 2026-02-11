using System.Collections.Generic;
using UnityEngine;

public class DeckController : MonoBehaviour
{
    public GameObject cardPrefab;

    public enum Suit
    {
        Swords,
        Cups,
        Batons,
        Coins
    }

    public enum Rank
    {
        Ace = 1,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King
    }

    [System.Serializable]
    public struct Card
    {
        public Suit suit;
        public Rank rank;

        public Card(Suit suit, Rank rank)
        {
            this.suit = suit;
            this.rank = rank;
        }

        public override string ToString()
        {
            return $"{rank} of {suit}";
        }
    }

    private List<Card> deck = new List<Card>();

    public Transform spawnOrigin;
    public Vector3 offset = new Vector3(0.03f, 0f, 0f);
    public int cardsToSpawn;

    void Awake()
    {
        BuildDeck();
        Shuffle();
        SpawnCards();
    }

    public void BuildDeck()
    {
        deck.Clear();

        foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
            {
                deck.Add(new Card(suit, rank));
            }
        }
        cardsToSpawn = deck.Count;
    }

    public void Shuffle()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            int randomIndex = Random.Range(i, deck.Count);
            Card temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    public void SpawnCards()
    {
        Vector3 spawnPos = spawnOrigin.position;

        for (int i = 0; i < cardsToSpawn; i++)
        {
            var drawn = DrawCard();
            if (!drawn.HasValue)
                return;

            GameObject cardObj = Instantiate(
                cardPrefab,
                spawnPos,
                Quaternion.identity
            );

            CardVIew view = cardObj.GetComponent<CardVIew>();
            if (view != null)
                view.SetCard(drawn.Value);

            spawnPos += offset;
        }
    }

    public Card? DrawCard()
    {
        if (deck.Count == 0)
        {
            Debug.LogWarning("Deck is empty!");
            return null;
        }

        Card drawnCard = deck[0];
        deck.RemoveAt(0);
        return drawnCard;
    }
}
