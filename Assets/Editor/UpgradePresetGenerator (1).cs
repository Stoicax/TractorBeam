#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Editor only. Place in Assets/Editor.
// Ready-made balance presets are in BuildPresets(). Other effect types can be
// configured and generated from the window without adding preset code.
// Re-running a preset creates the missing upgrade or appends missing levels.
// Existing levels, IDs, icons, descriptions and effect assets are left intact.
public sealed class UpgradePresetGenerator : EditorWindow
{
    // Reuse the project's Scriptables/Upgrades folder, even when it is nested.
    // UpgradeData assets are placed in category folders; effect assets go into
    // the existing Upgrades/Effects folder. No parallel Generated tree.
    private const string UpgradeRootSuffix = "/Scriptables/Upgrades";

    // ================================================================
    // PRESETS: add or extend entries here; no need to change the engine.
    // ================================================================

    private const string Metal = "Scrap Metal";
    private const string Copper = "Copper";
    private const string Mechanical = "Mechanical Components";
    private const string Electronic = "Electronic Components";
    private const string Energy = "Energy Cells";

    private static List<Preset> BuildPresets()
    {
        var presets = new List<Preset>();

        // Existing tool upgrades: preserve their current assets.
        // Each entry describes the TOTAL desired level count, not levels to add.
        foreach (string tool in new[] { "Wrench", "Screwdriver", "Drill" })
        {
            string key = tool.ToLowerInvariant();

            presets.Add(P("Tools", key + "_damage", tool + " Damage",
                "Tools", "Increases dismantling damage.",
                L(100, E("DamageUpgradeEffect", F("toolType", tool), F("bonusDamage", 1)),
                    R(Metal, 5)),
                L(250, E("DamageUpgradeEffect", F("toolType", tool), F("bonusDamage", 2)),
                    R(Metal, 10), R(Mechanical, 2)),
                L(500, E("DamageUpgradeEffect", F("toolType", tool), F("bonusDamage", 2)),
                    R(Metal, 20), R(Mechanical, 5))));

            presets.Add(P("Tools", key + "_speed", tool + " Speed",
                "Tools", "Reduces the time between tool uses.",
                L(100, E("UseIntervalUpgradeEffect", F("toolType", tool), F("intervalReduction", 0.05f)),
                    R(Copper, 5)),
                L(250, E("UseIntervalUpgradeEffect", F("toolType", tool), F("intervalReduction", 0.05f)),
                    R(Copper, 10), R(Mechanical, 2)),
                L(500, E("UseIntervalUpgradeEffect", F("toolType", tool), F("intervalReduction", 0.10f)),
                    R(Copper, 15), R(Mechanical, 5))));

            presets.Add(P("Tools", key + "_range", tool + " Range",
                "Tools", "Increases tool range.",
                L(100, E("RangeUpgradeEffect", F("toolType", tool), F("bonusRange", 0.25f)),
                    R(Electronic, 2)),
                L(250, E("RangeUpgradeEffect", F("toolType", tool), F("bonusRange", 0.25f)),
                    R(Electronic, 5), R(Copper, 5)),
                L(500, E("RangeUpgradeEffect", F("toolType", tool), F("bonusRange", 0.50f)),
                    R(Electronic, 10), R(Energy, 2))));
        }

        // Tool unlocks: ToolUnlockEffect uses a ToolData reference.
        presets.Add(P("Tools", "unlock_screwdriver", "Unlock Screwdriver",
            "Tools", "Unlocks and grants the screwdriver.",
            L(150, E("ToolUnlockEffect", F("toolData", new ToolRef("Screwdriver"))),
                R(Metal, 10), R(Copper, 5))));
        presets.Add(P("Tools", "unlock_drill", "Unlock Drill",
            "Tools", "Unlocks and grants the drill.",
            L(350, E("ToolUnlockEffect", F("toolData", new ToolRef("Drill"))),
                R(Metal, 15), R(Mechanical, 5))));

        // Storage: starting inventory. Costs/materials are a provisional preset.
        presets.Add(P("Storage", "inventory_capacity", "Inventory Capacity",
            "Storage", "Increases the player inventory capacity.",
            L(100, E("InventoryCapacityEffect", F("extraSlots", 5)), R(Metal, 5)),
            L(250, E("InventoryCapacityEffect", F("extraSlots", 5)), R(Metal, 10)),
            L(500, E("InventoryCapacityEffect", F("extraSlots", 10)), R(Metal, 15))));

        // New extraction presets: the batch we are implementing now.
        presets.Add(P("Extraction", "extraction_speed", "Extraction Speed",
            "TractorBeams", "Increases the extraction speed of all tractor beams.",
            L(100, E("ExtractionSpeedEffect", F("bonusSpeed", 0.2f)),
                R(Metal, 5), R(Copper, 2)),
            L(250, E("ExtractionSpeedEffect", F("bonusSpeed", 0.2f)),
                R(Metal, 10), R(Copper, 4)),
            L(450, E("ExtractionSpeedEffect", F("bonusSpeed", 0.2f)),
                R(Metal, 15), R(Copper, 6))));

        presets.Add(P("Extraction", "extraction_amount", "Extraction Amount",
            "TractorBeams", "Increases the number of scrap pieces recovered per cycle.",
            L(100, E("ExtractionAmountEffect", F("bonusAmount", 1)),
                R(Metal, 5), R(Mechanical, 2)),
            L(250, E("ExtractionAmountEffect", F("bonusAmount", 1)),
                R(Metal, 10), R(Mechanical, 4)),
            L(450, E("ExtractionAmountEffect", F("bonusAmount", 1)),
                R(Metal, 15), R(Mechanical, 6))));

        presets.Add(P("Extraction", "platform_capacity", "Platform Capacity",
            "Storage", "Increases the capacity of all scrap platforms.",
            L(100, E("PlatformCapacityEffect", F("extraCapacity", 2)), R(Metal, 5)),
            L(250, E("PlatformCapacityEffect", F("extraCapacity", 2)), R(Metal, 10)),
            L(450, E("PlatformCapacityEffect", F("extraCapacity", 2)), R(Metal, 15))));

        // Future content goes here. Example: append a fourth L(...) to an
        // existing P(...) definition to generate only that missing level.
        // Multiple effects: L(...).WithEffect(E(...)).
        // Optional prerequisite: L(...).Requires("inventory_capacity", 1).
        // Prerequisite presets must be processed before dependents.
        return presets;
    }

    // ================================================================
    // Interactive generator: choose a preset or ANY compiled effect.
    // ================================================================

