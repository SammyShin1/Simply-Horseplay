using UnityEngine;

public class HorseRacer : MonoBehaviour
{
    public float maxSpeed = 10f;
    public float acceleration = 5f;
    public float stamina = 100f;
    public float staminaDrain = 2f;

    public float currentSpeed = 0f;
    public float currentStamina = 0f;
    public float distance = 0f;
    public bool racing = true;
    public bool finished = false;

    public float raceDistance = 0f;
    HorseAugmentations augmentations;

    void Awake()
    {
        augmentations = GetComponent<HorseAugmentations>();
    }

    void Start()
    {
        ResetForRace();
    }

    public void ResetForRace()
    {
        currentSpeed = 0f;
        distance = 0f;
        finished = false;
        currentStamina = Stat(StatType.Stamina, stamina);
    }

    float Stat(StatType type, float baseValue)
    {
        return augmentations != null ? augmentations.Apply(type, baseValue) : baseValue;
    }

    // Update is called once per frame
    void Update()
    {
        if(!racing || finished)
        {
            return;
        }

        float topSpeed = Stat(StatType.MaxSpeed, maxSpeed);
        float accel = Stat(StatType.Acceleration, acceleration);
        float maxStamina = Stat(StatType.Stamina, stamina);
        float drain = Stat(StatType.StaminaDrain, staminaDrain);

        currentStamina = Mathf.Max(0f, currentStamina - drain * Time.deltaTime);

        float fatigue = maxStamina > 0f ? currentStamina / maxStamina : 0f;
        float targetSpeed = topSpeed * Mathf.Lerp(0.6f, 1f, fatigue);

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accel * Time.deltaTime);
        distance += currentSpeed * Time.deltaTime;

        if(raceDistance > 0f && distance >= raceDistance)
        {
            distance = raceDistance;
            currentSpeed = 0f;
            finished = true;
        }
    }
}