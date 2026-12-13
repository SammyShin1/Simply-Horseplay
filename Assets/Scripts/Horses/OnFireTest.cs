using UnityEngine;

public class InstallOnFireTest : MonoBehaviour
{
    public Augmentation onFire;

    void Start()
    {
        GetComponent<HorseAugmentations>().Install(onFire);
    }
}