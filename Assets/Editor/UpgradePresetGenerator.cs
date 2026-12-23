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

        // New mining progression. Keep the original presets and their indices.
        // Add new upgrades only when the corresponding enum values exist.
        var toolNames = Enum.GetNames(typeof(ToolType));
        if (toolNames.Contains("Hammer"))
        {
            AppendNewToolStatPresets(presets, "Hammer", "Hammer");
            // First purchase after selling raw minerals: credits only, so no
            // circular dependency on materials recovered with Wrench.
            presets.Add(P("Tools", "unlock_wrench", "Unlock Wrench",
                "Tools", "Unlocks and grants the wrench.",
                L(100, E("ToolUnlockEffect", F("toolData", new ToolRef("Wrench"))))));
        }

        string torch = new[] { "Blowtorch", "BlowTorch", "Torch", "WeldingTorch" }
            .FirstOrDefault(name => toolNames.Contains(name));
        if (torch != null)
        {
            AppendNewToolStatPresets(presets, torch, "Blowtorch");
            presets.Add(P("Tools", "unlock_" + torch.ToLowerInvariant(), "Unlock Blowtorch",
                "Tools", "Unlocks and grants the blowtorch.",
                L(650, E("ToolUnlockEffect", F("toolData", new ToolRef(torch))),
                    R(Metal, 20), R(Mechanical, 8), R(Electronic, 5))));
        }

        // Future content goes here. Example: append a fourth L(...) to an
        // existing P(...) definition to generate only that missing level.
        // Multiple effects: L(...).WithEffect(E(...)).
        // Optional prerequisite: L(...).Requires("inventory_capacity", 1).
        // Prerequisite presets must be processed before dependents.
        return presets;
    }

    private static void AppendNewToolStatPresets(List<Preset> presets, string tool, string label)
    {
        string key = tool.ToLowerInvariant();
        presets.Add(P("Tools", key + "_damage", label + " Damage",
            "Tools", "Increases dismantling damage.",
            L(100, E("DamageUpgradeEffect", F("toolType", tool), F("bonusDamage", 1)), R(Metal, 5)),
            L(250, E("DamageUpgradeEffect", F("toolType", tool), F("bonusDamage", 2)), R(Metal, 10), R(Mechanical, 2)),
            L(500, E("DamageUpgradeEffect", F("toolType", tool), F("bonusDamage", 2)), R(Metal, 20), R(Mechanical, 5))));
        presets.Add(P("Tools", key + "_speed", label + " Speed",
            "Tools", "Reduces the time between tool uses.",
            L(100, E("UseIntervalUpgradeEffect", F("toolType", tool), F("intervalReduction", .05f)), R(Copper, 5)),
            L(250, E("UseIntervalUpgradeEffect", F("toolType", tool), F("intervalReduction", .05f)), R(Copper, 10), R(Mechanical, 2)),
            L(500, E("UseIntervalUpgradeEffect", F("toolType", tool), F("intervalReduction", .1f)), R(Copper, 15), R(Mechanical, 5))));
        presets.Add(P("Tools", key + "_range", label + " Range",
            "Tools", "Increases tool range.",
            L(100, E("RangeUpgradeEffect", F("toolType", tool), F("bonusRange", .25f)), R(Electronic, 2)),
            L(250, E("RangeUpgradeEffect", F("toolType", tool), F("bonusRange", .25f)), R(Electronic, 5), R(Copper, 5)),
            L(500, E("RangeUpgradeEffect", F("toolType", tool), F("bonusRange", .5f)), R(Electronic, 10), R(Energy, 2))));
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

    private void OnEnable()
    {
        autoRegisterUpgrades = EditorPrefs.GetBool(RegistrationPreferenceKey, true);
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
        contentPage = GUILayout.Toolbar(Mathf.Clamp(contentPage, 0, 4),
            new[] { "Upgrades", "Tool assets", "Salvage profiles", "Materials", "Scrap items" });
        if (contentPage != 0)
        {
            DrawContentPage();
            return;
        }

        var presets = BuildPresets();
        var types = AvailableEffectTypes();
        presetIndex = Mathf.Clamp(presetIndex, 0, presets.Count - 1);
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

            DrawUpgradeRegistration();
            EditorGUILayout.Space();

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
                    RunPresets(new List<Preset> { plan }, false, GetAutomaticRegistrationTarget(), autoRegisterUpgrades);
                if (GUILayout.Button("Preview existing assets (Console)"))
                    RunPresets(new List<Preset> { plan }, true);
                if (mode == 0 && GUILayout.Button("Generate all missing ready-made presets"))
                    RunPresets(presets, false, GetAutomaticRegistrationTarget(), autoRegisterUpgrades);
            }

            EditorGUILayout.HelpBox(
                "When automatic registration is enabled, the generated UpgradeData is added to the selected UpgradeUI. Save the scene to retain the references. A new effect class must already implement its gameplay logic.",
                MessageType.None);
        }
        finally
        {
            EditorGUILayout.EndScrollView();
        }
    }

    // ================================================================
    // ToolData, SalvageProfile, MaterialsItemData and ScrapItemData authoring (no runtime changes).
    // Never replace hand-authored assets. Explicit profile catalog append is opt-in.
    // ================================================================

    [SerializeField] private int contentPage;
    [SerializeField] private string draftToolType = "Hammer";
    [SerializeField] private string draftToolName;
    [SerializeField] private string draftToolDescription;
    [SerializeField] private int draftDamage = 5;
    [SerializeField] private float draftInterval = .5f;
    [SerializeField] private float draftRange = 2f;
    [SerializeField] private ToolUseMode draftUseMode;
    [SerializeField] private ToolData prefabTemplate;
    [SerializeField] private GameObject draftWorldPrefab;
    [SerializeField] private DismantleTool draftHeldPrefab;
    [SerializeField] private Sprite draftToolIcon;

    [SerializeField] private int profilePreset;
    [SerializeField] private string profileName;
    [SerializeField] private string profileDescription;
    [SerializeField] private Sprite profileIcon;
    [SerializeField] private int profileMin = 5;
    [SerializeField] private int profileMax = 5;
    [SerializeField] private List<ScrapItemData> profileEntries = new List<ScrapItemData>();

    private static readonly string[] ProfileNames =
        { "Civilian Wreckage", "Industrial Wreckage", "Asteroid Field", "Custom" };

    [MenuItem("Tools/Upgrade Presets/Content Generator")]
    private static void OpenContentWindow()
    {
        var window = GetWindow<UpgradePresetGenerator>("Upgrade Generator");
        window.minSize = new Vector2(490, 420);
        window.contentPage = 2;
        window.Show();
    }

    [MenuItem("Tools/Upgrade Presets/Generate Test Salvage Profiles")]
    private static void GenerateTestProfilesMenu() => GenerateTestProfiles();

    private static List<T> LoadProjectAssets<T>() where T : ScriptableObject
    {
        return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Select(path => AssetDatabase.LoadAssetAtPath<T>(path))
            .Where(asset => asset != null)
            .Distinct()
            .ToList();
    }

    private static string ContentRoot()
    {
        string upgrades = ResolveUpgradeRoot();
        return upgrades.Substring(0, upgrades.LastIndexOf('/'));
    }

    private void DrawContentPage()
    {
        windowScroll = EditorGUILayout.BeginScrollView(windowScroll);
        try
        {
            EditorGUILayout.HelpBox(
                "Creates assets inside your existing Scriptables tree. Existing assets are kept; the explicit profile append action only adds missing references. Nothing is assigned to scenes automatically.",
                MessageType.Info);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (contentPage == 1)
                    DrawToolAssets();
                else if (contentPage == 2)
                    DrawSalvageProfiles();
                else if (contentPage == 3)
                    DrawMaterialAssets();
                else
                    DrawScrapAssets();
            }
        }
        finally
        {
            EditorGUILayout.EndScrollView();
        }
    }

    private void DrawToolAssets()
    {
        string[] names = Enum.GetNames(typeof(ToolType));
        if (names.Length == 0)
        {
            EditorGUILayout.HelpBox("ToolType has no values.", MessageType.Error);
            return;
        }

        if (string.IsNullOrEmpty(draftToolName))
        {
            if (!names.Contains(draftToolType))
                draftToolType = names.Contains("Wrench") ? "Wrench" : names[0];
            ResetToolValues(draftToolType);
            if (prefabTemplate == null)
            {
                var tools = LoadProjectAssets<ToolData>();
                prefabTemplate = tools.FirstOrDefault(t => t.ToolType.ToString() == "Wrench")
                    ?? tools.FirstOrDefault();
                CopyToolReferences();
            }
        }

        int selected = Array.IndexOf(names, draftToolType);
        int next = EditorGUILayout.Popup("Tool type", Mathf.Max(0, selected), names);
        if (next != selected)
            ResetToolValues(names[next]);

        if (!names.Contains("Hammer"))
            EditorGUILayout.HelpBox("Append Hammer to ToolType to enable its preset. Append Blowtorch (or Torch) when needed. Do not reorder existing enum values.", MessageType.Info);

        draftToolName = EditorGUILayout.TextField("Item name", draftToolName);
        draftToolDescription = EditorGUILayout.TextField("Description", draftToolDescription);
        draftDamage = Mathf.Max(1, EditorGUILayout.IntField("Damage", draftDamage));
        draftInterval = Mathf.Max(.01f, EditorGUILayout.FloatField("Use interval (s)", draftInterval));
        draftRange = Mathf.Max(.1f, EditorGUILayout.FloatField("Range", draftRange));
        draftUseMode = (ToolUseMode)EditorGUILayout.EnumPopup("Use mode", draftUseMode);
        if (GUILayout.Button("Reset stats to preset"))
            ResetToolValues(draftToolType);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Prefab and icon references", EditorStyles.boldLabel);
        prefabTemplate = (ToolData)EditorGUILayout.ObjectField("Existing tool template", prefabTemplate, typeof(ToolData), false);
        using (new EditorGUI.DisabledScope(prefabTemplate == null))
        {
            if (GUILayout.Button("Copy world prefab, held prefab, icon and use mode"))
                CopyToolReferences();
        }
        draftWorldPrefab = (GameObject)EditorGUILayout.ObjectField("World prefab", draftWorldPrefab, typeof(GameObject), false);
        draftHeldPrefab = (DismantleTool)EditorGUILayout.ObjectField("Held prefab", draftHeldPrefab, typeof(DismantleTool), false);
        draftToolIcon = (Sprite)EditorGUILayout.ObjectField("Icon", draftToolIcon, typeof(Sprite), false);
        EditorGUILayout.HelpBox("The references can be shared as placeholders. Replace them with your final tool assets later. ToolData is injected by the existing runtime when equipped or dropped.", MessageType.None);

        if (GUILayout.Button("Create selected ToolData", GUILayout.Height(32)))
            RunContentAction(() =>
            {
                var result = CreateToolAsset(draftToolType, draftToolName, draftToolDescription,
                    draftDamage, draftInterval, draftRange, draftUseMode, draftWorldPrefab,
                    draftHeldPrefab, draftToolIcon);
                Selection.activeObject = result;
            });

        if (GUILayout.Button("Create all missing planned tools (shared placeholder references)"))
            RunContentAction(CreateAllPlannedTools);

        if (GUILayout.Button("Generate / extend upgrades for selected tool"))
            RunContentAction(() =>
            {
                // Refuse to generate unlocks for a tool which has not been authored.
                var catalog = new AssetCatalog();
                catalog.ResolveTool(draftToolType);
                string key = draftToolType.ToLowerInvariant();
                var presets = BuildPresets().Where(p => p.Group == "Tools" &&
                    (p.Id.StartsWith(key + "_", StringComparison.Ordinal) || p.Id == "unlock_" + key)).ToList();
                if (presets.Count == 0)
                    throw new InvalidOperationException("No ready-made upgrades for this tool. Use Any UpgradeEffect.");
                RunPresets(presets, false, GetAutomaticRegistrationTarget(), autoRegisterUpgrades);
            });

        EditorGUILayout.HelpBox("Existing ToolData is matched by ToolType, not filename. An existing asset is kept unchanged. Runtime starting tools still need assigning. Generated upgrades use the registration settings in the Upgrades tab.", MessageType.None);
    }

    private void ResetToolValues(string typeName)
    {
        draftToolType = typeName;
        GetToolDefaults(typeName, out draftToolName, out draftDamage, out draftInterval, out draftRange);
        draftToolDescription = "Dismantling tool: " + draftToolName + ".";
    }

    private static void GetToolDefaults(string typeName, out string label, out int damage, out float interval, out float range)
    {
        label = ObjectNames.NicifyVariableName(typeName);
        damage = 5;
        interval = .5f;
        range = 2f;
        switch (typeName)
        {
            case "Hammer": damage = 5; interval = .7f; range = 2f; break;
            case "Wrench": damage = 5; interval = .5f; range = 2f; break;
            case "Screwdriver": damage = 3; interval = .35f; range = 1.8f; break;
            case "Drill": damage = 8; interval = .65f; range = 2f; break;
            case "Torch":
            case "Blowtorch":
            case "BlowTorch":
            case "WeldingTorch": label = "Blowtorch"; damage = 8; interval = .5f; range = 2.2f; break;
        }
    }

    private void CopyToolReferences()
    {
        if (prefabTemplate == null)
            return;
        draftWorldPrefab = prefabTemplate.Prefab;
        draftHeldPrefab = prefabTemplate.HeldPrefab;
        draftToolIcon = prefabTemplate.Icon;
        draftUseMode = prefabTemplate.ToolUseMode;
    }

    private static ToolData CreateToolAsset(string typeName, string label, string description,
        int damage, float interval, float range, ToolUseMode useMode,
        GameObject world, DismantleTool held, Sprite icon)
    {
        if (!Enum.GetNames(typeof(ToolType)).Contains(typeName))
            throw new InvalidOperationException("Add " + typeName + " to ToolType before creating its asset.");

        var existing = LoadProjectAssets<ToolData>().Where(t => t.ToolType.ToString() == typeName).ToList();
        if (existing.Count > 1)
            throw new InvalidOperationException("Several ToolData assets have type " + typeName + ". Resolve duplicates first.");
        if (existing.Count == 1)
        {
            Debug.Log("[Content Presets] Kept existing tool: " + existing[0].name, existing[0]);
            return existing[0];
        }

        if (string.IsNullOrWhiteSpace(label) || damage <= 0 ||
            float.IsNaN(interval) || float.IsInfinity(interval) || interval < .01f ||
            float.IsNaN(range) || float.IsInfinity(range) || range < .1f)
            throw new InvalidOperationException("Invalid tool name or stats.");

        if (!Enum.IsDefined(typeof(ToolUseMode), useMode))
            throw new InvalidOperationException("Choose a valid tool use mode.");
        if (world == null || !EditorUtility.IsPersistent(world) || !world.TryGetComponent<EquipmentWorldItem>(out _))
            throw new InvalidOperationException("Assign a persistent world prefab with EquipmentWorldItem on its root.");
        if (held == null || !EditorUtility.IsPersistent(held))
            throw new InvalidOperationException("Assign a held prefab with DismantleTool, or copy references from a working tool.");

        string dir = ResolveChildFolder(ContentRoot(), "Tools");
        string path = dir + "/Tool_" + typeName + ".asset";
        var data = CreateInstance<ToolData>();
        try
        {
            var so = new SerializedObject(data);
            RequiredAny(so, "itemName", "displayName", "nameItem").stringValue = label;
            var desc = so.FindProperty("description") ?? so.FindProperty("itemDescription");
            if (desc != null && desc.propertyType == SerializedPropertyType.String)
                desc.stringValue = description;
            Required(so, "maxStack").intValue = 1;
            RequiredAny(so, "prefab", "itemPrefab", "worldPrefab", "worldItemPrefab").objectReferenceValue = world;
            RequiredAny(so, "icon", "itemIcon").objectReferenceValue = icon;
            Required(so, "heldPrefab").objectReferenceValue = held;
            SetEnum(Required(so, "toolType"), typeName);
            SetEnum(Required(so, "toolUseMode"), useMode.ToString());
            Required(so, "damage").intValue = damage;
            Required(so, "useInterval").floatValue = interval;
            Required(so, "range").floatValue = range;
            so.ApplyModifiedPropertiesWithoutUndo();
            EnsureFolder(dir);
            CreateAsset(data, path, new List<string>());
            AssetDatabase.SaveAssets();
            Debug.Log("[Content Presets] Created tool: " + path, data);
            return data;
        }
        finally
        {
            if (data != null && !EditorUtility.IsPersistent(data))
                Object.DestroyImmediate(data);
        }
    }

    private void CreateAllPlannedTools()
    {
        string[] available = Enum.GetNames(typeof(ToolType));
        var selected = new List<string>();
        foreach (string name in new[] { "Hammer", "Wrench", "Screwdriver", "Drill" })
        {
            if (available.Contains(name))
                selected.Add(name);
            else
                Debug.LogWarning("[Content Presets] Skipped " + name + ": enum value not yet present.");
        }
        string torch = new[] { "Blowtorch", "BlowTorch", "Torch", "WeldingTorch" }.FirstOrDefault(name => available.Contains(name));
        if (torch != null)
            selected.Add(torch);
        else
            Debug.LogWarning("[Content Presets] Skipped Blowtorch: add a matching ToolType value first.");

        var results = new List<Object>();
        foreach (string name in selected)
        {
            GetToolDefaults(name, out string label, out int damage, out float interval, out float range);
            try
            {
                results.Add(CreateToolAsset(name, label, "Dismantling tool: " + label + ".",
                    damage, interval, range, draftUseMode, draftWorldPrefab, draftHeldPrefab, draftToolIcon));
            }
            catch (Exception ex)
            {
                Debug.LogError("[Content Presets] " + name + ": " + ex.Message);
            }
        }
        if (results.Count > 0)
            Selection.objects = results.ToArray();
    }

    private void DrawSalvageProfiles()
    {
        if (profileEntries == null)
            profileEntries = new List<ScrapItemData>();
        profilePreset = Mathf.Clamp(profilePreset, 0, ProfileNames.Length - 1);
        if (string.IsNullOrEmpty(profileName))
            ResetProfileDraft(profilePreset);

        int next = EditorGUILayout.Popup("Preset", profilePreset, ProfileNames);
        if (next != profilePreset)
            ResetProfileDraft(next);

        profileName = EditorGUILayout.TextField("Profile name", profileName);
        profileDescription = EditorGUILayout.TextField("Description", profileDescription);
        profileIcon = (Sprite)EditorGUILayout.ObjectField("Icon (optional)", profileIcon, typeof(Sprite), false);
        profileMin = EditorGUILayout.IntField("Min scrap amount", profileMin);
        profileMax = EditorGUILayout.IntField("Max scrap amount", profileMax);

        if (GUILayout.Button("Auto-fill from existing ScrapItemData"))
            RunContentAction(() => profileEntries = SuggestProfileItems(profilePreset));

        EditorGUILayout.LabelField("Scrap catalog (" + profileEntries.Count + ")", EditorStyles.boldLabel);
        for (int i = 0; i < profileEntries.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            profileEntries[i] = (ScrapItemData)EditorGUILayout.ObjectField(profileEntries[i], typeof(ScrapItemData), false);
            if (GUILayout.Button("Remove", GUILayout.Width(72)))
            {
                profileEntries.RemoveAt(i);
                i--;
            }
            EditorGUILayout.EndHorizontal();
        }
        if (GUILayout.Button("Add catalog entry"))
            profileEntries.Add(null);
        if (GUILayout.Button("Add selected ScrapItemData assets"))
            foreach (var item in Selection.objects.OfType<ScrapItemData>())
                if (!profileEntries.Contains(item))
                    profileEntries.Add(item);

        if (GUILayout.Button("Create profile", GUILayout.Height(32)))
            RunContentAction(() =>
            {
                Selection.activeObject = CreateProfileAsset(profileName, profileDescription,
                    profileIcon, profileMin, profileMax, profileEntries);
            });

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("One-click current playtest", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Civilian Wreckage: 5 pieces. Industrial Wreckage: 10–15 pieces. Auto-picks up to three distinct compatible assets per profile. No rock assets are invented. Asteroid Field uses existing Hammer-compatible rocks only.",
            MessageType.Info);
        if (GUILayout.Button("Generate 2 test profiles", GUILayout.Height(32)))
            GenerateTestProfiles();
    }

    private void ResetProfileDraft(int preset)
    {
        profilePreset = preset;
        profileName = preset == 3 ? "New Salvage Profile" : ProfileNames[preset];
        profileDescription = ProfileDescription(preset);
        profileMin = preset == 1 ? 10 : preset == 2 ? 8 : 5;
        profileMax = preset == 1 ? 15 : preset == 2 ? 12 : 5;
        profileIcon = null;
        profileEntries = SuggestProfileItems(preset);
    }

    private static string ProfileDescription(int preset)
    {
        switch (preset)
        {
            case 0: return "Civilian wreckage. Common mechanical and electronic salvage.";
            case 1: return "Industrial wreckage. Machinery and heavy components.";
            case 2: return "Asteroid field. Mineral-bearing rocks.";
            default: return "";
        }
    }

    private static bool HasTool(ScrapItemData scrap, string tool)
    {
        return scrap != null && scrap.ToolsAllowed != null &&
            scrap.ToolsAllowed.Any(t => t.ToString() == tool);
    }

    private static bool IsSpawnableScrap(ScrapItemData scrap)
    {
        return scrap != null && scrap.Prefab != null &&
            scrap.Prefab.TryGetComponent<ScrapItem>(out _);
    }

    private static List<ScrapItemData> SuggestProfileItems(int preset)
    {
        if (preset == 3)
            return new List<ScrapItemData>();
        var scraps = LoadProjectAssets<ScrapItemData>().Where(IsSpawnableScrap).ToList();
        if (preset == 2)
            return scraps.Where(s => HasTool(s, "Hammer")).ToList();

        var wrecks = scraps.Where(s => !HasTool(s, "Hammer")).ToList();
        // Keep Drill-first items available for the industrial test whenever possible.
        var civilian = wrecks.Where(s => HasTool(s, "Wrench") || HasTool(s, "Screwdriver"))
            .OrderByDescending(s => HasTool(s, "Wrench"))
            .ThenBy(s => HasTool(s, "Drill"))
            .ThenBy(s => s.DismantleHP)
            .Take(3).ToList();
        if (preset == 0)
            return civilian;

        return wrecks.Where(s => !civilian.Contains(s) &&
                (HasTool(s, "Drill") || HasTool(s, "Wrench") || HasTool(s, "Screwdriver")))
            .OrderByDescending(s => HasTool(s, "Drill"))
            .ThenByDescending(s => s.DismantleHP)
            .Take(3).ToList();
    }

    private static void GenerateTestProfiles()
    {
        RunContentAction(() =>
        {
            var results = new List<Object>();
            for (int i = 0; i < 2; i++)
            {
                var items = SuggestProfileItems(i);
                try
                {
                    if (items.Count < 3)
                        Debug.LogWarning("[Content Presets] " + ProfileNames[i] +
                            ": only " + items.Count + " suitable distinct scrap assets available. Supplement the catalog if needed.");
                    if (i == 0 && !items.Any(s => HasTool(s, "Wrench")))
                    {
                        // This test uses the current Wrench start, not the future Hammer start.
                        var existing = FindProfile(ProfileNames[i]);
                        if (existing == null)
                            throw new InvalidOperationException("Civilian Wreckage needs at least one Wrench-compatible scrap for the current start.");
                    }

                    results.Add(CreateProfileAsset(ProfileNames[i], ProfileDescription(i), null,
                        i == 0 ? 5 : 10, i == 0 ? 5 : 15, items));
                }
                catch (Exception ex)
                {
                    Debug.LogError("[Content Presets] " + ProfileNames[i] + ": " + ex.Message);
                }
            }
            if (results.Count > 0)
                Selection.objects = results.ToArray();
        });
    }

    private static SalvageProfile FindProfile(string label)
    {
        string identity = Normalize(label);
        var matches = LoadProjectAssets<SalvageProfile>().Where(p =>
        {
            var so = new SerializedObject(p);
            var name = so.FindProperty("profileName") ?? so.FindProperty("profileNmae");
            return Normalize(name != null ? name.stringValue : "") == identity ||
                   Normalize(p.name) == identity || Normalize(p.name) == "profile" + identity;
        }).ToList();
        if (matches.Count > 1)
            throw new InvalidOperationException("Multiple profiles match " + label + ". No asset changed.");
        return matches.SingleOrDefault();
    }

    private static SalvageProfile CreateProfileAsset(string label, string description, Sprite icon,
        int min, int max, IEnumerable<ScrapItemData> catalog)
    {
        if (string.IsNullOrWhiteSpace(label) || string.IsNullOrEmpty(Slug(label)))
            throw new InvalidOperationException("Enter a valid profile name.");

        var existing = FindProfile(label);
        if (existing != null)
        {
            Debug.Log("[Content Presets] Kept existing profile: " + existing.name, existing);
            return existing;
        }

        if (min < 1 || max < min || max == int.MaxValue)
            throw new InvalidOperationException("Require 1 <= min <= max < Int32.MaxValue.");
        var items = (catalog ?? Enumerable.Empty<ScrapItemData>()).Distinct().ToList();
        if (items.Count == 0 || items.Any(s => !IsSpawnableScrap(s)))
            throw new InvalidOperationException("Provide at least one valid ScrapItemData; every entry needs a prefab with ScrapItem on its root.");

        string navigation = ResolveChildFolder(ContentRoot(), "Navigation");
        string dir = AssetDatabase.IsValidFolder(navigation)
            ? ResolveChildFolder(navigation, "Profiles")
            : navigation + "/Profiles";
        string path = dir + "/Profile_" + Slug(label) + ".asset";
        var profile = CreateInstance<SalvageProfile>();
        try
        {
            var so = new SerializedObject(profile);
            RequiredAny(so, "profileName", "profileNmae").stringValue = label;
            Required(so, "description").stringValue = description ?? "";
            Required(so, "icon").objectReferenceValue = icon;
            Required(so, "minScrapAmount").intValue = min;
            Required(so, "maxScrapAmount").intValue = max;
            var rows = Required(so, "scrapCatalog");
            rows.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
                rows.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            EnsureFolder(dir);
            CreateAsset(profile, path, new List<string>());
            AssetDatabase.SaveAssets();
            Debug.Log("[Content Presets] Created profile: " + path + " [" +
                string.Join(", ", items.Select(s => s.ItemName)) + "]", profile);
            return profile;
        }
        finally
        {
            if (profile != null && !EditorUtility.IsPersistent(profile))
                Object.DestroyImmediate(profile);
        }
    }

    // ================================================================
    // Material asset authoring. Presets are editable drafts, not global
    // runtime balance changes. Add arbitrary rows without changing code.
    // ================================================================

    [Serializable]
    private sealed class MaterialDraft
    {
        public string Name = "";
        public string Description = "";
        public int MaxStack = 20;
        public int Value = 5;
        public GameObject WorldPrefab;
        public Sprite Icon;
    }

    [SerializeField] private bool materialDraftsInitialized;
    [SerializeField] private List<MaterialDraft> materialDrafts = new List<MaterialDraft>();
    [SerializeField] private MaterialsItemData materialTemplate;
    [SerializeField] private GameObject sharedMaterialPrefab;
    [SerializeField] private Sprite sharedMaterialIcon;

    [MenuItem("Tools/Upgrade Presets/Material Generator")]
    private static void OpenMaterialsWindow()
    {
        var window = GetWindow<UpgradePresetGenerator>("Upgrade Generator");
        window.minSize = new Vector2(620, 420);
        window.contentPage = 3;
        window.Show();
    }

    private static IEnumerable<MaterialDraft> StarterMaterialPresets()
    {
        yield return new MaterialDraft { Name = "Copper Ore", Description = "Raw copper ore recovered from asteroids.", MaxStack = 20, Value = 10 };
        yield return new MaterialDraft { Name = "Iron Ore", Description = "Raw iron ore recovered from asteroids.", MaxStack = 20, Value = 8 };
        yield return new MaterialDraft { Name = "Coal", Description = "Raw carbon-rich mineral recovered from asteroids.", MaxStack = 20, Value = 5 };
    }

    private static bool IsMaterialWorldPrefab(GameObject prefab)
    {
        return prefab != null && EditorUtility.IsPersistent(prefab) &&
            prefab.TryGetComponent<MaterialItem>(out _);
    }

    private void CopyMaterialReferences()
    {
        if (materialTemplate == null)
            return;
        sharedMaterialPrefab = materialTemplate.Prefab;
        sharedMaterialIcon = materialTemplate.Icon;
    }

    private void DrawMaterialAssets()
    {
        if (materialDrafts == null)
            materialDrafts = new List<MaterialDraft>();
        if (!materialDraftsInitialized)
        {
            materialDraftsInitialized = true;
            materialDrafts.AddRange(StarterMaterialPresets());
            // Reuse a working existing material prefab rather than asking the
            // user to create another placeholder for the prototype.
            if (materialTemplate == null)
            {
                var materials = LoadProjectAssets<MaterialsItemData>();
                materialTemplate = materials.FirstOrDefault(m =>
                    Normalize(m.ItemName) == Normalize(Metal) && IsMaterialWorldPrefab(m.Prefab))
                    ?? materials.FirstOrDefault(m => IsMaterialWorldPrefab(m.Prefab));
                CopyMaterialReferences();
            }
        }

        EditorGUILayout.LabelField("Shared placeholder references", EditorStyles.boldLabel);
        var template = (MaterialsItemData)EditorGUILayout.ObjectField("Existing material template", materialTemplate,
            typeof(MaterialsItemData), false);
        if (template != materialTemplate)
        {
            materialTemplate = template;
            CopyMaterialReferences();
        }
        using (new EditorGUI.DisabledScope(materialTemplate == null))
            if (GUILayout.Button("Copy prefab and icon from template"))
                CopyMaterialReferences();
        sharedMaterialPrefab = (GameObject)EditorGUILayout.ObjectField("Default world prefab", sharedMaterialPrefab, typeof(GameObject), false);
        sharedMaterialIcon = (Sprite)EditorGUILayout.ObjectField("Default icon", sharedMaterialIcon, typeof(Sprite), false);
        EditorGUILayout.HelpBox("Each row can override the shared prefab and icon. The prefab must be a project asset with MaterialItem on its root. Only references are shared; no prefab or sprite is created or modified.", MessageType.Info);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Materials to generate", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Add custom material"))
                materialDrafts.Add(new MaterialDraft());
            if (GUILayout.Button("Add missing starter presets"))
            {
                foreach (var preset in StarterMaterialPresets())
                    if (!materialDrafts.Any(row => row != null && Normalize(row.Name) == Normalize(preset.Name)))
                        materialDrafts.Add(preset);
            }
        }

        for (int i = 0; i < materialDrafts.Count; i++)
        {
            var row = materialDrafts[i];
            if (row == null)
            {
                materialDrafts.RemoveAt(i--);
                continue;
            }

            bool remove;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(string.IsNullOrWhiteSpace(row.Name) ? "Custom material" : row.Name, EditorStyles.boldLabel);
                    remove = GUILayout.Button("Remove", GUILayout.Width(75));
                }
                row.Name = EditorGUILayout.TextField("Item name", row.Name);
                row.Description = EditorGUILayout.TextField("Description", row.Description);
                row.MaxStack = Mathf.Max(1, EditorGUILayout.IntField("Max stack", row.MaxStack));
                row.Value = Mathf.Max(1, EditorGUILayout.IntField("Base sell value (CR)", row.Value));
                row.WorldPrefab = (GameObject)EditorGUILayout.ObjectField("Prefab override", row.WorldPrefab, typeof(GameObject), false);
                row.Icon = (Sprite)EditorGUILayout.ObjectField("Icon override", row.Icon, typeof(Sprite), false);
                if (GUILayout.Button("Create this material"))
                    RunContentAction(() => CreateMaterials(new[] { row }));
            }
            if (remove)
                materialDrafts.RemoveAt(i--);
        }

        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(materialDrafts.Count == 0))
            if (GUILayout.Button("Generate all listed materials", GUILayout.Height(34)))
                RunContentAction(() => CreateMaterials(materialDrafts));
        EditorGUILayout.HelpBox("Existing materials with matching names are kept unchanged. Prices are provisional base sell values; the GalacticMarket still calculates the actual sale price. Generated assets are selected in the Project window. Assign them to scrap loot separately.", MessageType.None);
    }

    private static MaterialsItemData FindMaterialAsset(string label, IEnumerable<MaterialsItemData> assets)
    {
        string identity = Normalize(label);
        var matches = assets.Where(m => m != null &&
            (Normalize(m.ItemName) == identity || Normalize(m.name) == identity ||
             MaterialNameKey(m.name) == identity)).Distinct().ToList();
        if (matches.Count > 1)
            throw new InvalidOperationException("Several MaterialsItemData assets match '" + label + "'. Resolve the duplicates first.");
        return matches.SingleOrDefault();
    }

    private static string ContentTopFolder(string root, ScriptableObject material)
    {
        if (material == null)
            return null;
        string path = AssetDatabase.GetAssetPath(material);
        if (!path.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase))
            return null;
        string relative = path.Substring(root.Length + 1);
        int slash = relative.IndexOf('/');
        return slash > 0 ? root + "/" + relative.Substring(0, slash) : root;
    }

    private static string ResolveMaterialFolder(MaterialsItemData template, IEnumerable<MaterialsItemData> assets)
    {
        string root = ContentRoot();
        string templateFolder = ContentTopFolder(root, template);
        // Prefer the existing project's own folder, including its original spelling.
        if (templateFolder != null && templateFolder != root && AssetDatabase.IsValidFolder(templateFolder))
            return templateFolder;

        var folderNames = new HashSet<string> { "materials", "material", "mterials", "matreials", "materiels", "matrials", "mats" };
        var existing = AssetDatabase.GetSubFolders(root)
            .Where(p => folderNames.Contains(Normalize(p.Substring(p.LastIndexOf('/') + 1))))
            .Concat(assets.Select(m => ContentTopFolder(root, m)))
            .Where(p => p != null && p != root && AssetDatabase.IsValidFolder(p))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (existing.Count > 1)
            throw new InvalidOperationException("Several material folders found. Select an existing material template to choose the destination: " + string.Join(", ", existing));
        return existing.Count == 1 ? existing[0] : root + "/Materials";
    }

    private void CreateMaterials(IEnumerable<MaterialDraft> drafts)
    {
        var rows = drafts.ToList();
        if (rows.Count == 0)
            return;
        if (rows.Any(r => r == null || string.IsNullOrWhiteSpace(r.Name) || string.IsNullOrEmpty(Slug(r.Name))))
            throw new InvalidOperationException("Every material needs a valid item name.");
        if (rows.GroupBy(r => Normalize(r.Name)).Any(g => g.Count() > 1))
            throw new InvalidOperationException("The material list contains duplicate item names.");

        var existing = LoadProjectAssets<MaterialsItemData>();
        var results = new List<Object>();
        var pending = new List<(MaterialsItemData Asset, string Path)>();
        var createdPaths = new List<string>();
        int kept = 0;
        string folder = null;

        try
        {
            // Prepare and validate every new asset before writing any files.
            foreach (var row in rows)
            {
                string label = row.Name.Trim();
                var found = FindMaterialAsset(label, existing);
                if (found != null)
                {
                    results.Add(found);
                    kept++;
                    continue;
                }

                if (row.MaxStack <= 0 || row.Value <= 0)
                    throw new InvalidOperationException(label + ": max stack and base sell value must be positive.");
                var world = row.WorldPrefab != null ? row.WorldPrefab : sharedMaterialPrefab;
                var icon = row.Icon != null ? row.Icon : sharedMaterialIcon;
                if (!IsMaterialWorldPrefab(world))
                    throw new InvalidOperationException(label + ": assign a persistent world prefab with MaterialItem on its root or select a working material template.");
                if (icon != null && !EditorUtility.IsPersistent(icon))
                    throw new InvalidOperationException(label + ": choose an icon from the Project window.");

                if (folder == null)
                    folder = ResolveMaterialFolder(materialTemplate, existing);
                string path = folder + "/Mat_" + Slug(label) + ".asset";
                if (pending.Any(p => string.Equals(p.Path, path, StringComparison.OrdinalIgnoreCase)) ||
                    AssetDatabase.LoadMainAssetAtPath(path) != null || System.IO.File.Exists(path))
                    throw new InvalidOperationException("Asset path already exists: " + path);

                var asset = CreateInstance<MaterialsItemData>();
                pending.Add((asset, path));
                using (var so = new SerializedObject(asset))
                {
                    RequiredAny(so, "itemName", "displayName", "nameItem").stringValue = label;
                    var desc = so.FindProperty("description") ?? so.FindProperty("itemDescription");
                    if (desc != null && desc.propertyType == SerializedPropertyType.String)
                        desc.stringValue = row.Description ?? "";
                    RequiredAny(so, "maxStack", "maxStackSize", "stackSize").intValue = row.MaxStack;
                    RequiredAny(so, "value", "baseValue", "sellValue", "itemValue", "sellPrice", "baseSellPrice", "price").intValue = row.Value;
                    RequiredAny(so, "prefab", "itemPrefab", "worldPrefab", "worldItemPrefab").objectReferenceValue = world;
                    RequiredAny(so, "icon", "itemIcon").objectReferenceValue = icon;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            if (pending.Count > 0)
            {
                EnsureFolder(folder);
                foreach (var entry in pending)
                {
                    CreateAsset(entry.Asset, entry.Path, createdPaths);
                    results.Add(entry.Asset);
                }
                AssetDatabase.SaveAssets();
            }
            Selection.objects = results.ToArray();
            Debug.Log("[Content Presets] Materials: created " + pending.Count + ", kept " + kept + ".");
        }
        catch
        {
            // Roll back only assets created by this batch, never existing materials.
            for (int i = createdPaths.Count - 1; i >= 0; i--)
                if (!AssetDatabase.DeleteAsset(createdPaths[i]))
                    Debug.LogWarning("[Content Presets] Could not roll back " + createdPaths[i]);
            if (createdPaths.Count > 0)
                AssetDatabase.SaveAssets();
            throw;
        }
        finally
        {
            foreach (var entry in pending)
                if (entry.Asset != null && !EditorUtility.IsPersistent(entry.Asset))
                    Object.DestroyImmediate(entry.Asset);
        }
    }

    // ================================================================
    // ScrapItemData authoring. Preset and custom rows support multiple
    // allowed tools and material drops, without changing runtime scripts.
    // ================================================================

    [Serializable]
    private sealed class ScrapDropDraft
    {
        public string ExpectedMaterial = "";
        public MaterialsItemData Material;
        public int Min = 1;
        public int Max = 1;
    }

    [Serializable]
    private sealed class ScrapDraft
    {
        public string Name = "";
        public string Description = "";
        public int HP = 10;
        public GameObject Prefab;
        public Sprite Icon;
        public List<string> AllowedTools = new List<string>();
        public List<ScrapDropDraft> Drops = new List<ScrapDropDraft>();
    }

    [SerializeField] private bool scrapDraftsInitialized;
    [SerializeField] private List<ScrapDraft> scrapDrafts = new List<ScrapDraft>();
    [SerializeField] private ScrapItemData scrapTemplate;
    [SerializeField] private GameObject sharedScrapPrefab;

    [MenuItem("Tools/Upgrade Presets/Scrap Generator")]
    private static void OpenScrapWindow()
    {
        var window = GetWindow<UpgradePresetGenerator>("Upgrade Generator");
        window.minSize = new Vector2(700, 420);
        window.contentPage = 4;
        window.Show();
    }

    private static ScrapDraft RockPreset(string label, string material, int hp, int min, int max)
    {
        return new ScrapDraft
        {
            Name = label,
            Description = "Mineral-bearing rock recovered from an asteroid field.",
            HP = hp,
            AllowedTools = new List<string> { "Hammer" },
            Drops = new List<ScrapDropDraft>
            {
                new ScrapDropDraft { ExpectedMaterial = material, Min = min, Max = max }
            }
        };
    }

    private static IEnumerable<ScrapDraft> StarterRockPresets()
    {
        yield return RockPreset("Copper Rock", "Copper Ore", 10, 2, 3);
        yield return RockPreset("Iron Rock", "Iron Ore", 15, 2, 4);
        yield return RockPreset("Coal Rock", "Coal", 5, 2, 5);
    }

    private static bool IsScrapWorldPrefab(GameObject prefab)
    {
        return prefab != null && EditorUtility.IsPersistent(prefab) &&
            prefab.TryGetComponent<ScrapItem>(out _);
    }

    private void ResolveMissingScrapMaterials()
    {
        var materials = LoadProjectAssets<MaterialsItemData>();
        foreach (var drop in scrapDrafts.Where(row => row != null && row.Drops != null)
            .SelectMany(row => row.Drops).Where(drop => drop != null && drop.Material == null &&
                !string.IsNullOrWhiteSpace(drop.ExpectedMaterial)))
        {
            drop.Material = FindMaterialAsset(drop.ExpectedMaterial, materials);
            if (drop.Material == null)
                Debug.LogWarning("[Content Presets] Missing material: " + drop.ExpectedMaterial + ". Create it in Materials or assign it manually.");
        }
    }

    private void DrawScrapAssets()
    {
        if (scrapDrafts == null)
            scrapDrafts = new List<ScrapDraft>();
        if (!scrapDraftsInitialized)
        {
            scrapDraftsInitialized = true;
            scrapDrafts.AddRange(StarterRockPresets());
            var scraps = LoadProjectAssets<ScrapItemData>();
            if (scrapTemplate == null)
            {
                scrapTemplate = scraps.FirstOrDefault(s => IsScrapWorldPrefab(s.Prefab) && HasTool(s, "Hammer"))
                    ?? scraps.FirstOrDefault(s => IsScrapWorldPrefab(s.Prefab));
                if (scrapTemplate != null)
                    sharedScrapPrefab = scrapTemplate.Prefab;
            }
            RunContentAction(ResolveMissingScrapMaterials);
        }

        EditorGUILayout.LabelField("Shared placeholder prefab", EditorStyles.boldLabel);
        var template = (ScrapItemData)EditorGUILayout.ObjectField("Existing scrap template", scrapTemplate, typeof(ScrapItemData), false);
        if (template != scrapTemplate)
        {
            scrapTemplate = template;
            if (scrapTemplate != null)
                sharedScrapPrefab = scrapTemplate.Prefab;
        }
        using (new EditorGUI.DisabledScope(scrapTemplate == null))
            if (GUILayout.Button("Copy world prefab from template"))
                sharedScrapPrefab = scrapTemplate.Prefab;
        sharedScrapPrefab = (GameObject)EditorGUILayout.ObjectField("Default world prefab", sharedScrapPrefab, typeof(GameObject), false);
        EditorGUILayout.HelpBox("A working prefab with ScrapItem on its root is required. Each piece can reuse it or specify its own prefab. No new models or prefabs are generated. Raw scrap has no sale value and is non-stackable for this prototype.", MessageType.Info);

        var toolNames = new[] { "(Select tool)" }.Concat(Enum.GetNames(typeof(ToolType))).ToArray();
        if (!toolNames.Contains("Hammer"))
            EditorGUILayout.HelpBox("The rock presets require Hammer in ToolType. Add that enum value or select another allowed tool.", MessageType.Warning);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Add custom scrap"))
                scrapDrafts.Add(new ScrapDraft
                {
                    AllowedTools = new List<string> { "" },
                    Drops = new List<ScrapDropDraft> { new ScrapDropDraft() }
                });
            if (GUILayout.Button("Add missing rock presets"))
            {
                foreach (var preset in StarterRockPresets())
                    if (!scrapDrafts.Any(row => row != null && Normalize(row.Name) == Normalize(preset.Name)))
                        scrapDrafts.Add(preset);
                RunContentAction(ResolveMissingScrapMaterials);
            }
        }
        if (GUILayout.Button("Resolve missing material references"))
            RunContentAction(ResolveMissingScrapMaterials);

        for (int i = 0; i < scrapDrafts.Count; i++)
        {
            var row = scrapDrafts[i];
            if (row == null)
            {
                scrapDrafts.RemoveAt(i--);
                continue;
            }
            if (row.AllowedTools == null)
                row.AllowedTools = new List<string>();
            if (row.Drops == null)
                row.Drops = new List<ScrapDropDraft>();
            bool remove;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(string.IsNullOrWhiteSpace(row.Name) ? "Custom scrap" : row.Name, EditorStyles.boldLabel);
                    remove = GUILayout.Button("Remove", GUILayout.Width(75));
                }
                row.Name = EditorGUILayout.TextField("Item name", row.Name);
                row.Description = EditorGUILayout.TextField("Description", row.Description);
                row.HP = Mathf.Max(1, EditorGUILayout.IntField("Dismantle HP", row.HP));
                row.Prefab = (GameObject)EditorGUILayout.ObjectField("Prefab override", row.Prefab, typeof(GameObject), false);
                row.Icon = (Sprite)EditorGUILayout.ObjectField("Icon (optional)", row.Icon, typeof(Sprite), false);

                EditorGUILayout.LabelField("Allowed tools", EditorStyles.boldLabel);
                for (int t = 0; t < row.AllowedTools.Count; t++)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        int oldIndex = Array.IndexOf(toolNames, row.AllowedTools[t]);
                        int selected = EditorGUILayout.Popup(Mathf.Max(0, oldIndex), toolNames);
                        if (selected != Mathf.Max(0, oldIndex))
                            row.AllowedTools[t] = selected == 0 ? "" : toolNames[selected];
                        if (GUILayout.Button("Remove", GUILayout.Width(75)))
                            row.AllowedTools.RemoveAt(t--);
                    }
                }
                if (GUILayout.Button("Add allowed tool"))
                    row.AllowedTools.Add("");

                EditorGUILayout.LabelField("Materials after dismantle", EditorStyles.boldLabel);
                for (int d = 0; d < row.Drops.Count; d++)
                {
                    var drop = row.Drops[d];
                    if (drop == null)
                    {
                        row.Drops.RemoveAt(d--);
                        continue;
                    }
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        drop.Material = (MaterialsItemData)EditorGUILayout.ObjectField(drop.Material, typeof(MaterialsItemData), false);
                        if (GUILayout.Button("Remove", GUILayout.Width(75)))
                        {
                            row.Drops.RemoveAt(d--);
                            continue;
                        }
                    }
                    if (drop.Material == null && !string.IsNullOrWhiteSpace(drop.ExpectedMaterial))
                        EditorGUILayout.LabelField("Expected: " + drop.ExpectedMaterial + " (assign or resolve)", EditorStyles.miniLabel);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.Label("Min", GUILayout.Width(30));
                        drop.Min = Mathf.Max(1, EditorGUILayout.IntField(drop.Min));
                        GUILayout.Label("Max", GUILayout.Width(30));
                        drop.Max = Mathf.Clamp(EditorGUILayout.IntField(drop.Max), drop.Min, int.MaxValue - 1);
                    }
                }
                if (GUILayout.Button("Add material drop"))
                    row.Drops.Add(new ScrapDropDraft());
                if (GUILayout.Button("Create this scrap"))
                    RunContentAction(() => CreateScrapAssets(new[] { row }));
            }
            if (remove)
                scrapDrafts.RemoveAt(i--);
        }
        using (new EditorGUI.DisabledScope(scrapDrafts.Count == 0))
            if (GUILayout.Button("Generate all listed scrap", GUILayout.Height(34)))
                RunContentAction(() => CreateScrapAssets(scrapDrafts));
        EditorGUILayout.HelpBox("Existing scrap assets are kept unchanged. All new rows are validated before the batch is saved. Material drops are guaranteed, using the existing min/max amount system.", MessageType.None);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Asteroid Field", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("After generating the three rocks, this separate action appends their references to the Asteroid Field profile. Existing catalog entries and profile settings are kept. If the profile does not exist, it creates it using the 8–12 scrap preset.", MessageType.Info);
        if (GUILayout.Button("Add starter rocks to Asteroid Field", GUILayout.Height(30)))
            RunContentAction(AddStarterRocksToAsteroidField);
    }

    private static ScrapItemData FindScrapAsset(string label, IEnumerable<ScrapItemData> assets)
    {
        string key = Normalize(label);
        var matches = assets.Where(s => s != null &&
            (Normalize(s.ItemName) == key || Normalize(s.name) == key ||
             Normalize(s.name) == "scrap" + key || Normalize(s.name) == "scrapitem" + key ||
             Normalize(s.name) == "scrapitemdata" + key)).Distinct().ToList();
        if (matches.Count > 1)
            throw new InvalidOperationException("Several ScrapItemData assets match '" + label + "'. Resolve the duplicates first.");
        return matches.SingleOrDefault();
    }

    private static string ResolveScrapFolder(ScrapItemData template, IEnumerable<ScrapItemData> assets)
    {
        string root = ContentRoot();
        string templateFolder = ContentTopFolder(root, template);
        if (templateFolder != null && templateFolder != root && AssetDatabase.IsValidFolder(templateFolder))
            return templateFolder;
        var names = new HashSet<string> { "scrapitems", "scrapitem", "scrap", "scraps", "scrapitemdata" };
        var candidates = AssetDatabase.GetSubFolders(root)
            .Where(p => names.Contains(Normalize(p.Substring(p.LastIndexOf('/') + 1))))
            .Concat(assets.Select(s => ContentTopFolder(root, s)))
            .Where(p => p != null && p != root && AssetDatabase.IsValidFolder(p))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (candidates.Count > 1)
            throw new InvalidOperationException("Several scrap folders found. Select an existing scrap template to choose the destination: " + string.Join(", ", candidates));
        return candidates.Count == 1 ? candidates[0] : root + "/ScrapItems";
    }

    private static SerializedProperty ScrapDropField(SerializedProperty entry, SerializedPropertyType type,
        string fallback, params string[] aliases)
    {
        foreach (string alias in aliases)
        {
            var field = entry.FindPropertyRelative(alias);
            if (field != null && field.propertyType == type)
                return field;
        }
        // Handle project-specific naming without guessing between ambiguous fields.
        var matches = new List<SerializedProperty>();
        var child = entry.Copy();
        var end = entry.GetEndProperty();
        if (child.Next(true))
        {
            do
            {
                if (SerializedProperty.EqualContents(child, end) || child.depth <= entry.depth)
                    break;
                if (child.depth == entry.depth + 1 && child.propertyType == type &&
                    (string.IsNullOrEmpty(fallback) || Normalize(child.name).Contains(fallback)))
                    matches.Add(child.Copy());
            } while (child.Next(false));
        }
        if (matches.Count == 1)
            return matches[0];
        throw new InvalidOperationException("Cannot identify the material drop field for " + string.Join(" / ", aliases) +
            " in " + entry.propertyPath + ". Check MaterialDrop's serialized fields. No scrap assets were overwritten.");
    }

    private static void FillScrapAsset(ScrapItemData asset, ScrapDraft row, GameObject prefab)
    {
        using (var so = new SerializedObject(asset))
        {
            RequiredAny(so, "itemName", "displayName", "nameItem").stringValue = row.Name.Trim();
            var desc = so.FindProperty("description") ?? so.FindProperty("itemDescription");
            if (desc != null && desc.propertyType == SerializedPropertyType.String)
                desc.stringValue = row.Description ?? "";
            var stack = so.FindProperty("maxStack") ?? so.FindProperty("maxStackSize");
            if (stack != null && stack.propertyType == SerializedPropertyType.Integer)
                stack.intValue = 1;
            var value = so.FindProperty("value") ?? so.FindProperty("baseValue") ?? so.FindProperty("sellValue") ?? so.FindProperty("itemValue");
            if (value != null && value.propertyType == SerializedPropertyType.Integer)
                value.intValue = 0;
            RequiredAny(so, "prefab", "itemPrefab", "worldPrefab", "worldItemPrefab").objectReferenceValue = prefab;
            var icon = so.FindProperty("icon") ?? so.FindProperty("itemIcon");
            if (icon != null && icon.propertyType == SerializedPropertyType.ObjectReference)
                icon.objectReferenceValue = row.Icon;
            RequiredAny(so, "dismantleHP", "dismantleHp", "dismantleHealth").intValue = row.HP;

            var tools = RequiredAny(so, "toolsAllowed", "allowedTools");
            tools.arraySize = row.AllowedTools.Count;
            for (int i = 0; i < row.AllowedTools.Count; i++)
                SetEnum(tools.GetArrayElementAtIndex(i), row.AllowedTools[i]);

            var drops = RequiredAny(so, "materialsAfterDismantle", "materialDrops", "drops");
            drops.arraySize = row.Drops.Count;
            for (int i = 0; i < row.Drops.Count; i++)
            {
                var entry = drops.GetArrayElementAtIndex(i);
                var draft = row.Drops[i];
                var material = ScrapDropField(entry, SerializedPropertyType.ObjectReference, "", "material", "materialData", "item", "itemData");
                material.objectReferenceValue = draft.Material;
                if (material.objectReferenceValue != draft.Material)
                    throw new InvalidOperationException(row.Name + ": material reference was rejected.");
                ScrapDropField(entry, SerializedPropertyType.Integer, "min", "minAmount", "minimumAmount", "amountMin", "minQuantity", "min").intValue = draft.Min;
                ScrapDropField(entry, SerializedPropertyType.Integer, "max", "maxAmount", "maximumAmount", "amountMax", "maxQuantity", "max").intValue = draft.Max;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        if (asset.DismantleHP != row.HP || asset.Prefab != prefab || asset.ToolsAllowed == null ||
            asset.ToolsAllowed.Count != row.AllowedTools.Count ||
            !asset.ToolsAllowed.Select(t => t.ToString()).SequenceEqual(row.AllowedTools) ||
            asset.MaterialsAfterDismantle == null || asset.MaterialsAfterDismantle.Count != row.Drops.Count)
            throw new InvalidOperationException(row.Name + ": generated scrap values do not match the draft.");
        for (int i = 0; i < row.Drops.Count; i++)
            if (asset.MaterialsAfterDismantle[i] == null || asset.MaterialsAfterDismantle[i].Material != row.Drops[i].Material)
                throw new InvalidOperationException(row.Name + ": generated material drop does not match the draft.");
    }

    private void CreateScrapAssets(IEnumerable<ScrapDraft> drafts)
    {
        var rows = drafts.ToList();
        if (rows.Count == 0)
            return;
        if (rows.Any(r => r == null || string.IsNullOrWhiteSpace(r.Name) || string.IsNullOrEmpty(Slug(r.Name))))
            throw new InvalidOperationException("Every scrap item needs a valid item name.");
        if (rows.GroupBy(r => Normalize(r.Name)).Any(g => g.Count() > 1))
            throw new InvalidOperationException("The scrap list contains duplicate item names.");

        var existing = LoadProjectAssets<ScrapItemData>();
        var results = new List<Object>();
        var pending = new List<(ScrapItemData Asset, string Path)>();
        var createdPaths = new List<string>();
        var toolNames = Enum.GetNames(typeof(ToolType));
        int kept = 0;
        string folder = null;
        try
        {
            foreach (var row in rows)
            {
                string label = row.Name.Trim();
                var found = FindScrapAsset(label, existing);
                if (found != null)
                {
                    results.Add(found);
                    kept++;
                    continue;
                }
                var world = row.Prefab != null ? row.Prefab : sharedScrapPrefab;
                if (!IsScrapWorldPrefab(world))
                    throw new InvalidOperationException(label + ": assign a persistent prefab with ScrapItem on its root, or select a working scrap template.");
                if (row.HP <= 0 || row.AllowedTools == null || row.AllowedTools.Count == 0 ||
                    row.AllowedTools.Any(t => !toolNames.Contains(t)) || row.AllowedTools.Distinct().Count() != row.AllowedTools.Count)
                    throw new InvalidOperationException(label + ": enter positive HP and valid, distinct allowed tools.");
                if (row.Drops == null || row.Drops.Count == 0 || row.Drops.Any(d => d == null || d.Material == null ||
                    !EditorUtility.IsPersistent(d.Material) || !IsMaterialWorldPrefab(d.Material.Prefab) ||
                    d.Min <= 0 || d.Max < d.Min || d.Max == int.MaxValue))
                    throw new InvalidOperationException(label + ": every drop needs a material asset with a valid MaterialItem prefab and 1 <= min <= max < Int32.MaxValue.");
                if (row.Icon != null && !EditorUtility.IsPersistent(row.Icon))
                    throw new InvalidOperationException(label + ": choose an icon from the Project window.");
                if (folder == null)
                    folder = ResolveScrapFolder(scrapTemplate, existing);
                string path = folder + "/Scrap_" + Slug(label) + ".asset";
                if (pending.Any(p => string.Equals(p.Path, path, StringComparison.OrdinalIgnoreCase)) ||
                    AssetDatabase.LoadMainAssetAtPath(path) != null || System.IO.File.Exists(path))
                    throw new InvalidOperationException("Asset path already exists: " + path);
                var data = CreateInstance<ScrapItemData>();
                pending.Add((data, path));
                FillScrapAsset(data, row, world);
            }
            if (pending.Count > 0)
            {
                EnsureFolder(folder);
                foreach (var entry in pending)
                {
                    CreateAsset(entry.Asset, entry.Path, createdPaths);
                    results.Add(entry.Asset);
                }
                AssetDatabase.SaveAssets();
            }
            Selection.objects = results.ToArray();
            Debug.Log("[Content Presets] Scrap: created " + pending.Count + ", kept " + kept + ".");
        }
        catch
        {
            for (int i = createdPaths.Count - 1; i >= 0; i--)
                if (!AssetDatabase.DeleteAsset(createdPaths[i]))
                    Debug.LogWarning("[Content Presets] Could not roll back " + createdPaths[i]);
            if (createdPaths.Count > 0)
                AssetDatabase.SaveAssets();
            throw;
        }
        finally
        {
            foreach (var entry in pending)
                if (entry.Asset != null && !EditorUtility.IsPersistent(entry.Asset))
                    Object.DestroyImmediate(entry.Asset);
        }
    }

    private static void AddStarterRocksToAsteroidField()
    {
        var assets = LoadProjectAssets<ScrapItemData>();
        var rocks = new List<ScrapItemData>();
        foreach (var preset in StarterRockPresets())
        {
            var rock = FindScrapAsset(preset.Name, assets);
            if (!IsSpawnableScrap(rock) || !HasTool(rock, "Hammer") || rock.MaterialsAfterDismantle == null ||
                !rock.MaterialsAfterDismantle.Any(d => d != null && d.Material != null && IsMaterialWorldPrefab(d.Material.Prefab)))
                throw new InvalidOperationException("Create and validate " + preset.Name + " before adding the starter rocks to Asteroid Field.");
            rocks.Add(rock);
        }
        var profile = FindProfile("Asteroid Field");
        if (profile == null)
        {
            Selection.activeObject = CreateProfileAsset("Asteroid Field", ProfileDescription(2), null, 8, 12, rocks);
            return;
        }
        using (var so = new SerializedObject(profile))
        {
            var catalog = Required(so, "scrapCatalog");
            var current = new HashSet<Object>();
            for (int i = 0; i < catalog.arraySize; i++)
                current.Add(catalog.GetArrayElementAtIndex(i).objectReferenceValue);
            var additions = rocks.Where(rock => !current.Contains(rock)).ToList();
            if (additions.Count > 0)
            {
                Undo.RecordObject(profile, "Add starter rocks to Asteroid Field");
                int first = catalog.arraySize;
                catalog.arraySize += additions.Count;
                for (int i = 0; i < additions.Count; i++)
                    catalog.GetArrayElementAtIndex(first + i).objectReferenceValue = additions[i];
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            Debug.Log("[Content Presets] Asteroid Field: added " + additions.Count + " rock references; existing entries preserved.", profile);
        }
        Selection.activeObject = profile;
    }

    private static SerializedProperty RequiredAny(SerializedObject so, params string[] aliases)
    {
        foreach (string alias in aliases)
        {
            var prop = so.FindProperty(alias);
            if (prop != null)
                return prop;
        }
        throw new InvalidOperationException("Missing serialized field on " +
            so.targetObject.GetType().Name + ": " + string.Join(" / ", aliases));
    }

    private static void RunContentAction(Action action)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Exit Play Mode before generating content.");
            return;
        }
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Debug.LogError("[Content Presets] " + ex.Message);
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
        var window = Resources.FindObjectsOfTypeAll<UpgradePresetGenerator>().FirstOrDefault();
        // Menu shortcuts respect the open window's setting. If the window is
        // closed, auto-register only when a single scene target exists.
        bool automatic = !preview && (window != null ? window.autoRegisterUpgrades :
            EditorPrefs.GetBool(RegistrationPreferenceKey, true));
        var target = automatic
            ? (window != null ? window.GetAutomaticRegistrationTarget() : FindUniqueSceneUpgradeUI())
            : null;
        RunPresets(BuildPresets().Where(p => group == null || p.Group == group).ToList(), preview, target, automatic);
    }

    private static void RunPresets(List<Preset> presets, bool preview, UpgradeUI target = null, bool autoRegister = false)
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
        var ready = new List<UpgradeData>();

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
                    if (!preview)
                        ready.Add(existing);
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
                ready.Add(result);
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

        string registrationSummary = "Automatic registration is disabled. Assign upgrades manually or use the synchronization buttons.";
        if (autoRegister && ready.Count > 0)
        {
            if (!IsSceneUpgradeUI(target))
            {
                registrationSummary = "No unique UpgradeUI target; assets were generated but not registered. Select a target in the Upgrades tab.";
                Debug.LogWarning("[Upgrade Presets] " + registrationSummary);
            }
            else
            {
                try
                {
                    registrationSummary = RegisterAvailableUpgrades(target, ready) + " Save the scene.";
                }
                catch (Exception ex)
                {
                    registrationSummary = "Assets kept; UpgradeUI registration failed: " + ex.Message;
                    Debug.LogError("[Upgrade Presets] " + registrationSummary);
                }
            }
        }
        else if (autoRegister)
            registrationSummary = "No successful upgrades to register.";

        string summary = $"Created: {created}\nExtended: {extended}\nUnchanged: {unchanged}\nErrors: {errors}";
        Debug.Log("[Upgrade Presets]\n" + summary);
        EditorUtility.DisplayDialog("Upgrade Presets", summary + "\n\n" + registrationSummary +
            "\n\nSee Console for details.", "OK");
    }

    // ================================================================
    // Register UpgradeData in an explicit UpgradeUI scene instance.
    // This is editor-only content assignment, not a gameplay purchase.
    // ================================================================

    [SerializeField] private UpgradeUI registrationUI;
    [SerializeField] private bool autoRegisterUpgrades = true;
    private static string RegistrationPreferenceKey => "UpgradePresetGenerator.AutoRegister." + Application.dataPath;

    private static bool IsSceneUpgradeUI(UpgradeUI ui)
    {
        return ui != null && !EditorUtility.IsPersistent(ui) &&
            ui.gameObject.scene.IsValid() && ui.gameObject.scene.isLoaded &&
            !UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(ui.gameObject.scene) &&
            UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(ui.gameObject) == null &&
            (ui.hideFlags & HideFlags.HideAndDontSave) == 0 &&
            (ui.gameObject.hideFlags & HideFlags.HideAndDontSave) == 0;
    }

    private static UpgradeUI FindUniqueSceneUpgradeUI()
    {
        // Include inactive menus. Refuse to guess when several menus exist.
        var targets = Resources.FindObjectsOfTypeAll<UpgradeUI>().Where(IsSceneUpgradeUI)
            .Distinct().ToList();
        return targets.Count == 1 ? targets[0] : null;
    }

    private UpgradeUI GetAutomaticRegistrationTarget()
    {
        if (!autoRegisterUpgrades)
            return null;
        if (registrationUI == null)
            registrationUI = FindUniqueSceneUpgradeUI();
        return IsSceneUpgradeUI(registrationUI) ? registrationUI : null;
    }

    private void DrawUpgradeRegistration()
    {
        EditorGUILayout.Space();
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            EditorGUILayout.LabelField("Available upgrades (UpgradeUI)", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                bool automatic = EditorGUILayout.ToggleLeft("Automatically register generated upgrades", autoRegisterUpgrades);
                if (automatic != autoRegisterUpgrades)
                {
                    autoRegisterUpgrades = automatic;
                    EditorPrefs.SetBool(RegistrationPreferenceKey, automatic);
                }
                if (autoRegisterUpgrades && registrationUI == null)
                    registrationUI = FindUniqueSceneUpgradeUI();
                registrationUI = (UpgradeUI)EditorGUILayout.ObjectField("Target UpgradeUI", registrationUI, typeof(UpgradeUI), true);
                if (GUILayout.Button("Find unique UpgradeUI in open scenes"))
                {
                    registrationUI = FindUniqueSceneUpgradeUI();
                    if (registrationUI == null)
                        Debug.LogWarning("[Upgrade Presets] No unique scene UpgradeUI found. Drag the intended scene component into Target UpgradeUI.");
                }
                bool validTarget = IsSceneUpgradeUI(registrationUI);
                if (!validTarget)
                    EditorGUILayout.HelpBox("Assign the UpgradeUI component from a loaded scene. If exactly one exists, it is detected automatically. Prefab assets are not modified.", MessageType.Warning);
                using (new EditorGUI.DisabledScope(!validTarget))
                {
                    if (GUILayout.Button("Add all existing upgrades (no duplicates)"))
                        RunContentAction(() => RegisterAvailableUpgrades(registrationUI,
                            LoadUpgradesFromContentFolder()));
                    if (GUILayout.Button("Add selected UpgradeData assets"))
                        RunContentAction(() => RegisterAvailableUpgrades(registrationUI,
                            Selection.objects.OfType<UpgradeData>()));
                }
            }
            EditorGUILayout.HelpBox("Preserves existing upgrade order, removes repeated references and empty slots, and appends missing upgrades. Different assets with conflicting IDs are reported, not overwritten. Changes support Undo; save the scene to keep them.", MessageType.None);
        }
    }

    private static List<UpgradeData> LoadUpgradesFromContentFolder()
    {
        return AssetDatabase.FindAssets("t:UpgradeData", new[] { ResolveUpgradeRoot() })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Select(path => AssetDatabase.LoadAssetAtPath<UpgradeData>(path))
            .Where(item => item != null)
            .ToList();
    }

    private static string ReadRegistrationId(UpgradeData upgrade)
    {
        using (var serialized = new SerializedObject(upgrade))
        {
            var id = serialized.FindProperty("id");
            return id != null && id.propertyType == SerializedPropertyType.String ? (id.stringValue ?? "").Trim() : "";
        }
    }

    private static string RegisterAvailableUpgrades(UpgradeUI target, IEnumerable<UpgradeData> candidates)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !IsSceneUpgradeUI(target))
            throw new InvalidOperationException("Select an UpgradeUI instance in a loaded scene and exit Play Mode before registering upgrades.");
        using (var serialized = new SerializedObject(target))
        {
            var list = Required(serialized, "availableUpgrades");
            if (!list.isArray)
                throw new InvalidOperationException("UpgradeUI.availableUpgrades must be a serialized list of UpgradeData.");

            var final = new List<UpgradeData>();
            var seen = new HashSet<UpgradeData>();
            var ids = new Dictionary<string, UpgradeData>(StringComparer.OrdinalIgnoreCase);
            int removed = 0, added = 0, conflicts = 0;

            for (int i = 0; i < list.arraySize; i++)
            {
                var entry = list.GetArrayElementAtIndex(i);
                if (entry.propertyType != SerializedPropertyType.ObjectReference)
                    throw new InvalidOperationException("UpgradeUI.availableUpgrades must contain asset references.");
                var upgrade = entry.objectReferenceValue as UpgradeData;
                if (upgrade == null || !seen.Add(upgrade))
                {
                    removed++;
                    continue;
                }
                // Preserve distinct existing references even if IDs collide.
                final.Add(upgrade);
                string id = ReadRegistrationId(upgrade);
                if (!string.IsNullOrEmpty(id))
                {
                    if (ids.TryGetValue(id, out var previous) && previous != upgrade)
                    {
                        conflicts++;
                        Debug.LogWarning("[Upgrade Presets] Existing UpgradeUI entries share ID '" + id + "': " + previous.name + " and " + upgrade.name + ". Both were kept for manual review.", target);
                    }
                    else
                        ids[id] = upgrade;
                }
            }

            foreach (var upgrade in candidates.Where(item => item != null).Distinct())
            {
                if (!EditorUtility.IsPersistent(upgrade) || seen.Contains(upgrade))
                    continue;
                string id = ReadRegistrationId(upgrade);
                if (!string.IsNullOrEmpty(id) && ids.TryGetValue(id, out var previous) && previous != upgrade)
                {
                    conflicts++;
                    Debug.LogWarning("[Upgrade Presets] Skipped " + upgrade.name + ": ID '" + id + "' already belongs to " + previous.name + ".", target);
                    continue;
                }
                seen.Add(upgrade);
                final.Add(upgrade);
                if (!string.IsNullOrEmpty(id))
                    ids[id] = upgrade;
                added++;
            }

            if (added > 0 || removed > 0)
            {
                Undo.RecordObject(target, "Register available upgrades");
                list.arraySize = final.Count;
                for (int i = 0; i < final.Count; i++)
                    list.GetArrayElementAtIndex(i).objectReferenceValue = final[i];
                serialized.ApplyModifiedProperties();
                if (PrefabUtility.IsPartOfPrefabInstance(target))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target);
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(target.gameObject.scene);
            }

            string summary = "UpgradeUI: added " + added + ", removed duplicate/empty references " + removed +
                ", ID conflicts " + conflicts + ", total " + final.Count + ".";
            Debug.Log("[Upgrade Presets] " + summary, target);
            return summary;
        }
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
            id == "unlock_drill" || id == "unlock_wrench" || id == "unlock_blowtorch" ||
            id == "unlock_torch" || id == "unlock_weldingtorch" || id == "extraction_speed" ||
            id == "extraction_amount" || id == "platform_capacity")
            return true;

        foreach (string tool in new[] { "wrench", "screwdriver", "drill", "hammer", "blowtorch", "torch", "weldingtorch" })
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