    [SerializeField] private int mode;
    [SerializeField] private int presetIndex = 12;
    [SerializeField] private string effectTypeName;
    [SerializeField] private int totalLevels = 3;
    [SerializeField] private bool overrideAmount;
    [SerializeField] private float amountPerLevel = 1;
    [SerializeField] private float amountStep;
    [SerializeField] private bool advanced;
    [SerializeField] private bool overrideCosts;
    [SerializeField] private int firstCredits = 100;
    [SerializeField] private int creditStep = 150;
    [SerializeField] private bool overrideMaterials;
    [SerializeField] private string materialOne = Metal;
    [SerializeField] private int firstMaterialOne = 5;
    [SerializeField] private int materialOneStep = 5;
    [SerializeField] private string materialTwo = "";
    [SerializeField] private int firstMaterialTwo = 2;
    [SerializeField] private int materialTwoStep = 2;
    [SerializeField] private string customId;
    [SerializeField] private string customName;
    [SerializeField] private string customDescription;
    [SerializeField] private UpgradeCategory customCategory;
    [SerializeField] private Sprite customIcon;
    [SerializeField] private UpgradeData prerequisite;
    [SerializeField] private int prerequisiteLevel = 1;

    private UpgradeEffect draft;
    private SerializedObject draftSerialized;
    private readonly Dictionary<string, float> numericSteps = new Dictionary<string, float>();
    private Vector2 windowScroll;
    private bool initialized;

    [MenuItem("Tools/Upgrade Presets/Generator", false, 0)]
    private static void OpenWindow()
    {
        var window = GetWindow<UpgradePresetGenerator>("Upgrade Generator");
        window.minSize = new Vector2(490, 420);
        window.Show();
    }

    private void OnDisable()
    {
        DestroyDraft();
        initialized = false;
    }

    private void DestroyDraft()
    {
        if (draft != null)
            DestroyImmediate(draft);
        draft = null;
        draftSerialized = null;
        numericSteps.Clear();
    }

    private static Type[] AvailableEffectTypes() =>
        TypeCache.GetTypesDerivedFrom<UpgradeEffect>()
            .Where(t => !t.IsAbstract && !t.ContainsGenericParameters)
            .OrderBy(t => t.FullName).ToArray();

    private void ResetOptions(Preset preset)
    {
        DestroyDraft();
        totalLevels = preset.Levels.Length;
        var numeric = PrimaryNumeric(preset);
        overrideAmount = false;
        amountPerLevel = numeric == null ? 1 : Convert.ToSingle(numeric.Value);
        amountStep = 0;
        overrideCosts = false;
        firstCredits = preset.Levels[0].Credits;
        creditStep = preset.Levels.Length > 1
            ? preset.Levels[1].Credits - firstCredits : 150;
        overrideMaterials = false;
        var reqs = preset.Levels[0].Requirements;
        materialOne = reqs.Length > 0 ? reqs[0].Material : Metal;
        firstMaterialOne = reqs.Length > 0 ? reqs[0].Amount : 5;
        materialOneStep = 5;
        materialTwo = reqs.Length > 1 ? reqs[1].Material : "";
        firstMaterialTwo = reqs.Length > 1 ? reqs[1].Amount : 2;
        materialTwoStep = 2;
        customIcon = null;
        prerequisite = null;
        prerequisiteLevel = 1;
    }

