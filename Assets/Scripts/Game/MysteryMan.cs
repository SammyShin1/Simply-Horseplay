using System.Collections.Generic;
using UnityEngine;

public class MysteryMan : MonoBehaviour
{
    public List<Augmentation> pool = new List<Augmentation>();
    public int offersPerVisit = 3;

    public List<Augmentation> RollOffers()
    {
        List<Augmentation> candidates = pool.FindAll(a => a != null);
        List<Augmentation> offers = new List<Augmentation>();

        while(offers.Count < offersPerVisit && candidates.Count > 0)
        {
            int i = Random.Range(0, candidates.Count);
            offers.Add(candidates[i]);
            candidates.RemoveAt(i);
        }

        return offers;
    }

    public Augmentation RollOne()
    {
        return pool.Count > 0 ? pool[Random.Range(0, pool.Count)] : null;
    }
}
