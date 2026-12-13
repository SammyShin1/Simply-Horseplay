using UnityEngine;
using UnityEngine.Splines;
using System.Collections;
using System.Collections.Generic;

public class RaceManager : MonoBehaviour
{
    public SplineContainer track;
    public List<HorseRacer> horses = new List<HorseRacer>();
    public GameUI ui;

    public event System.Action<List<HorseRacer>> OnRaceFinished;

    private bool raceRunning = false;

    public void ResetRace()
    {
        StopAllCoroutines();
        raceRunning = false;

        foreach(HorseRacer horse in horses)
        {
            horse.ResetForRace();
        }
    }

    public void StartRace()
    {
        ResetRace();

        float lapLength = track.CalculateLength();

        foreach(HorseRacer horse in horses)
        {
            horse.raceDistance = lapLength;
        }

        StartCoroutine(RaceRoutine());
    }

    IEnumerator RaceRoutine()
    {
        for(int i = 3; i > 0; i--)
        {
            ui.ShowMessage(i.ToString());
            yield return new WaitForSeconds(1f);
        }

        ui.ShowMessage("Go!");

        foreach(HorseRacer horse in horses)
        {
            horse.racing = true;
        }

        raceRunning = true;
    }

    void Update()
    {
        if(!raceRunning)
        {
            return;
        }

        foreach(HorseRacer horse in horses)
        {
            if(!horse.finished)
            {
                return;
            }
        }

        raceRunning = false;

        List<HorseRacer> finishOrder = new List<HorseRacer>(horses);
        finishOrder.Sort((a, b) => a.finishTime.CompareTo(b.finishTime));

        OnRaceFinished?.Invoke(finishOrder);
    }
}