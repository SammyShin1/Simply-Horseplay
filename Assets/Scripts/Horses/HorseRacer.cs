using UnityEngine;

public class HorseRacer : MonoBehaviour
{
    public float maxSpeed = 10f;
    public float acceleration = 5f;

    public float currentSpeed = 0f;
    public float distance = 0f;
    public bool racing = true;
    public bool finished = false;

    public float raceDistance = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!racing || finished)
        {
            return;
        }

        currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        distance += currentSpeed * Time.deltaTime;

        if(raceDistance > 0f && distance >= raceDistance)
        {
            distance = raceDistance;
            currentSpeed = 0f;
            finished = true;
        }
    }
}