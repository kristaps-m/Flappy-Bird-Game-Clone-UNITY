using System;
using UnityEngine;
using UnityEngine.InputSystem;
/*
To Console.WriteLine in Unity:

Debug.LogError("Test - - -1- -1-");
 
*/
public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rigidBody; // This is a reference to the Rigidbody2D component attached to the same GameObject as this script. It allows us to manipulate the physics properties of the bird, such as applying forces or changing its velocity.
    readonly Keyboard keyboard = Keyboard.current;
    public float flapStrength;
    public LogicScript logic;
    public bool birdIsAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // gameObject.name = "Birds New Name"; // When game starts it changes the name of game object to "Birds New Name";
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (keyboard.spaceKey.wasPressedThisFrame && birdIsAlive) // This checks if the space key was pressed down during this frame. If it was, the code inside the if statement will be executed. For beginers it can be written as: "Input.GetKeyDown(KeyCode.Space) == true";
        {
            // Debug.LogError("Space key was pressed!");
            rigidBody.linearVelocityY += flapStrength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.GameOver();
        birdIsAlive = false;
    }
}
