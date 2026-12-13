using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PartSlot
{
    public BodyPart part;

    public MeshFilter meshFilter;
    [System.NonSerialized] public MeshRenderer meshRenderer;
    [System.NonSerialized] public Mesh originalMesh;
    [System.NonSerialized] public Material[] originalMaterials;
    [System.NonSerialized] public Vector3 originalPosition;
    [System.NonSerialized] public Quaternion originalRotation;
    [System.NonSerialized] public Vector3 originalScale;
}

public class HorseAugmentations : MonoBehaviour
{
    public List<PartSlot> partSlots = new List<PartSlot>();
    public Transform effectRoot;
    public List<Augmentation> installed = new List<Augmentation>();

    static readonly int ColorId = Shader.PropertyToID("_Color");
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    readonly List<GameObject> spawnedEffects = new List<GameObject>();
    MaterialPropertyBlock block;

    void Awake()
    {
        if(effectRoot == null)
        {
            effectRoot = transform;
        }
        block = new MaterialPropertyBlock();
        CaptureOriginals();
        RefreshVisuals();
    }

    void CaptureOriginals()
    {
        foreach (PartSlot slot in partSlots)
        {
            if(slot.meshFilter == null)
            {
                continue;
            }

            Transform t = slot.meshFilter.transform;
            slot.meshRenderer = slot.meshFilter.GetComponent<MeshRenderer>();
            slot.originalMesh = slot.meshFilter.sharedMesh;
            slot.originalMaterials = slot.meshRenderer != null ? slot.meshRenderer.sharedMaterials : null;
            slot.originalPosition = t.localPosition;
            slot.originalRotation = t.localRotation;
            slot.originalScale = t.localScale;
        }
    }

    public float Apply(StatType stat, float baseValue)
    {
        float flat = 0f;
        float percent = 0f;

        foreach(Augmentation aug in installed)
        {
            if(aug == null)
            {
                continue;
            }
            
            foreach(StatModifier mod in aug.modifiers)
            {
                if(mod.stat != stat)
                {
                    continue;
                }
                if(mod.mode == ModifierMode.Linear)
                {
                    flat += mod.value;
                } else
                {
                    percent += mod.value;
                }
            }
        }

        return Mathf.Max(0f, (baseValue + flat) * (1f + percent / 100f));
    }

    public bool Install(Augmentation aug)
    {
        if(aug == null)
        {
            return false;
        }

        installed.Add(aug);
        RefreshVisuals();
        return true;
    }

    public bool Remove(Augmentation aug)
    {
        bool removed = installed.Remove(aug);
        if(removed)
        {
            RefreshVisuals();
        }
        return removed;
    }

    PartReplacement FindReplacement(BodyPart part)
    {
        for(int i = installed.Count - 1; i >= 0; i--)
        {
            Augmentation aug = installed[i];
            if(aug == null)
            {
                continue;
            }

            foreach(PartReplacement replacement in aug.partReplacements)
            {
                if(replacement.part == part && replacement.mesh != null)
                {
                    return replacement;
                }
            }
        }

        return null;
    }

    [ContextMenu("Refresh Visuals")]
    void RefreshVisuals()
    {
        if(!Application.isPlaying)
        {
            return;
        }

        foreach(GameObject effect in spawnedEffects)
        {
            if(effect != null)
            {
                Destroy(effect);
            }
        }
        spawnedEffects.Clear();

        Color? tint = null;
        foreach(Augmentation aug in installed)
        {
            if(aug != null && aug.useTint)
            {
                tint = aug.tint;
            }
        }

        foreach(PartSlot slot in partSlots)
        {
            if(slot.meshFilter == null || slot.originalMesh == null)
            {
                continue;
            }

            PartReplacement replacement = FindReplacement(slot.part);
            ShowPart(slot, replacement);

            bool skipTint = replacement != null && replacement.ignoreTint;
            SetTint(slot.meshRenderer, skipTint ? null : tint);
        }

        foreach(Augmentation aug in installed)
        {
            if(aug != null && aug.visualPrefab != null)
            {
                spawnedEffects.Add(Instantiate(aug.visualPrefab, effectRoot));
            }
        }
    }

    void ShowPart(PartSlot slot, PartReplacement replacement)
    {
        Transform t = slot.meshFilter.transform;

        slot.meshFilter.sharedMesh = slot.originalMesh;
        if(slot.meshRenderer != null)
        {
            slot.meshRenderer.sharedMaterials = slot.originalMaterials;
        }
        t.localPosition = slot.originalPosition;
        t.localRotation = slot.originalRotation;
        t.localScale = slot.originalScale;

        if(replacement == null)
        {
            return;
        }

        slot.meshFilter.sharedMesh = replacement.mesh;

        if(slot.meshRenderer != null && replacement.material != null)
        {
            slot.meshRenderer.sharedMaterial = replacement.material;
        }

        Vector3 multiplier = replacement.scaleMultiplier == Vector3.zero
        ? Vector3.one : replacement.scaleMultiplier;

        t.localPosition += replacement.positionOffset;
        t.localRotation *= Quaternion.Euler(replacement.rotationOffset);
        t.localScale = Vector3.Scale(slot.originalScale, multiplier);
    }

    void SetTint(Renderer r, Color? tint)
    {
        if(r == null)
        {
            return;
        }

        if(tint == null)
        {
            r.SetPropertyBlock(null);
            return;
        }

        block.Clear();
        block.SetColor(ColorId, tint.Value);
        block.SetColor(BaseColorId, tint.Value);
        r.SetPropertyBlock(block);
    }
}
