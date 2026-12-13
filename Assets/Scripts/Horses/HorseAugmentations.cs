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
    bool originalsCaptured;

    void Awake()
    {
        EnsureInitialized();
        RefreshVisuals();
    }

    void EnsureInitialized()
    {
        if(effectRoot == null)
        {
            effectRoot = transform;
        }
        if(block == null)
        {
            block = new MaterialPropertyBlock();
        }
        if(!originalsCaptured)
        {
            CaptureOriginals();
            originalsCaptured = true;
        }
    }

    void CaptureOriginals()
    {
        foreach (PartSlot slot in partSlots)
        {
            if(slot == null)
            {
                continue;
            }

            // Prefab assets can serialize a MeshFilter from the source model instead
            // of the corresponding filter on this horse instance. Resolve that
            // reference against this instance before caching its original mesh.
            if(slot.meshFilter == null || (!slot.meshFilter.transform.IsChildOf(transform) && slot.meshFilter.transform != transform))
            {
                string filterName = slot.meshFilter != null ? slot.meshFilter.name : null;
                Mesh sourceMesh = slot.meshFilter != null ? slot.meshFilter.sharedMesh : null;
                slot.meshFilter = FindPartMeshFilter(slot.part, filterName, sourceMesh);
            }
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

    MeshFilter FindPartMeshFilter(BodyPart part, string preferredName, Mesh preferredMesh)
    {
        MeshFilter[] localFilters = GetComponentsInChildren<MeshFilter>(true);
        if(!string.IsNullOrEmpty(preferredName))
        {
            foreach(MeshFilter localFilter in localFilters)
            {
                if(localFilter.name == preferredName)
                {
                    return localFilter;
                }
            }
        }
        if(preferredMesh != null)
        {
            foreach(MeshFilter localFilter in localFilters)
            {
                if(localFilter.sharedMesh == preferredMesh)
                {
                    return localFilter;
                }
            }
        }

        string partName = part.ToString().ToLowerInvariant();
        foreach(MeshFilter localFilter in localFilters)
        {
            string meshName = localFilter.name.ToLowerInvariant().Replace("_", " ").Replace("-", " ");
            if(meshName.Contains(partName))
            {
                return localFilter;
            }
            if(part == BodyPart.Torso && (meshName.Contains("body") || meshName.Contains("torso")))
            {
                return localFilter;
            }
            if(part == BodyPart.FrontLeftLeg && IsLegMatch(meshName, "front", "left")) return localFilter;
            if(part == BodyPart.FrontRightLeg && IsLegMatch(meshName, "front", "right")) return localFilter;
            if(part == BodyPart.BackLeftLeg && IsLegMatch(meshName, "back", "left")) return localFilter;
            if(part == BodyPart.BackRightLeg && IsLegMatch(meshName, "back", "right")) return localFilter;
        }

        return null;
    }

    static bool IsLegMatch(string name, string direction, string side)
    {
        bool directionMatches = direction == "front"
            ? name.Contains("front") || name.Contains("fore")
            : name.Contains("back") || name.Contains("hind") || name.Contains("rear");
        return directionMatches && name.Contains(side) && (name.Contains("leg") || name.Contains("hoof"));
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

        EnsureInitialized();
        installed.Add(aug);
        RefreshVisuals();
        return true;
    }

    public bool Remove(Augmentation aug)
    {
        bool removed = installed.Remove(aug);
        if(removed)
        {
            EnsureInitialized();
            RefreshVisuals();
        }
        return removed;
    }

    public void CopyFrom(HorseAugmentations other)
    {
        if(other == null || other == this)
        {
            return;
        }

        EnsureInitialized();
        installed = new List<Augmentation>(other.installed);
        RefreshVisuals();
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
    public void RefreshVisuals()
    {
        if(!Application.isPlaying)
        {
            return;
        }

        EnsureInitialized();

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
            if(slot == null || slot.meshFilter == null || slot.originalMesh == null)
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