    private void ResetEffect(Type type)
    {
        DestroyDraft();
        if (type == null)
            return;

        effectTypeName = type.FullName;
        draft = (UpgradeEffect)CreateInstance(type);
        draft.hideFlags = HideFlags.HideAndDontSave;
        draftSerialized = new SerializedObject(draft);
        var shortName = type.Name.EndsWith("Effect", StringComparison.Ordinal)
            ? type.Name.Substring(0, type.Name.Length - 6) : type.Name;
        string label = ObjectNames.NicifyVariableName(shortName);
        bool unlock = label.IndexOf("unlock", StringComparison.OrdinalIgnoreCase) >= 0;
        bool beam = type.Name.IndexOf("beam", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    type.Name.IndexOf("extraction", StringComparison.OrdinalIgnoreCase) >= 0;
        if (unlock && beam)
        {
            label = "Unlock Tractor Beam";
            // The runtime effect determines what can be unlocked; here only
            // initialize a numeric count when its serialized default is zero.
            foreach (string fieldName in new[] { "unlockCount", "amount", "beamCount", "amountToUnlock", "count", "beamsToUnlock" })
            {
                var field = draftSerialized.FindProperty(fieldName);
                if (field == null || field.propertyType != SerializedPropertyType.Integer)
                    continue;
                if (field.intValue <= 0)
                    field.intValue = 1;
                break;
            }
            draftSerialized.ApplyModifiedPropertiesWithoutUndo();
        }
        customName = label;
        customId = Slug(label);
        customDescription = label + ".";
        string category = beam ? "TractorBeams" :
            type.Name.IndexOf("Tool", StringComparison.OrdinalIgnoreCase) >= 0 ? "Tools" :
            type.Name.IndexOf("Inventory", StringComparison.OrdinalIgnoreCase) >= 0 ||
            type.Name.IndexOf("Storage", StringComparison.OrdinalIgnoreCase) >= 0 ||
            type.Name.IndexOf("Platform", StringComparison.OrdinalIgnoreCase) >= 0 ? "Storage" :
            type.Name.IndexOf("Robot", StringComparison.OrdinalIgnoreCase) >= 0 ||
            type.Name.IndexOf("Automation", StringComparison.OrdinalIgnoreCase) >= 0 ? "Automation" : "Facilities";
        Enum.TryParse(category, out customCategory);
        totalLevels = type.Name == "ToolUnlockEffect" ? 1 : 3;
        firstCredits = unlock ? 250 : 100;
        creditStep = unlock ? 250 : 150;
        materialOne = Metal;
        firstMaterialOne = unlock ? 10 : 5;
        materialOneStep = 5;
        materialTwo = beam || unlock ? Mechanical : "";
        firstMaterialTwo = 2;
        materialTwoStep = 2;
        customIcon = null;
        prerequisite = null;
        prerequisiteLevel = 1;
        overrideCosts = true;
        overrideMaterials = true;
    }

    private static string Slug(string value)
    {
        return string.Join("_", (value ?? "").ToLowerInvariant()
            .Split(new[] {' ', '-', '_'}, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => new string(s.Where(char.IsLetterOrDigit).ToArray()))
            .Where(s => s.Length > 0));
    }

    private static FieldSpec PrimaryNumeric(Preset preset) =>
        preset.Levels[0].Effects.SelectMany(e => e.Fields)
            .FirstOrDefault(f => f.Value is int || f.Value is float);

    private void OnGUI()
    {
        var presets = BuildPresets();
        var types = AvailableEffectTypes();
        if (!initialized)
        {
            initialized = true;
            presetIndex = Mathf.Clamp(presetIndex, 0, presets.Count - 1);
            if (mode == 0)
                ResetOptions(presets[presetIndex]);
            else
                ResetEffect(types.FirstOrDefault(t => t.FullName == effectTypeName) ?? types.FirstOrDefault());
        }

        windowScroll = EditorGUILayout.BeginScrollView(windowScroll);
        try
        {
            EditorGUILayout.LabelField("Upgrade Generator", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Choose a preset, total levels and effect amounts. All assets and references are generated automatically. Existing levels are never overwritten.",
                MessageType.Info);

            int nextMode = GUILayout.Toolbar(mode, new[] { "Ready-made presets", "Any UpgradeEffect" });
            if (nextMode != mode)
            {
                mode = nextMode;
                if (mode == 0)
                    ResetOptions(presets[presetIndex]);
                else
                    ResetEffect(types.FirstOrDefault(t => t.Name.IndexOf("TractorBeamUnlock", StringComparison.OrdinalIgnoreCase) >= 0)
                        ?? types.FirstOrDefault());
            }

            var beamUnlockType = types.FirstOrDefault(t =>
                t.Name.IndexOf("Unlock", StringComparison.OrdinalIgnoreCase) >= 0 &&
                t.Name.IndexOf("Beam", StringComparison.OrdinalIgnoreCase) >= 0);
            if (beamUnlockType != null && GUILayout.Button("Quick preset: Unlock Tractor Beam"))
            {
                mode = 1;
                ResetEffect(beamUnlockType);
            }

            Preset selected = presets[presetIndex];
            bool singleUnlock;
            if (mode == 0)
            {
                int next = EditorGUILayout.Popup("Upgrade", presetIndex,
                    presets.Select(p => p.Group + " / " + p.Name).ToArray());
                if (next != presetIndex)
                {
                    presetIndex = next;
                    selected = presets[next];
                    ResetOptions(selected);
                }
                singleUnlock = selected.Levels[0].Effects.Any(e => e.ClassName == "ToolUnlockEffect");
                EditorGUILayout.LabelField("Category", selected.Category);
            }
            else
            {
                if (types.Length == 0)
                {
                    EditorGUILayout.HelpBox("No concrete UpgradeEffect classes found.", MessageType.Warning);
                    return;
                }
                int current = Array.FindIndex(types, t => t.FullName == effectTypeName);
                int next = EditorGUILayout.Popup("Effect class", Mathf.Max(0, current),
                    types.Select(t => t.FullName).ToArray());
                if (draft == null || next != current)
                    ResetEffect(types[next]);
                singleUnlock = draft.GetType().Name == "ToolUnlockEffect";
                EditorGUILayout.LabelField("Upgrade", customName);
            }

            using (new EditorGUI.DisabledScope(singleUnlock))
                totalLevels = Mathf.Clamp(EditorGUILayout.IntField("Total levels (not added levels)", totalLevels), 1, 100);
            if (singleUnlock)
            {
                totalLevels = 1;
                EditorGUILayout.HelpBox("A tool unlock is a one-time purchase.", MessageType.None);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Effect per purchased level", EditorStyles.boldLabel);
            if (mode == 0)
            {
                var field = PrimaryNumeric(selected);
                if (field == null)
                    EditorGUILayout.LabelField("Grants the configured tool");
                else
                {
                    overrideAmount = EditorGUILayout.ToggleLeft("Use custom effect amount", overrideAmount);
                    if (overrideAmount)
                    {
                        if (field.Value is int)
                        {
                            amountPerLevel = EditorGUILayout.IntField(ObjectNames.NicifyVariableName(field.Name), Mathf.RoundToInt(amountPerLevel));
                            amountStep = EditorGUILayout.IntField("Extra amount each level", Mathf.RoundToInt(amountStep));
                        }
                        else
                        {
                            amountPerLevel = EditorGUILayout.FloatField(ObjectNames.NicifyVariableName(field.Name), amountPerLevel);
                            amountStep = EditorGUILayout.FloatField("Extra amount each level", amountStep);
                        }
                    }
                    else
                    {
                        EditorGUILayout.LabelField("Preset values", string.Join(" / ", selected.Levels.Select(l =>
                            l.Effects.SelectMany(e => e.Fields).First(f => f.Name == field.Name).Value.ToString())));
                    }
                }
            }
            else
                DrawEffectFields();

            advanced = EditorGUILayout.Foldout(advanced, "Advanced: costs, materials, prerequisites, identity", true);
            if (advanced)
                DrawAdvancedOptions();

            EditorGUILayout.Space();
            Preset plan;
            try
            {
                plan = BuildWindowPreset(selected);
                DrawPlan(plan);
            }
            catch (Exception ex)
            {
                EditorGUILayout.HelpBox(ex.Message, MessageType.Warning);
                return;
            }

            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Generate / extend upgrade", GUILayout.Height(36)))
                    RunPresets(new List<Preset> { plan }, false);
                if (GUILayout.Button("Preview existing assets (Console)"))
                    RunPresets(new List<Preset> { plan }, true);
                if (mode == 0 && GUILayout.Button("Generate all missing ready-made presets"))
                    RunPresets(presets, false);
            }

            EditorGUILayout.HelpBox(
                "Next: assign the generated UpgradeData to your UpgradeUI list. A new effect class must already implement its gameplay logic; this window generates content, not runtime behavior.",
                MessageType.None);
        }
        finally
        {
            EditorGUILayout.EndScrollView();
        }
    }

    private void DrawEffectFields()
    {
        draftSerialized.Update();
        var iterator = draftSerialized.GetIterator();
        bool enterChildren = true;
        while (iterator.NextVisible(enterChildren))
        {
            enterChildren = false;
            if (iterator.propertyPath == "m_Script")
                continue;

            EditorGUILayout.PropertyField(iterator, true);
            if (iterator.propertyType != SerializedPropertyType.Integer &&
                iterator.propertyType != SerializedPropertyType.Float)
                continue;

            string key = iterator.propertyPath;
            numericSteps.TryGetValue(key, out float value);
            EditorGUI.indentLevel++;
            numericSteps[key] = iterator.propertyType == SerializedPropertyType.Integer
                ? EditorGUILayout.IntField("Increase each level", Mathf.RoundToInt(value))
                : EditorGUILayout.FloatField("Increase each level", value);
            EditorGUI.indentLevel--;
        }
        draftSerialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private void DrawAdvancedOptions()
    {
        if (mode == 1)
        {
            customName = EditorGUILayout.TextField("Upgrade name", customName);
            customId = EditorGUILayout.TextField("Stable ID", customId);
            customCategory = (UpgradeCategory)EditorGUILayout.EnumPopup("Category", customCategory);
            customDescription = EditorGUILayout.TextField("Description", customDescription);
        }

        customIcon = (Sprite)EditorGUILayout.ObjectField("Optional icon", customIcon, typeof(Sprite), false);
        if (mode == 0)
            overrideCosts = EditorGUILayout.ToggleLeft("Override preset credit progression", overrideCosts);
        if (mode == 1 || overrideCosts)
        {
            firstCredits = Mathf.Max(0, EditorGUILayout.IntField("Level 1 credits", firstCredits));
            creditStep = Mathf.Max(0, EditorGUILayout.IntField("Extra credits each level", creditStep));
        }
        if (mode == 0)
            overrideMaterials = EditorGUILayout.ToggleLeft("Override preset materials", overrideMaterials);
        if (mode == 1 || overrideMaterials)
        {
            EditorGUILayout.LabelField("Material requirements (blank name = none)", EditorStyles.miniLabel);
            materialOne = EditorGUILayout.TextField("Material 1 (ItemName)", materialOne);
            firstMaterialOne = Mathf.Max(0, EditorGUILayout.IntField("Level 1 amount", firstMaterialOne));
            materialOneStep = Mathf.Max(0, EditorGUILayout.IntField("Extra each level", materialOneStep));
            materialTwo = EditorGUILayout.TextField("Material 2 (ItemName)", materialTwo);
            firstMaterialTwo = Mathf.Max(0, EditorGUILayout.IntField("Level 1 amount", firstMaterialTwo));
            materialTwoStep = Mathf.Max(0, EditorGUILayout.IntField("Extra each level", materialTwoStep));
        }

        prerequisite = (UpgradeData)EditorGUILayout.ObjectField("Optional prerequisite", prerequisite, typeof(UpgradeData), false);
        if (prerequisite != null)
            prerequisiteLevel = Mathf.Max(1, EditorGUILayout.IntField("Required level", prerequisiteLevel));
    }

    private Preset BuildWindowPreset(Preset source)
    {
        var levels = new LevelSpec[totalLevels];
        if (mode == 1 && (draft == null || string.IsNullOrWhiteSpace(customName) ||
                         string.IsNullOrWhiteSpace(customId) || Slug(customId) != customId))
            throw new InvalidOperationException("Set a non-empty name and a stable lowercase ID (letters, digits, underscores).");

        FieldSpec primary = mode == 0 ? PrimaryNumeric(source) : null;
        for (int i = 0; i < totalLevels; i++)
        {
            LevelSpec basis = source.Levels[Mathf.Min(i, source.Levels.Length - 1)];
            int extra = Mathf.Max(0, i - (source.Levels.Length - 1));
            int credits;
            RequirementSpec[] requirements;
            if (mode == 1 || overrideCosts)
                credits = checked(firstCredits + creditStep * i);
            else
            {
                int step = source.Levels.Length > 1
                    ? Mathf.Max(0, basis.Credits - source.Levels[Mathf.Max(0, source.Levels.Length - 2)].Credits)
                    : 150;
                credits = checked(basis.Credits + extra * step);
            }
            if (mode == 1 || overrideMaterials)
            {
                var rows = new List<RequirementSpec>();
                AddMaterial(rows, materialOne, checked(firstMaterialOne + materialOneStep * i));
                AddMaterial(rows, materialTwo, checked(firstMaterialTwo + materialTwoStep * i));
                requirements = rows.ToArray();
            }
            else
            {
                // Extend past the final preset level using the final cost delta
                // for each material. Never alter the original preset entries.
                var previous = source.Levels[Mathf.Max(0, source.Levels.Length - 2)];
                requirements = basis.Requirements.Select(r =>
                {
                    int old = previous.Requirements.Where(p => p.Material == r.Material).Sum(p => p.Amount);
                    int step = Mathf.Max(0, r.Amount - old);
                    return R(r.Material, checked(r.Amount + extra * step));
                }).ToArray();
            }

            List<EffectSpec> effects;
            if (mode == 0)
            {
                effects = basis.Effects.Select(e => E(e.ClassName, e.Fields.Select(f =>
                {
                    if (!overrideAmount || primary == null || f.Name != primary.Name)
                        return f;
                    float value = amountPerLevel + amountStep * i;
                    if (value <= 0 || float.IsNaN(value) || float.IsInfinity(value))
                        throw new InvalidOperationException("Effect amounts must be positive.");
                    if (f.Value is int && Mathf.RoundToInt(value) < 1)
                        throw new InvalidOperationException("Integer effect amounts must be at least one.");
                    object typed = f.Value is int ? (object)Mathf.RoundToInt(value) : value;
                    return F(f.Name, typed);
                }).ToArray())).ToList();
            }
            else
                effects = new List<EffectSpec> { DraftEffectForLevel(i) };

            var level = L(credits, effects[0], requirements);
            foreach (var effect in effects.Skip(1))
                level.WithEffect(effect);
            if (mode == 0)
                level.Prerequisites.AddRange(basis.Prerequisites);
            if (prerequisite != null)
            {
                var serialized = new SerializedObject(prerequisite);
                string id = Required(serialized, "id").stringValue;
                if (string.IsNullOrWhiteSpace(id))
                    throw new InvalidOperationException("The selected prerequisite needs a valid upgrade ID.");
                if (IdentityKey(id) == IdentityKey(mode == 0 ? source.Id : customId))
                    throw new InvalidOperationException("An upgrade cannot require itself.");
                level.Requires(id, prerequisiteLevel);
            }
            levels[i] = level;
        }

        var plan = mode == 0
            ? P(source.Group, source.Id, source.Name, source.Category, source.Description, levels)
            : P("Custom", customId, customName, customCategory.ToString(), customDescription, levels);
        plan.Icon = customIcon;
        return plan;
    }

    private static void AddMaterial(List<RequirementSpec> rows, string material, int amount)
    {
        if (string.IsNullOrWhiteSpace(material) || amount <= 0)
            return;
        int existing = rows.FindIndex(r => Normalize(r.Material) == Normalize(material));
        if (existing < 0)
            rows.Add(R(material.Trim(), amount));
        else
            rows[existing] = R(rows[existing].Material, checked(rows[existing].Amount + amount));
    }

    private EffectSpec DraftEffectForLevel(int index)
    {
        draftSerialized.Update();
        if (draft.GetType().Name == "ToolUnlockEffect" &&
            Required(draftSerialized, "toolData").objectReferenceValue == null)
            throw new InvalidOperationException("Select the ToolData to unlock.");
        var fields = new List<FieldSpec>();
        foreach (var pair in numericSteps)
        {
            var property = Required(draftSerialized, pair.Key);
            if (property.propertyType == SerializedPropertyType.Integer)
                fields.Add(F(pair.Key, checked(property.intValue + Mathf.RoundToInt(pair.Value) * index)));
            else if (property.propertyType == SerializedPropertyType.Float)
            {
                float value = property.floatValue + pair.Value * index;
                if (float.IsNaN(value) || float.IsInfinity(value))
                    throw new InvalidOperationException("Invalid numeric effect value.");
                fields.Add(F(pair.Key, value));
            }
        }

        // Copy the draft asset, including complex serialized values and refs.
        // Numeric fields alone are overridden per level.
        return new EffectSpec(draft.GetType().FullName, fields.ToArray()) { Template = draft };
    }

    private static void DrawPlan(Preset plan)
    {
        EditorGUILayout.LabelField(plan.Name + " — " + plan.Levels.Length + " total levels", EditorStyles.boldLabel);
        foreach (var entry in plan.Levels.Take(12).Select((level, index) => new { level, index }))
        {
            var level = entry.level;
            string mats = string.Join(", ", level.Requirements.Select(r => r.Amount + " " + r.Material));
            string values = string.Join(", ", level.Effects.SelectMany(e => e.Fields)
                .Where(f => f.Value is int || f.Value is float)
                .Select(f => ObjectNames.NicifyVariableName(f.Name) + ": " + f.Value));
            EditorGUILayout.LabelField("Level " + (entry.index + 1) + "   |   " + level.Credits + " CR",
                EditorStyles.boldLabel);
            EditorGUILayout.LabelField(string.Join("  •  ", new[] { mats, values }.Where(s => !string.IsNullOrEmpty(s))),
                EditorStyles.wordWrappedMiniLabel);
        }
        if (plan.Levels.Length > 12)
            EditorGUILayout.LabelField("… " + (plan.Levels.Length - 12) + " additional levels");
    }


    // ================================================================
    // Menu commands
    // ================================================================

    [MenuItem("Tools/Upgrade Presets/Generate All Missing")]
    private static void GenerateAll()
    {
        Run(null, false);
    }

    [MenuItem("Tools/Upgrade Presets/Generate Extraction")]
    private static void GenerateExtraction()
    {
        Run("Extraction", false);
    }

    [MenuItem("Tools/Upgrade Presets/Generate Tools")]
    private static void GenerateTools()
    {
        Run("Tools", false);
    }

    [MenuItem("Tools/Upgrade Presets/Generate Storage")]
    private static void GenerateStorage()
    {
        Run("Storage", false);
    }

    [MenuItem("Tools/Upgrade Presets/Preview All (Console)")]
    private static void PreviewAll()
    {
        Run(null, true);
    }

    private static void Run(string group, bool preview)
    {
        RunPresets(BuildPresets().Where(p => group == null || p.Group == group).ToList(), preview);
    }

    private static void RunPresets(List<Preset> presets, bool preview)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode before generating upgrade assets.");
            return;
        }

        string upgradeRoot;
        try
        {
            upgradeRoot = ResolveUpgradeRoot();
        }
        catch (Exception exception)
        {
            Debug.LogError("[Upgrade Presets] " + exception.Message);
            return;
        }

        var catalog = new AssetCatalog();
        int created = 0, extended = 0, unchanged = 0, errors = 0;
        var changed = new List<Object>();

        foreach (var preset in presets)
        {
            try
            {
                UpgradeData existing = FindExisting(catalog.Upgrades, preset);
                int oldCount = existing == null ? 0 :
                    Required(new SerializedObject(existing), "levels").arraySize;

                if (existing != null && oldCount >= preset.Levels.Length)
                {
                    unchanged++;
                    Debug.Log($"[Upgrade Presets] Kept {existing.name}: {oldCount} existing levels.", existing);
                    continue;
                }

                if (preview)
                {
                    // Validate material and prerequisite references without writing assets.
                    for (int i = oldCount; i < preset.Levels.Length; i++)
                    {
                        foreach (var req in preset.Levels[i].Requirements)
                            catalog.ResolveMaterial(req.Material);
                        foreach (var req in preset.Levels[i].Prerequisites)
                            ResolvePrerequisite(catalog.Upgrades, req.Id, req.Level);
                        var temporary = new List<ScriptableObject>();
                        try
                        {
                            foreach (var spec in preset.Levels[i].Effects)
                                CreateEffect(spec, catalog, temporary);
                        }
                        finally
                        {
                            foreach (var obj in temporary)
                                if (obj != null && !EditorUtility.IsPersistent(obj))
                                    Object.DestroyImmediate(obj);
                        }
                    }
                    if (existing != null && oldCount > 0 && !MatchesSignature(existing, preset))
                        throw new InvalidOperationException("Existing upgrade has a different effect signature.");
                    string destination = existing == null
                        ? ResolveChildFolder(upgradeRoot, preset.Category)
                        : AssetDatabase.GetAssetPath(existing);
                    string effectDestination = ResolveChildFolder(upgradeRoot, "Effects");
                    Debug.Log((existing == null
                        ? $"[Upgrade Presets] Would create {preset.Name} ({preset.Levels.Length} levels)."
                        : $"[Upgrade Presets] Would extend {existing.name}: {oldCount} → {preset.Levels.Length} levels.")
                        + $"\nUpgrade: {destination}\nEffects: {effectDestination}",
                        existing);
                    continue;
                }

                UpgradeData result = GeneratePreset(preset, existing, oldCount, catalog, upgradeRoot);
                if (existing == null)
                {
                    created++;
                    catalog.Upgrades.Add(result);
                }
                else
                {
                    extended++;
                }
                changed.Add(result);
                Debug.Log($"[Upgrade Presets] {preset.Name}: {oldCount} → {preset.Levels.Length} levels.", result);
            }
            catch (Exception exception)
            {
                errors++;
                Debug.LogError($"[Upgrade Presets] {preset.Name}: {exception.Message}");
            }
        }

        if (preview)
        {
            Debug.Log($"[Upgrade Presets] Preview finished: {unchanged} unchanged, {errors} errors. No assets written.");
            return;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (changed.Count > 0)
            Selection.objects = changed.ToArray();

        string summary = $"Created: {created}\nExtended: {extended}\nUnchanged: {unchanged}\nErrors: {errors}";
        Debug.Log("[Upgrade Presets]\n" + summary);
        EditorUtility.DisplayDialog("Upgrade Presets", summary +
            "\n\nSee Console for details. Add newly created upgrades to the appropriate UpgradeUI lists.", "OK");
    }

    // ================================================================
    // Generation engine
    // ================================================================

    private static UpgradeData GeneratePreset(Preset preset, UpgradeData existing, int oldCount, AssetCatalog catalog, string upgradeRoot)
    {
        // If a name/ID matched but the effect type differs, do not append
        // incompatible levels to an existing upgrade.
        if (existing != null && oldCount > 0 && !MatchesSignature(existing, preset))
            throw new InvalidOperationException(
                "An existing asset matched by name/ID, but its effects differ. Review it before extending.");

        string effectFolder = ResolveChildFolder(upgradeRoot, "Effects");
        string upgradeFolder = existing == null
            ? ResolveChildFolder(upgradeRoot, preset.Category)
            : null;

        if (upgradeFolder != null)
            EnsureFolder(upgradeFolder);
        EnsureFolder(effectFolder);

        UpgradeData upgrade = existing != null ? existing : ScriptableObject.CreateInstance<UpgradeData>();
        var newObjects = new List<ScriptableObject>();
        var createdPaths = new List<string>();
        bool appliedToExisting = false;

        if (existing == null)
            newObjects.Add(upgrade);

        try
        {
            var serialized = new SerializedObject(upgrade);

            if (existing == null)
            {
                Required(serialized, "id").stringValue = preset.Id;
                Required(serialized, "upgradeName").stringValue = preset.Name;
                Required(serialized, "description").stringValue = preset.Description;
                SetEnum(Required(serialized, "category"), preset.Category);
                // Placeholder icon: use the first required material's existing icon.
                if (preset.Icon != null)
                    Required(serialized, "icon").objectReferenceValue = preset.Icon;
                else if (preset.Levels[0].Requirements.Length > 0)
                    Required(serialized, "icon").objectReferenceValue =
                        catalog.ResolveMaterial(preset.Levels[0].Requirements[0].Material).Icon;
            }

            var levels = Required(serialized, "levels");
            levels.arraySize = preset.Levels.Length;

            // Do not touch indexes 0 through oldCount - 1.
            for (int i = oldCount; i < preset.Levels.Length; i++)
            {
                LevelSpec spec = preset.Levels[i];
                var level = levels.GetArrayElementAtIndex(i);
                Required(level, "creditCost").intValue = spec.Credits;

                var requirements = Required(level, "requirements");
                requirements.arraySize = spec.Requirements.Length;
                for (int r = 0; r < spec.Requirements.Length; r++)
                {
                    RequirementSpec req = spec.Requirements[r];
                    var entry = requirements.GetArrayElementAtIndex(r);
                    Required(entry, "item").objectReferenceValue = catalog.ResolveMaterial(req.Material);
                    Required(entry, "amount").intValue = req.Amount;
                }

                var prerequisites = Required(level, "prerequisites");
                prerequisites.arraySize = spec.Prerequisites.Count;
                for (int r = 0; r < spec.Prerequisites.Count; r++)
                {
                    var req = spec.Prerequisites[r];
                    var requiredUpgrade = ResolvePrerequisite(catalog.Upgrades, req.Id, req.Level);
                    var entry = prerequisites.GetArrayElementAtIndex(r);
                    Required(entry, "upgrade").objectReferenceValue = requiredUpgrade;
                    Required(entry, "requiredLevel").intValue = req.Level;
                }

                var effects = Required(level, "effects");
                effects.arraySize = spec.Effects.Count;
                for (int e = 0; e < spec.Effects.Count; e++)
                {
                    EffectSpec effectSpec = spec.Effects[e];
                    var effect = CreateEffect(effectSpec, catalog, newObjects);
                    string effectName = $"FX_{preset.Id}_L{i + 1:00}_E{e + 1:00}.asset";
                    string path = AssetDatabase.GenerateUniqueAssetPath($"{effectFolder}/{effectName}");
                    CreateAsset(effect, path, createdPaths);
                    effects.GetArrayElementAtIndex(e).objectReferenceValue = effect;
                }
            }

            // Effects are persistent before their UpgradeData is saved.
            if (existing != null)
            {
                appliedToExisting = true;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(upgrade);
            }
            else
            {
                serialized.ApplyModifiedPropertiesWithoutUndo();
                string path = AssetDatabase.GenerateUniqueAssetPath($"{upgradeFolder}/UPG_{preset.Id}.asset");
                CreateAsset(upgrade, path, createdPaths);
            }

            // Save this upgrade so subsequent presets can reference it.
            AssetDatabase.SaveAssets();
            return upgrade;
        }
        catch
        {
            // If an existing upgrade was modified, undo only the appended levels.
            // Never replace/remove any original level.
            if (appliedToExisting && existing != null)
            {
                var rollback = new SerializedObject(existing);
                Required(rollback, "levels").arraySize = oldCount;
                rollback.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(existing);
            }

            for (int i = createdPaths.Count - 1; i >= 0; i--)
            {
                if (!AssetDatabase.DeleteAsset(createdPaths[i]))
                    Debug.LogWarning($"Could not roll back generated asset: {createdPaths[i]}");
            }

            AssetDatabase.SaveAssets();
            throw;
        }
        finally
        {
            foreach (var obj in newObjects)
                if (obj != null && !EditorUtility.IsPersistent(obj))
                    Object.DestroyImmediate(obj);
        }
    }

    private static UpgradeEffect CreateEffect(
        EffectSpec spec, AssetCatalog catalog, List<ScriptableObject> newObjects)
    {
        // Resolve by class name; this supports both code presets and runtime-discovered
        // concrete effects configured in the Editor window.
        var types = TypeCache.GetTypesDerivedFrom<UpgradeEffect>()
            .Where(t => !t.IsAbstract && !t.ContainsGenericParameters &&
                        (t.Name == spec.ClassName || t.FullName == spec.ClassName))
            .ToArray();

        if (types.Length != 1)
            throw new InvalidOperationException(
                $"Cannot uniquely resolve UpgradeEffect class '{spec.ClassName}'.");

        var effect = spec.Template != null
            ? Object.Instantiate(spec.Template)
            : (UpgradeEffect)ScriptableObject.CreateInstance(types[0]);
        effect.hideFlags = HideFlags.None;
        newObjects.Add(effect);
        var serialized = new SerializedObject(effect);
        foreach (var field in spec.Fields)
        {
            SerializedProperty property = Required(serialized, field.Name);
            SetField(property, field.Value, catalog);
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        return effect;
    }

    private static void SetField(SerializedProperty property, object value, AssetCatalog catalog)
    {
        switch (property.propertyType)
        {
            case SerializedPropertyType.Integer:
                property.intValue = Convert.ToInt32(value);
                break;
            case SerializedPropertyType.Float:
                property.floatValue = Convert.ToSingle(value);
                break;
            case SerializedPropertyType.Boolean:
                property.boolValue = Convert.ToBoolean(value);
                break;
            case SerializedPropertyType.String:
                property.stringValue = Convert.ToString(value);
                break;
            case SerializedPropertyType.Enum:
                SetEnum(property, Convert.ToString(value));
                break;
            case SerializedPropertyType.ObjectReference:
                if (value is ToolRef tool)
                    property.objectReferenceValue = catalog.ResolveTool(tool.TypeName);
                else if (value is MaterialRef material)
                    property.objectReferenceValue = catalog.ResolveMaterial(material.Name);
                else if (value is Object obj)
                    property.objectReferenceValue = obj;
                else
                    throw new InvalidOperationException($"Invalid reference for '{property.propertyPath}'.");
                if (property.objectReferenceValue == null)
                    throw new InvalidOperationException($"Reference rejected for '{property.propertyPath}'.");
                break;
            default:
                throw new InvalidOperationException(
                    $"Unsupported effect field type '{property.propertyType}' for '{property.propertyPath}'.");
        }
    }

    private static void SetEnum(SerializedProperty property, string value)
    {
        int index = Array.IndexOf(property.enumNames, value);
        if (index < 0)
            throw new InvalidOperationException($"'{value}' is not an enum option for '{property.propertyPath}'.");
        property.enumValueIndex = index;
    }

    // ================================================================
    // Discover existing content and avoid duplicate upgrades
    // ================================================================

    private static UpgradeData FindExisting(List<UpgradeData> upgrades, Preset preset)
    {
        var candidates = upgrades.Where(upgrade =>
            MatchesIdentity(upgrade, preset.Id, preset.Name)).Distinct().ToList();

        // The original project used hand-created IDs and asset names.
        // Match those first presets by their known effect signature only
        // when there is no explicit identity match. New presets rely on ID.
        if (candidates.Count == 0 && UsesLegacySignature(preset.Id))
            candidates = upgrades.Where(upgrade => MatchesSignature(upgrade, preset)).Distinct().ToList();

        if (candidates.Count > 1)
        {
            string paths = string.Join(", ", candidates.Select(u => AssetDatabase.GetAssetPath(u)));
            throw new InvalidOperationException($"Multiple existing upgrades match: {paths}. No changes made.");
        }

        return candidates.Count == 1 ? candidates[0] : null;
    }

    private static bool UsesLegacySignature(string id)
    {
        if (id == "inventory_capacity" || id == "unlock_screwdriver" ||
            id == "unlock_drill" || id == "extraction_speed" ||
            id == "extraction_amount" || id == "platform_capacity")
            return true;

        foreach (string tool in new[] { "wrench", "screwdriver", "drill" })
            foreach (string stat in new[] { "damage", "speed", "range" })
                if (id == tool + "_" + stat)
                    return true;

        return false;
    }

    private static bool MatchesIdentity(UpgradeData upgrade, params string[] aliases)
    {
        if (upgrade == null)
            return false;

        var serialized = new SerializedObject(upgrade);
        string id = serialized.FindProperty("id")?.stringValue;
        string name = serialized.FindProperty("upgradeName")?.stringValue;
        var keys = new[] { IdentityKey(id), IdentityKey(name), IdentityKey(upgrade.name) };

        return aliases.Any(alias =>
        {
            string key = IdentityKey(alias);
            return key.Length > 0 && keys.Contains(key);
        });
    }

    private static bool MatchesSignature(UpgradeData upgrade, Preset preset)
    {
        if (upgrade == null || preset.Levels.Length == 0)
            return false;

        var serialized = new SerializedObject(upgrade);
        var levels = serialized.FindProperty("levels");
        if (levels == null || levels.arraySize == 0)
            return false;

        var effects = levels.GetArrayElementAtIndex(0).FindPropertyRelative("effects");
        if (effects == null || effects.arraySize != preset.Levels[0].Effects.Count)
            return false;

        for (int i = 0; i < effects.arraySize; i++)
        {
            var effect = effects.GetArrayElementAtIndex(i).objectReferenceValue as UpgradeEffect;
            var spec = preset.Levels[0].Effects[i];
            if (effect == null ||
                (effect.GetType().Name != spec.ClassName && effect.GetType().FullName != spec.ClassName))
                return false;

            // Distinguish tool upgrades by tool type, not their current bonus.
            var serializedEffect = new SerializedObject(effect);
            if (spec.Template != null)
            {
                var template = new SerializedObject(spec.Template);
                var property = template.GetIterator();
                bool enterChildren = true;
                while (property.NextVisible(enterChildren))
                {
                    enterChildren = false;
                    if (property.propertyPath == "m_Script")
                        continue;
                    var actual = serializedEffect.FindProperty(property.propertyPath);
                    if (actual == null)
                        return false;
                    if (property.propertyType == SerializedPropertyType.Enum &&
                        actual.enumValueIndex != property.enumValueIndex)
                        return false;
                    if (property.propertyType == SerializedPropertyType.ObjectReference &&
                        actual.objectReferenceValue != property.objectReferenceValue)
                        return false;
                }
            }

            foreach (var field in spec.Fields)
            {
                if (field.Name == "toolType")
                {
                    var property = serializedEffect.FindProperty(field.Name);
                    if (property == null ||
                        property.propertyType != SerializedPropertyType.Enum ||
                        property.enumValueIndex < 0 ||
                        property.enumValueIndex >= property.enumNames.Length ||
                        property.enumNames[property.enumValueIndex] != Convert.ToString(field.Value))
                        return false;
                }
                else if (field.Name == "toolData" && field.Value is ToolRef tool)
                {
                    var property = serializedEffect.FindProperty(field.Name);
                    var data = property?.objectReferenceValue as ToolData;
                    if (data == null || data.ToolType.ToString() != tool.TypeName)
                        return false;
                }
            }
        }

        return true;
    }

    private static UpgradeData ResolvePrerequisite(List<UpgradeData> upgrades, string id, int level)
    {
        var matches = upgrades.Where(u => MatchesIdentity(u, id)).ToList();
        if (matches.Count != 1)
            throw new InvalidOperationException($"Cannot uniquely resolve prerequisite '{id}'.");

        int maxLevel = Required(new SerializedObject(matches[0]), "levels").arraySize;
        if (level < 1 || level > maxLevel)
            throw new InvalidOperationException($"Invalid prerequisite level {level} for '{id}'.");

        return matches[0];
    }

    private sealed class AssetCatalog
    {
        public readonly List<UpgradeData> Upgrades = new List<UpgradeData>();
        private readonly List<ItemData> items = new List<ItemData>();

        public AssetCatalog()
        {
            // Load original assets, including subclasses of ItemData.
            // No assumption about where your material folders live.
            foreach (string path in AssetDatabase.GetAllAssetPaths())
            {
                if (!path.StartsWith("Assets/", StringComparison.Ordinal) ||
                    !path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                    continue;

                var item = AssetDatabase.LoadAssetAtPath<ItemData>(path);
                if (item != null)
                    items.Add(item);

                var upgrade = AssetDatabase.LoadAssetAtPath<UpgradeData>(path);
                if (upgrade != null)
                    Upgrades.Add(upgrade);
            }
        }

        public ItemData ResolveMaterial(string wanted)
        {
            var aliases = new List<string> { wanted };
            // Adjust these aliases once if your existing assets use other names.
            switch (wanted)
            {
                case Metal: aliases.AddRange(new[] { "ScrapMetal", "Metal Scrap", "Metal" }); break;
                case Mechanical: aliases.AddRange(new[] { "Mechanical", "MechanicalParts" }); break;
                case Electronic: aliases.AddRange(new[] { "Electronic", "ElectronicParts", "Electronics" }); break;
                case Energy: aliases.AddRange(new[] { "EnergyCell", "Battery" }); break;
            }

            // First prefer the actual ItemName or the exact asset name.
            // Only fall back to broader aliases when no exact match exists.
            var eligible = items.Where(item => item != null && !(item is ToolData)).ToList();
            string exact = Normalize(wanted);
            var matches = eligible.Where(item =>
                Normalize(item.ItemName) == exact || MaterialNameKey(item.name) == exact)
                .Distinct().ToList();

            if (matches.Count == 0)
            {
                var keys = new HashSet<string>(aliases.Select(Normalize));
                matches = eligible.Where(item =>
                    keys.Contains(Normalize(item.ItemName)) || keys.Contains(MaterialNameKey(item.name)))
                    .Distinct().ToList();
            }

            if (matches.Count != 1)
            {
                string names = string.Join(", ", matches.Select(m => AssetDatabase.GetAssetPath(m)));
                throw new InvalidOperationException(
                    $"Expected one material '{wanted}', found {matches.Count}. {names}\n" +
                    "Check ItemName or the aliases in ResolveMaterial().");
            }

            return matches[0];
        }

        public ToolData ResolveTool(string typeName)
        {
            var matches = items.OfType<ToolData>()
                .Where(tool => tool.ToolType.ToString() == typeName)
                .Distinct().ToList();

            if (matches.Count != 1)
                throw new InvalidOperationException(
                    $"Expected one ToolData with ToolType '{typeName}', found {matches.Count}.");

            return matches[0];
        }
    }

    private static string Normalize(string value) =>
        new string((value ?? "").Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant).ToArray());

    private static string IdentityKey(string value)
    {
        string key = Normalize(value);
        foreach (string prefix in new[] { "upgrade", "upg" })
            if (key.StartsWith(prefix, StringComparison.Ordinal))
            {
                key = key.Substring(prefix.Length);
                break;
            }

        if (key.EndsWith("upgrade", StringComparison.Ordinal))
            key = key.Substring(0, key.Length - "upgrade".Length);

        return key;
    }

    private static string MaterialNameKey(string value)
    {
        string key = Normalize(value);
        foreach (string prefix in new[] { "materialsitemdata", "materialitemdata", "itemdata", "material", "mat" })
            if (key.StartsWith(prefix, StringComparison.Ordinal))
            {
                key = key.Substring(prefix.Length);
                break;
            }

        foreach (string suffix in new[] { "materialsitemdata", "materialitemdata", "itemdata", "materialdata", "material" })
            if (key.EndsWith(suffix, StringComparison.Ordinal))
            {
                key = key.Substring(0, key.Length - suffix.Length);
                break;
            }

        return key;
    }

    // ================================================================
    // Asset / serialized-field helpers
    // ================================================================

    private static void CreateAsset(ScriptableObject asset, string path, List<string> createdPaths)
    {
        if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)) || System.IO.File.Exists(path))
            throw new InvalidOperationException($"Asset already exists: {path}");

