using System.Collections.Generic;
using UnityEngine;

public enum StatType
{
    MaxSpeed,
    Acceleration,
    Stamina,
    StaminaDrain
}

public enum ModifierMode
{
    Linear,
    Percent
}

[System.Serializable]
public class StatModifier
{
    public StatType stat;
    public ModifierMode mode;
    public float value;
}

public enum BodyPart
{
    Head,
    Torso,
    Tail,
    FrontLeftLeg,
    FrontRightLeg,
    BackLeftLeg,
    BackRightLeg
}

[System.Serializable]
public class PartReplacement
{
    public BodyPart part;
    public Mesh mesh;
    public Material material;
    public bool ignoreTint;
    public Vector3 positionOffset = Vector3.zero;
    public Vector3 rotationOffset = Vector3.zero;
    public Vector3 scaleMultiplier = Vector3.one;
}

[CreateAssetMenu(fileName = "NewAugmentation", menuName = "Horse Race/Augmentation")]
public class Augmentation : ScriptableObject
{
    public string displayname;
    public int cost = 100;
    public string flavor = "";
    public List<StatModifier> modifiers = new List<StatModifier>();

    public bool useTint;
    public Color tint = Color.green; // for color (if there is one)
    public GameObject visualPrefab; // for vfx
    public List<PartReplacement> partReplacements = new List<PartReplacement>();

    public string GetHint()
    {
        List<string> buffs = new List<string>();
        List<string> nerfs = new List<string>();
        List<string> visualEffects = new List<string>();

        foreach(StatModifier mod in modifiers)
        {
            float impact = mod.value;
            if(impact == 0f)
            {
                continue;
            }

            bool increase = impact > 0f;
            string phrase = Describe(mod.stat, increase, Strength(Mathf.Abs(impact)));
            bool beneficial = mod.stat == StatType.StaminaDrain ? !increase : increase;
            
            if(beneficial) {
                buffs.Add(phrase);
            } else
            {
                nerfs.Add(phrase);
            }
        }

        string text = flavor.Trim();
        if(useTint)
        {
            visualEffects.Add("changes the horse's color");
        }
        if(visualPrefab != null)
        {
            visualEffects.Add("adds a visual effect");
        }
        if(partReplacements.Exists(replacement => replacement != null && replacement.mesh != null))
        {
            visualEffects.Add("changes the horse's appearance");
        }

        if(buffs.Count == 0 && nerfs.Count == 0 && visualEffects.Count == 0)
        {
            return (text + " No effect configured yet.").Trim();
        }
        if(buffs.Count > 0)
        {
            text += " Effects: " + string.Join(", ", buffs) + ".";
        }
        if(nerfs.Count > 0)
        {
            text += " Side Effects: " + string.Join(", ", nerfs) + ".";
        }
        if(visualEffects.Count > 0)
        {
            text += " Visuals: " + string.Join(", ", visualEffects) + ".";
        }
        return text.Trim();
    }

    static string Strength(float percent)
    {
        if(percent < 10f)
        {
            return "slightly";
        } else if(percent < 25f)
        {
            return "moderately";
        } else
        {
            return "dramatically";    
        }
    }

    static string Describe(StatType stat, bool increase, string strength)
    {
        if(stat == StatType.MaxSpeed)
        {
            return increase ? strength + " faster" : strength + " slower";
        } else if(stat == StatType.Acceleration)
        {
            return increase ? strength + " quicker to accelerate" : strength + " slower to accelerate";
        } else if(stat == StatType.Stamina)
        {
            return increase ? strength + " more stamina" : strength + " less stamina";
        } else
        {
            return increase ? "tires " + strength + " faster" : "tires " + strength + " slower";
        }
    }
}
