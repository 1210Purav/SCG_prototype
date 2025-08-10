using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class DeckManager : MonoBehaviour
{
    [Header("Deck Setup")]
    public List<GameObject> cardPrefabs; // Assign your 52 cards here
    private List<GameObject> deck = new List<GameObject>();

    [Header("Gameplay")]
    public Transform playerHandArea; // Where cards will appear
    private Card lastDrawnCard; // Tracks the current visible card
    private int score = 0;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI feedbackText;
    public Button higherButton; // Assign your "Higher" button in Inspector
    public Button lowerButton;  // Assign your "Lower" button in Inspector

    [Header("UI - Extra")]
    public GameObject resetButton; // Assign your Reset button here in Inspector

    private void AssignCardValues()
    {
        foreach (var prefab in cardPrefabs)
        {
            Card cardData = prefab.GetComponent<Card>();
            if (cardData == null) cardData = prefab.AddComponent<Card>();

            string name = prefab.name.ToLower();

            if (name.Contains("Heart")) cardData.suit = "Hearts";
            else if (name.Contains("Diamond")) cardData.suit = "Diamonds";
            else if (name.Contains("Club")) cardData.suit = "Clubs";
            else if (name.Contains("Spade")) cardData.suit = "Spades";

            if (name.Contains("Ace")) cardData.value = 14;
            else if (name.Contains("King")) cardData.value = 13;
            else if (name.Contains("Queen")) cardData.value = 12;
            else if (name.Contains("Jack")) cardData.value = 11;
            else
            {
                foreach (var part in name.Split('_'))
                {
                    if (int.TryParse(part, out int num))
                    {
                        cardData.value = num;
                        break;
                    }
                }
            }
        }
    }

    void Start()
    {
        AssignCardValues();
        ShuffleDeck();
        DrawStartingCard();
        if (resetButton != null)
            resetButton.SetActive(false); // Hide reset button at start
    }

    public void ShuffleDeck()
    {
        deck = new List<GameObject>(cardPrefabs);

        for (int i = 0; i < deck.Count; i++)
        {
            int randomIndex = Random.Range(i, deck.Count);
            GameObject temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    private void DrawStartingCard()
    {
        if (deck.Count == 0) return;

        foreach (Transform child in playerHandArea)
        {
            Destroy(child.gameObject);
        }

        GameObject firstCardGO = deck[0];
        deck.RemoveAt(0);

        GameObject firstCard = Instantiate(firstCardGO, playerHandArea.position, Quaternion.identity);
        firstCard.transform.SetParent(playerHandArea, false);

        lastDrawnCard = firstCard.GetComponent<Card>();

        updateScoreUI();

        EnableButtons(true); // Make sure buttons are active at game start
    }

    public void GuessHigher()
    {
        DrawAndCheck(true);
    }

    public void GuessLower()
    {
        DrawAndCheck(false);
    }

    private void DrawAndCheck(bool guessedHigher)
    {
        foreach (Transform child in playerHandArea)
        {
            Destroy(child.gameObject);
        }

        if (deck.Count == 0)
        {
            StartCoroutine(ShowFeedback("Game Over! Final Score: " + score, Color.cyan, 3f));
            EnableButtons(false);

            if (resetButton != null)
                resetButton.SetActive(true); // Show reset button

            return;
        }

        GameObject nextCardGO = deck[0];
        deck.RemoveAt(0);

        GameObject nextCard = Instantiate(nextCardGO, playerHandArea.position, Quaternion.identity);
        nextCard.transform.SetParent(playerHandArea, false);

        Card nextCardData = nextCard.GetComponent<Card>();
        int lastVal = lastDrawnCard.value;
        int nextVal = nextCardData.value;

        if (nextVal == lastVal)
        {
            StartCoroutine(ShowFeedback("Equal value!", Color.yellow));
            updateScoreUI();
        }
        else
        {
            bool isHigher = nextVal > lastVal;

            if ((guessedHigher && isHigher) || (!guessedHigher && !isHigher))
            {
                score++;
                updateScoreUI();
                StartCoroutine(ShowFeedback("Correct! Score: " + score, Color.green));
            }
            else
            {
                updateScoreUI();
                StartCoroutine(ShowFeedback("Wrong! Final Score: " + score, Color.red));
            }
        }

        lastDrawnCard = nextCardData;

        // ✅ Check here too — if deck is empty after drawing, end game
        if (deck.Count == 0)
        {
            StartCoroutine(ShowFeedback("Game Over! Final Score: " + score, Color.cyan, 3f));
            EnableButtons(false);

            if (resetButton != null)
                resetButton.SetActive(true);
        }
    }
    private IEnumerator ShowFeedback(string message, Color color, float duration = 1f)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = color;
        }

        yield return new WaitForSeconds(duration);

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
    }

    public void ResetGame()
    {
        if (resetButton != null)
            resetButton.SetActive(false); // Hide reset button again
        // 1. Clear all cards from the table
        foreach (Transform card in playerHandArea)
        {
            Destroy(card.gameObject);
        }

        // 2. Reset score and UI
        score = 0;
        updateScoreUI();

        // 3. Rebuild and shuffle deck
        ShuffleDeck();

        // 4. Draw first card for new game
        DrawStartingCard();

        // 5. Re-enable guess buttons
        EnableButtons(true);

        // 6. Clear feedback text
        if (feedbackText != null)
        {
            feedbackText.text = "";
        }

        Debug.Log("Game reset.");
    }

    public void updateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void EnableButtons(bool state)
    {
        if (higherButton != null) higherButton.interactable = state;
        if (lowerButton != null) lowerButton.interactable = state;
    }
}
