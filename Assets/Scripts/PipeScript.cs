using UnityEngine;

public class PipeScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float deadZoneForPipeDestroy = -45f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // This moves the pipe to the left at a speed of moveSpeed units per second. Time.deltaTime is used to ensure that the movement is smooth and consistent regardless of the frame rate.
        transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime; 

        // This checks if the pipe has moved past the dead zone for destruction.
        if (transform.position.x < deadZoneForPipeDestroy)
        {
            Destroy(gameObject);
        }
    }
}
