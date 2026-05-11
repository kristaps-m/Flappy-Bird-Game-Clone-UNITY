using UnityEngine;

public class MiddlePipeScoreTrigerer : MonoBehaviour
{
    public LogicScript logic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3)
        {
            logic.IncrementScore(1);
        }
        // AI or autocomplete suggested this below
        //if (other.gameObject.name == "Bird")
        //{
        //    GameObject.Find("Logic").GetComponent<LogicScript>().IncrementScore();
        //}
    }
}
