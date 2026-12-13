using UnityEngine;

public class HorseRacer : MonoBehaviour
{
    public float maxSpeed = 10f;
    public float acceleration = 5f;
    public float stamina = 100f;
    public float staminaDrain = 2f;

    public float luck = 0.08f;

    public float currentSpeed = 0f;
    public float currentStamina = 0f;
    public float distance = 0f;
    public bool racing = true;
    public bool finished = false;

    public float raceDistance = 0f;
    public float finishTime = 0f;

    HorseAugmentations augmentations;
    float form = 1f;
    float raceTime = 0f;

    void Awake()
    {
        augmentations = GetComponent<HorseAugmentations>();
        racing = false;
    }

    public void ResetForRace()
    {
        racing = false;
        finished = false;
        currentSpeed = 0f;
        distance = 0f;
        raceTime = 0f;
        finishTime = 0f;
        currentStamina = Stat(StatType.Stamina, stamina);
        form = Random.Range(1f - luck, 1f + luck);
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

        float topSpeed = Stat(StatType.MaxSpeed, maxSpeed) * form;
        float accel = Stat(StatType.Acceleration, acceleration);
        float maxStamina = Stat(StatType.Stamina, stamina);
        float drain = Stat(StatType.StaminaDrain, staminaDrain);

        currentStamina = Mathf.Max(0f, currentStamina - drain * Time.deltaTime);

        float fatigue = maxStamina > 0f ? currentStamina / maxStamina : 0f;
        float targetSpeed = topSpeed * Mathf.Lerp(0.6f, 1f, fatigue);

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accel * Time.deltaTime);
        distance += currentSpeed * Time.deltaTime;
        raceTime += Time.deltaTime;

        if(raceDistance > 0f && distance >= raceDistance)
        {
            finishTime = raceTime - (distance - raceDistance) / currentSpeed;
            distance = raceDistance;
            currentSpeed = 0f;
            finished = true;
        }
    }
}