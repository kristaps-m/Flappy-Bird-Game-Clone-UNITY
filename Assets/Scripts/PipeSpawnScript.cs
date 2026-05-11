using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 4f; // This variable determines how often pipes will be spawned. A value of 4 means that a new pipe will be spawned every 4 seconds.
    private float timer = 0f; // This variable is used to keep track of the time that has passed since the last pipe was spawned. It starts at 0 and will be incremented by Time.deltaTime in the Update method.
    public float heightOffset = 10f; // This variable is used to determine the range of heights at which the pipes can be spawned. A value of 10 means that the pipes can be spawned anywhere within a vertical range of 10 units above or below the position of the PipeSpawnScript's GameObject.

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0f; // After spawning a pipe, we reset the timer to 0 so that it can start counting up again until it reaches the spawnRate threshold for the next pipe to be spawned.
        }
    }

    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset; // This calculates the lowest possible y-coordinate for the pipe by subtracting the heightOffset from the y-coordinate of the PipeSpawnScript's GameObject.
        float highestPoint = transform.position.y + heightOffset; // This calculates the highest possible y-coordinate for the pipe by adding the heightOffset to the y-coordinate of the PipeSpawnScript's GameObject.

        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation); // This line creates a new instance of the pipe GameObject at the position and rotation of the PipeSpawnScript's GameObject. The Instantiate function is used to create a copy of the pipe prefab in the scene.
    }
}
