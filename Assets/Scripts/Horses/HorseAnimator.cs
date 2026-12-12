using UnityEngine;

public class HorseAnimator : MonoBehaviour
{
    public HorseRacer racer;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool running = racer.racing && !racer.finished;
        animator.SetBool("IsRunning", running);

        if(running)
        {
            animator.speed = Mathf.Max(0.3f, racer.currentSpeed / racer.maxSpeed);
        } else 
        {
            animator.speed = 1f;
        }
    }
}