        AssetDatabase.CreateAsset(asset, path);
        if (AssetDatabase.GetAssetPath(asset) != path)
            throw new InvalidOperationException($"Could not create '{path}'.");

        createdPaths.Add(path);
    }

    private static string ResolveUpgradeRoot()
    {
        var roots = AssetDatabase.GetAllAssetPaths()
            .Where(path => path.StartsWith("Assets/", StringComparison.Ordinal) &&
                path.EndsWith(UpgradeRootSuffix, StringComparison.OrdinalIgnoreCase) &&
                AssetDatabase.IsValidFolder(path))
            .Distinct()
            .ToArray();

        if (roots.Length != 1)
            throw new InvalidOperationException(roots.Length == 0
                ? "No existing Scriptables/Upgrades folder found under Assets. Check the folder name; no new parallel root was created."
                : "Multiple Scriptables/Upgrades folders found: " + string.Join(", ", roots) +
                    ". Resolve the ambiguity before generating assets.");

        return roots[0];
    }

    private static string ResolveChildFolder(string parent, string name)
    {
        // Reuse equivalent names such as Tractor Beams and TractorBeams.
        string key = Normalize(name);
        if (string.IsNullOrEmpty(key))
            throw new InvalidOperationException("Invalid upgrade folder name.");

        var matches = AssetDatabase.GetSubFolders(parent)
            .Where(path => Normalize(path.Substring(path.LastIndexOf('/') + 1)) == key)
            .ToArray();

        if (matches.Length > 1)
            throw new InvalidOperationException("Multiple matching folders for " + name +
                ": " + string.Join(", ", matches));

        return matches.Length == 1 ? matches[0] : parent + "/" + name;
    }

    private static void EnsureFolder(string path)
    {
        var parts = path.Split('/');
        if (parts.Length == 0 || parts[0] != "Assets" ||
            parts.Any(part => string.IsNullOrWhiteSpace(part) || part == "." || part == ".."))
            throw new InvalidOperationException($"Invalid output folder: {path}");

        string parent = "Assets";
        foreach (string child in parts.Skip(1))
        {
            string next = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(parent, child);
                if (!AssetDatabase.IsValidFolder(next))
                    throw new InvalidOperationException($"Could not create folder '{next}'.");
            }
            parent = next;
        }
    }

    private static SerializedProperty Required(SerializedObject obj, string field)
    {
        var prop = obj.FindProperty(field);
        if (prop == null)
            throw new InvalidOperationException(
                $"Missing serialized field '{field}' on {obj.targetObject.GetType().Name}.");
        return prop;
    }

    private static SerializedProperty Required(SerializedProperty parent, string field)
    {
        var prop = parent.FindPropertyRelative(field);
        if (prop == null)
            throw new InvalidOperationException($"Missing serialized field '{parent.propertyPath}.{field}'.");
        return prop;
    }

    // ================================================================
    // Small data types for authoring presets
    // ================================================================

    private static Preset P(string group, string id, string name, string category,
        string description, params LevelSpec[] levels) =>
        new Preset(group, id, name, category, description, levels);

    private static LevelSpec L(int credits, EffectSpec effect, params RequirementSpec[] requirements) =>
        new LevelSpec(credits, effect, requirements);

    private static EffectSpec E(string className, params FieldSpec[] fields) =>
        new EffectSpec(className, fields);

    private static FieldSpec F(string name, object value) => new FieldSpec(name, value);
    private static RequirementSpec R(string material, int amount) => new RequirementSpec(material, amount);

    private sealed class Preset
    {
        public readonly string Group, Id, Name, Category, Description;
        public readonly LevelSpec[] Levels;
        public Sprite Icon;

        public Preset(string group, string id, string name, string category,
            string description, LevelSpec[] levels)
        {
            Group = group; Id = id; Name = name; Category = category;
            Description = description; Levels = levels;
        }
    }

    private sealed class LevelSpec
    {
        public readonly int Credits;
        public readonly RequirementSpec[] Requirements;
        public readonly List<EffectSpec> Effects = new List<EffectSpec>();
        public readonly List<PrerequisiteSpec> Prerequisites = new List<PrerequisiteSpec>();

        public LevelSpec(int credits, EffectSpec effect, RequirementSpec[] requirements)
        {
            if (credits < 0 || requirements.Any(r => r.Amount <= 0))
                throw new ArgumentOutOfRangeException(nameof(credits), "Invalid cost or requirement.");

            Credits = credits;
            Requirements = requirements;
            Effects.Add(effect);
        }

        public LevelSpec WithEffect(EffectSpec effect)
        {
            Effects.Add(effect);
            return this;
        }

        public LevelSpec Requires(string id, int level)
        {
            Prerequisites.Add(new PrerequisiteSpec(id, level));
            return this;
        }
    }

    private sealed class EffectSpec
    {
        public readonly string ClassName;
        public readonly FieldSpec[] Fields;
        public UpgradeEffect Template;
        public EffectSpec(string className, FieldSpec[] fields)
        { ClassName = className; Fields = fields; }
    }

    private sealed class FieldSpec
    {
        public readonly string Name;
        public readonly object Value;
        public FieldSpec(string name, object value) { Name = name; Value = value; }
    }

    private sealed class RequirementSpec
    {
        public readonly string Material;
        public readonly int Amount;
        public RequirementSpec(string material, int amount) { Material = material; Amount = amount; }
    }

    private sealed class PrerequisiteSpec
    {
        public readonly string Id;
        public readonly int Level;
        public PrerequisiteSpec(string id, int level) { Id = id; Level = level; }
    }

    private sealed class ToolRef
    {
        public readonly string TypeName;
        public ToolRef(string typeName) { TypeName = typeName; }
    }

    private sealed class MaterialRef
    {
        public readonly string Name;
        public MaterialRef(string name) { Name = name; }
    }
}
#endif
