using UnityEngine;
using System.Collections.Generic;

public class RivalAugmenter : MonoBehaviour
{
    public MysteryMan source;
    public List<HorseAugmentations> rivals = new List<HorseAugmentations>();
    public float rivalChance = 0.7f;

    public void RollForRivals()
    {
        foreach(HorseAugmentations rival in rivals)
        {
            if(Random.value >= rivalChance)
            {
                continue;
            }

            Augmentation pick = source.RollOne();
            if(pick != null && rival.Install(pick))
            {
                Debug.Log(rival.name + " got: " + pick.displayname);
            }
        }
    }
}
