using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int playerScore = 0;
    // This is a reference to a UI Text component that will be used to display the player's score on the screen.
    // You can assign this reference in the Unity Editor by dragging and dropping the Text component from your UI canvas onto this field in the LogicScript component.
    public Text scoreText;
    public GameObject gameOverScreen; // "Play Again" button and "Game Over" text!

    public void IncrementScore(int scoreToAdd)
    {
        // This line increments the player's score by 1 each time the IncrementScore method is called.
        playerScore = playerScore + scoreToAdd;
        // This line updates the text of the scoreText UI element to reflect the new score.
        // The ToString() method is used to convert the integer playerScore into a string format that can be displayed in the UI.
        scoreText.text = playerScore.ToString(); 
        // Debug.LogError($"This is player's score -> {playerScore}");
    }

    public void RestartGame()
    {
        // This line reloads the current active scene, effectively restarting the game. SceneManager.GetActiveScene().name retrieves the name of the currently active scene, and SceneManager.LoadScene() loads that scene again.)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true); // Shows Button and Game Over text if player dies.
    }







    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{

    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}
}
