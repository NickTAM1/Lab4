using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Needed to reload the scene

public class SimpleCookingGame : MonoBehaviour
{
    [Header("Game Setup")]
    public string[] recipeOrder;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;

    [Header("Reward")]
    public GameObject finalResultImage;
    // NEW: The button that appears at the end
    public GameObject finishButton;

    private int currentStepIndex = 0;
    private int score = 0;

    void Start()
    {
        feedbackText.text = "Start Cooking! Click the items in order.";
        UpdateScoreText();

        // 1. Hide the result image
        if (finalResultImage != null)
            finalResultImage.SetActive(false);

        // 2. Hide the finish button
        if (finishButton != null)
            finishButton.SetActive(false);
    }

    public void ClickIngredient(string ingredientName)
    {
        if (currentStepIndex >= recipeOrder.Length) return;

        string requiredName = recipeOrder[currentStepIndex];

        if (ingredientName == requiredName)
        {
            // Correct
            currentStepIndex++;
            score += 20;
            feedbackText.text = "Good! Added " + ingredientName + ".";

            // Check if finished
            if (currentStepIndex >= recipeOrder.Length)
            {
                feedbackText.text = "DELICIOUS! Final Score: " + score;

                // Show the Burger
                if (finalResultImage != null)
                    finalResultImage.SetActive(true);

                // Show the Button
                if (finishButton != null)
                    finishButton.SetActive(true);
            }
        }
        else
        {
            // Wrong
            score -= 10;
            feedbackText.text = "Wrong! We need " + requiredName + "!";
        }

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    // Connect this function to your new Button to restart the game
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}