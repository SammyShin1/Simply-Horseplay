using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using System.Collections.Generic;

public class RaceManager : MonoBehaviour
{
    public SplineContainer track;
    public List<HorseRacer> horses = new List<HorseRacer>();
    private List<HorseRacer> finishOrder = new List<HorseRacer>();
    private bool raceRunning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float lapLength = track.CalculateLength();

        foreach (HorseRacer horse in horses)
        {
            horse.racing = false;
            horse.distance = 0f;
            horse.raceDistance = lapLength;
        }

        StartCoroutine(RaceRoutine());
    }

    IEnumerator RaceRoutine()
    {
        for(int i = 3; i > 0; i--)
        {
            Debug.Log(i);
            yield return new WaitForSeconds(1f);
        }

        Debug.Log("Go!");

        foreach(HorseRacer horse in horses)
        {
            horse.racing = true;
        }

        raceRunning = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(!raceRunning)
        {
            return;
        }

        foreach (HorseRacer horse in horses)
        {
            if(horse.finished && !finishOrder.Contains(horse))
            {
                finishOrder.Add(horse);
            }
        }

        if(finishOrder.Count == horses.Count)
        {
            raceRunning = false;
            Debug.Log("Race over! Winner: " + finishOrder[0].name);
        }
    }
}
