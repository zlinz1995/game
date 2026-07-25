using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class BehavioralHealthRoomProductionUpgrade
{
    const string RootName = "Production Psychiatric Inpatient Room Upgrade";
    const string AssetRoot = "Assets/ProductionRoomUpgrade/Generated";
    const float RoomWidth = 4.25f;
    const float RoomDepth = 5.55f;
    const float RoomHeight = 2.75f;

    static Material drywall;
    static Material accentDrywall;
    static Material ceilingTile;
    static Material vinylFloor;
    static Material laminateWood;
    static Material aluminum;
    static Material powderSteel;
    static Material hospitalPlastic;
    static Material rubberRail;
    static Material softFabric;
    static Material glass;
    static Material markerInk;

    [MenuItem("Tools/Production Room/Upgrade Active Behavioral Health Room")]
    public static void UpgradeActiveRoom()
    {
        if (AssetDatabase.IsValidFolder(AssetRoot))
            AssetDatabase.DeleteAsset(AssetRoot);

        Directory.CreateDirectory(AssetRoot);
        Directory.CreateDirectory($"{AssetRoot}/Textures");
        Directory.CreateDirectory($"{AssetRoot}/Materials");
        AssetDatabase.Refresh();

        CreateMaterials();
        var root = ResetRoot();

        UpgradeLightingAndCamera(root);
        BuildArchitecture(root);
        BuildFurniture(root);
        BuildProps(root);
        ConfigurePostProcessing(root);
        TryAssignMaterialsToExistingGraybox();

        Lightmapping.giWorkflowMode = Lightmapping.GIWorkflowMode.OnDemand;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.78f, 0.82f, 0.86f);
        RenderSettings.ambientEquatorColor = new Color(0.52f, 0.56f, 0.58f);
        RenderSettings.ambientGroundColor = new Color(0.32f, 0.33f, 0.32f);
        RenderSettings.reflectionIntensity = 0.45f;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;

        EditorUtility.SetDirty(root);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Debug.Log("Behavioral health room visual upgrade complete. Existing gameplay scripts were not edited.");
    }

    static GameObject ResetRoot()
    {
        var old = GameObject.Find(RootName);
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        var root = new GameObject(RootName);
        root.transform.position = Vector3.zero;
        return root;
    }

    static void CreateMaterials()
    {
        drywall = CreatePbr("PBR Painted Drywall Warm Off White", new Color(0.78f, 0.77f, 0.72f), 0.0f, 0.88f, 0.14f, Pattern.FinePlaster);
        accentDrywall = CreatePbr("PBR Painted Drywall Soft Sage", new Color(0.54f, 0.63f, 0.58f), 0.0f, 0.86f, 0.10f, Pattern.FinePlaster);
        ceilingTile = CreatePbr("PBR Acoustic Ceiling Tile", new Color(0.82f, 0.83f, 0.79f), 0.0f, 0.94f, 0.22f, Pattern.CeilingPores);
        vinylFloor = CreatePbr("PBR Speckled Hospital Vinyl Flooring", new Color(0.48f, 0.51f, 0.50f), 0.0f, 0.62f, 0.28f, Pattern.VinylSpeckle);
        laminateWood = CreatePbr("PBR Light Maple Laminate", new Color(0.73f, 0.58f, 0.39f), 0.0f, 0.55f, 0.16f, Pattern.WoodGrain);
        aluminum = CreatePbr("PBR Brushed Aluminum", new Color(0.64f, 0.66f, 0.66f), 1.0f, 0.38f, 0.20f, Pattern.Brushed);
        powderSteel = CreatePbr("PBR Powder Coated Steel White", new Color(0.78f, 0.80f, 0.79f), 0.0f, 0.72f, 0.12f, Pattern.PowderCoat);
        hospitalPlastic = CreatePbr("PBR Molded Hospital Plastic", new Color(0.86f, 0.88f, 0.84f), 0.0f, 0.68f, 0.10f, Pattern.SubtlePlastic);
        rubberRail = CreatePbr("PBR Warm Gray Rubber Wall Protection", new Color(0.42f, 0.43f, 0.40f), 0.0f, 0.82f, 0.18f, Pattern.Rubber);
        softFabric = CreatePbr("PBR Muted Blue Healthcare Fabric", new Color(0.25f, 0.38f, 0.49f), 0.0f, 0.91f, 0.22f, Pattern.Fabric);
        markerInk = CreatePbr("PBR Dry Erase Marker Ink", new Color(0.03f, 0.05f, 0.06f), 0.0f, 0.36f, 0.04f, Pattern.SubtlePlastic);

        glass = new Material(Shader.Find("Standard")) { name = "PBR Tempered Observation Glass" };
        glass.SetColor("_Color", new Color(0.72f, 0.86f, 0.92f, 0.32f));
        glass.SetFloat("_Metallic", 0f);
        glass.SetFloat("_Glossiness", 0.78f);
        glass.SetFloat("_Mode", 3f);
        glass.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        glass.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        glass.SetInt("_ZWrite", 0);
        glass.DisableKeyword("_ALPHATEST_ON");
        glass.EnableKeyword("_ALPHABLEND_ON");
        glass.renderQueue = 3000;
        AssetDatabase.CreateAsset(glass, $"{AssetRoot}/Materials/{glass.name}.mat");
    }

    static Material CreatePbr(string name, Color baseColor, float metallic, float roughness, float normalStrength, Pattern pattern)
    {
        var albedo = MakeTexture($"{name}_Albedo", baseColor, pattern, false, roughness);
        var normal = MakeNormal($"{name}_Normal", pattern, normalStrength);
        var rough = MakeScalar($"{name}_Roughness", roughness, pattern);
        var ao = MakeScalar($"{name}_AmbientOcclusion", 0.82f, pattern);
        var metalGloss = MakeMetalGloss($"{name}_MetallicSmoothness", metallic, 1f - roughness, pattern);

        var mat = new Material(Shader.Find("Standard")) { name = name };
        mat.SetTexture("_MainTex", albedo);
        mat.SetTexture("_BumpMap", normal);
        mat.SetTexture("_OcclusionMap", ao);
        mat.SetTexture("_MetallicGlossMap", metalGloss);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Glossiness", 1f - roughness);
        mat.SetFloat("_BumpScale", Mathf.Max(0.04f, normalStrength));
        mat.EnableKeyword("_NORMALMAP");
        mat.EnableKeyword("_METALLICGLOSSMAP");
        mat.EnableKeyword("_OCCLUSIONMAP");
        AssetDatabase.CreateAsset(mat, $"{AssetRoot}/Materials/{name}.mat");
        _ = rough;
        return mat;
    }

    static Texture2D MakeTexture(string name, Color baseColor, Pattern pattern, bool linear, float roughness)
    {
        var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true, linear) { name = name };
        for (int y = 0; y < tex.height; y++)
        for (int x = 0; x < tex.width; x++)
        {
            float n = Noise(x, y, pattern);
            float line = pattern == Pattern.WoodGrain ? Mathf.Sin((y * 0.075f) + n * 7f) * 0.045f : 0f;
            float variation = (n - 0.5f) * (pattern == Pattern.VinylSpeckle ? 0.22f : 0.075f) + line;
            if (pattern == Pattern.CeilingPores && ((x % 21 == 0) || (y % 21 == 0))) variation -= 0.08f;
            if (pattern == Pattern.Brushed) variation += Mathf.Sin(y * 0.65f) * 0.025f;
            var c = baseColor * Mathf.Clamp01(1f + variation);
            c.a = 1f;
            tex.SetPixel(x, y, c);
        }
        SaveTexture(tex, name, false);
        return AssetDatabase.LoadAssetAtPath<Texture2D>($"{AssetRoot}/Textures/{name}.png");
    }

    static Texture2D MakeNormal(string name, Pattern pattern, float strength)
    {
        var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true, true) { name = name };
        for (int y = 0; y < tex.height; y++)
        for (int x = 0; x < tex.width; x++)
        {
            float dx = Noise(x + 1, y, pattern) - Noise(x - 1, y, pattern);
            float dy = Noise(x, y + 1, pattern) - Noise(x, y - 1, pattern);
            var n = new Vector3(-dx * strength * 5f, -dy * strength * 5f, 1f).normalized;
            tex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
        }
        SaveTexture(tex, name, true);
        return AssetDatabase.LoadAssetAtPath<Texture2D>($"{AssetRoot}/Textures/{name}.png");
    }

    static Texture2D MakeScalar(string name, float value, Pattern pattern)
    {
        var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true, true) { name = name };
        for (int y = 0; y < tex.height; y++)
        for (int x = 0; x < tex.width; x++)
        {
            float v = Mathf.Clamp01(value + (Noise(x, y, pattern) - 0.5f) * 0.12f);
            tex.SetPixel(x, y, new Color(v, v, v, 1f));
        }
        SaveTexture(tex, name, false);
        return AssetDatabase.LoadAssetAtPath<Texture2D>($"{AssetRoot}/Textures/{name}.png");
    }

    static Texture2D MakeMetalGloss(string name, float metallic, float smoothness, Pattern pattern)
    {
        var tex = new Texture2D(256, 256, TextureFormat.RGBA32, true, true) { name = name };
        for (int y = 0; y < tex.height; y++)
        for (int x = 0; x < tex.width; x++)
        {
            float s = Mathf.Clamp01(smoothness + (Noise(x, y, pattern) - 0.5f) * 0.08f);
            tex.SetPixel(x, y, new Color(metallic, metallic, metallic, s));
        }
        SaveTexture(tex, name, false);
        return AssetDatabase.LoadAssetAtPath<Texture2D>($"{AssetRoot}/Textures/{name}.png");
    }

    static void SaveTexture(Texture2D tex, string name, bool normalMap)
    {
        var path = $"{AssetRoot}/Textures/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.mipmapEnabled = true;
        importer.SaveAndReimport();
    }

    static float Noise(int x, int y, Pattern pattern)
    {
        float scale = 0.12f;
        if (pattern == Pattern.WoodGrain) scale = 0.055f;
        else if (pattern == Pattern.CeilingPores) scale = 0.18f;
        else if (pattern == Pattern.VinylSpeckle) scale = 0.31f;
        else if (pattern == Pattern.Brushed) scale = 0.09f;
        else if (pattern == Pattern.Fabric) scale = 0.22f;
        float n = Mathf.PerlinNoise(x * scale, y * scale);
        if (pattern == Pattern.VinylSpeckle && Mathf.PerlinNoise(x * 0.73f + 9f, y * 0.73f + 3f) > 0.78f) n += 0.38f;
        if (pattern == Pattern.Fabric) n = (n + Mathf.PerlinNoise(x * 0.035f, y * 0.55f)) * 0.5f;
        return Mathf.Clamp01(n);
    }

    static void BuildArchitecture(GameObject root)
    {
        var arch = Child(root, "Hospital Architecture");
        Cube("Vinyl sheet floor with coved base", arch, new Vector3(0, -0.03f, 0), new Vector3(RoomWidth, 0.06f, RoomDepth), vinylFloor);
        Cube("Back painted drywall", arch, new Vector3(0, RoomHeight / 2f, RoomDepth / 2f), new Vector3(RoomWidth, RoomHeight, 0.10f), accentDrywall);
        Cube("Front painted drywall", arch, new Vector3(0, RoomHeight / 2f, -RoomDepth / 2f), new Vector3(RoomWidth, RoomHeight, 0.10f), drywall);
        Cube("Left painted drywall", arch, new Vector3(-RoomWidth / 2f, RoomHeight / 2f, 0), new Vector3(0.10f, RoomHeight, RoomDepth), drywall);
        Cube("Right painted drywall", arch, new Vector3(RoomWidth / 2f, RoomHeight / 2f, 0), new Vector3(0.10f, RoomHeight, RoomDepth), drywall);
        Cube("Acoustic ceiling plane", arch, new Vector3(0, RoomHeight, 0), new Vector3(RoomWidth, 0.06f, RoomDepth), ceilingTile);

        AddCeilingGrid(arch);
        AddBaseboards(arch);
        AddWallProtectionRails(arch);
        AddDoorAndBathroomEntrance(arch);
        AddWindow(arch);
        AddElectricalAndMechanical(arch);
    }

    static void AddCeilingGrid(GameObject parent)
    {
        for (float x = -RoomWidth / 2f; x <= RoomWidth / 2f + 0.01f; x += 0.61f)
            Cube("brushed aluminum ceiling tee", parent, new Vector3(x, RoomHeight + 0.035f, 0), new Vector3(0.025f, 0.025f, RoomDepth), aluminum);
        for (float z = -RoomDepth / 2f; z <= RoomDepth / 2f + 0.01f; z += 0.61f)
            Cube("brushed aluminum ceiling tee", parent, new Vector3(0, RoomHeight + 0.04f, z), new Vector3(RoomWidth, 0.025f, 0.025f), aluminum);
        AddLightPanel(parent, new Vector3(-0.72f, RoomHeight + 0.055f, -0.55f), new Vector3(1.22f, 0.035f, 0.58f));
        AddLightPanel(parent, new Vector3(0.72f, RoomHeight + 0.055f, 1.10f), new Vector3(1.22f, 0.035f, 0.58f));
    }

    static void AddLightPanel(GameObject parent, Vector3 pos, Vector3 scale)
    {
        var panel = Cube("soft recessed fluorescent LED panel", parent, pos, scale, hospitalPlastic);
        var renderer = panel.GetComponent<Renderer>();
        var mat = new Material(hospitalPlastic) { name = "Soft luminous diffuser" };
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(0.74f, 0.82f, 0.88f) * 1.15f);
        renderer.sharedMaterial = mat;
        var light = panel.AddComponent<Light>();
        light.type = LightType.Area;
        light.color = new Color(0.78f, 0.86f, 0.92f);
        light.intensity = 180f;
        light.range = 4.2f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.18f;
    }

    static void AddBaseboards(GameObject parent)
    {
        Cube("coved vinyl baseboard back", parent, new Vector3(0, 0.09f, RoomDepth / 2f - 0.065f), new Vector3(RoomWidth, 0.18f, 0.045f), rubberRail);
        Cube("coved vinyl baseboard front", parent, new Vector3(0, 0.09f, -RoomDepth / 2f + 0.065f), new Vector3(RoomWidth, 0.18f, 0.045f), rubberRail);
        Cube("coved vinyl baseboard left", parent, new Vector3(-RoomWidth / 2f + 0.065f, 0.09f, 0), new Vector3(0.045f, 0.18f, RoomDepth), rubberRail);
        Cube("coved vinyl baseboard right", parent, new Vector3(RoomWidth / 2f - 0.065f, 0.09f, 0), new Vector3(0.045f, 0.18f, RoomDepth), rubberRail);
    }

    static void AddWallProtectionRails(GameObject parent)
    {
        Cube("impact wall protection rail back", parent, new Vector3(0, 1.05f, RoomDepth / 2f - 0.075f), new Vector3(RoomWidth - 0.35f, 0.16f, 0.055f), rubberRail);
        Cube("impact wall protection rail left", parent, new Vector3(-RoomWidth / 2f + 0.075f, 1.05f, 0.5f), new Vector3(0.055f, 0.16f, RoomDepth - 1.2f), rubberRail);
        Cube("impact wall protection rail right", parent, new Vector3(RoomWidth / 2f - 0.075f, 1.05f, 0.4f), new Vector3(0.055f, 0.16f, RoomDepth - 1.45f), rubberRail);
    }

    static void AddDoorAndBathroomEntrance(GameObject parent)
    {
        Cube("solid core patient room door", parent, new Vector3(-1.15f, 1.08f, -RoomDepth / 2f + 0.055f), new Vector3(0.95f, 2.16f, 0.06f), laminateWood);
        Cube("powder coated patient door frame top", parent, new Vector3(-1.15f, 2.21f, -RoomDepth / 2f + 0.02f), new Vector3(1.10f, 0.10f, 0.12f), powderSteel);
        Cube("powder coated patient door frame left", parent, new Vector3(-1.73f, 1.11f, -RoomDepth / 2f + 0.02f), new Vector3(0.10f, 2.22f, 0.12f), powderSteel);
        Cube("powder coated patient door frame right", parent, new Vector3(-0.57f, 1.11f, -RoomDepth / 2f + 0.02f), new Vector3(0.10f, 2.22f, 0.12f), powderSteel);
        Cube("ligature resistant lever handle", parent, new Vector3(-0.79f, 1.03f, -RoomDepth / 2f - 0.025f), new Vector3(0.23f, 0.055f, 0.07f), aluminum);
        Cube("observation safety glass", parent, new Vector3(-1.15f, 1.58f, -RoomDepth / 2f - 0.005f), new Vector3(0.38f, 0.42f, 0.025f), glass);

        Cube("bathroom entrance flush door", parent, new Vector3(RoomWidth / 2f - 0.055f, 1.03f, -1.05f), new Vector3(0.06f, 2.06f, 0.88f), laminateWood);
        Cube("bathroom entrance frame top", parent, new Vector3(RoomWidth / 2f - 0.02f, 2.12f, -1.05f), new Vector3(0.12f, 0.10f, 1.02f), powderSteel);
        Cube("bathroom entrance frame side", parent, new Vector3(RoomWidth / 2f - 0.02f, 1.06f, -1.55f), new Vector3(0.12f, 2.12f, 0.09f), powderSteel);
        Cube("bathroom entrance frame side", parent, new Vector3(RoomWidth / 2f - 0.02f, 1.06f, -0.55f), new Vector3(0.12f, 2.12f, 0.09f), powderSteel);
    }

    static void AddWindow(GameObject parent)
    {
        Cube("recessed window shadow box", parent, new Vector3(0.75f, 1.55f, RoomDepth / 2f - 0.115f), new Vector3(1.35f, 0.96f, 0.08f), drywall);
        Cube("tempered exterior window glass", parent, new Vector3(0.75f, 1.55f, RoomDepth / 2f - 0.165f), new Vector3(1.15f, 0.78f, 0.035f), glass);
        Cube("powder coated window trim top", parent, new Vector3(0.75f, 2.02f, RoomDepth / 2f - 0.20f), new Vector3(1.36f, 0.06f, 0.06f), powderSteel);
        Cube("powder coated window trim bottom", parent, new Vector3(0.75f, 1.08f, RoomDepth / 2f - 0.20f), new Vector3(1.36f, 0.06f, 0.06f), powderSteel);
        Cube("powder coated window trim left", parent, new Vector3(0.07f, 1.55f, RoomDepth / 2f - 0.20f), new Vector3(0.06f, 0.96f, 0.06f), powderSteel);
        Cube("powder coated window trim right", parent, new Vector3(1.43f, 1.55f, RoomDepth / 2f - 0.20f), new Vector3(0.06f, 0.96f, 0.06f), powderSteel);
        for (int i = 0; i < 8; i++)
            Cube("white horizontal window blind slat", parent, new Vector3(0.75f, 1.90f - i * 0.095f, RoomDepth / 2f - 0.24f), new Vector3(1.08f, 0.025f, 0.035f), hospitalPlastic);
    }

    static void AddElectricalAndMechanical(GameObject parent)
    {
        Cube("medical headwall service rail", parent, new Vector3(-0.82f, 1.55f, RoomDepth / 2f - 0.12f), new Vector3(1.35f, 0.34f, 0.075f), hospitalPlastic);
        Cube("brushed aluminum headwall trim", parent, new Vector3(-0.82f, 1.78f, RoomDepth / 2f - 0.17f), new Vector3(1.45f, 0.035f, 0.035f), aluminum);
        for (int i = 0; i < 3; i++)
            Cube("medical outlet plate", parent, new Vector3(-1.32f + i * 0.32f, 1.52f, RoomDepth / 2f - 0.185f), new Vector3(0.16f, 0.20f, 0.025f), powderSteel);
        Cube("nurse call button station", parent, new Vector3(-0.26f, 1.45f, RoomDepth / 2f - 0.185f), new Vector3(0.18f, 0.22f, 0.035f), hospitalPlastic);
        Cube("light switch plate", parent, new Vector3(-0.43f, 1.20f, -RoomDepth / 2f + 0.02f), new Vector3(0.12f, 0.20f, 0.025f), hospitalPlastic);
        Cube("tamper resistant electrical outlet", parent, new Vector3(1.55f, 0.42f, -RoomDepth / 2f + 0.02f), new Vector3(0.16f, 0.11f, 0.025f), hospitalPlastic);
        Cube("linear HVAC supply grille", parent, new Vector3(1.25f, RoomHeight + 0.065f, -1.30f), new Vector3(0.72f, 0.035f, 0.26f), aluminum);
        Cube("round smoke detector", parent, new Vector3(-1.45f, RoomHeight + 0.075f, 1.65f), new Vector3(0.26f, 0.035f, 0.26f), hospitalPlastic);
        Cube("privacy curtain ceiling track", parent, new Vector3(-0.95f, RoomHeight + 0.075f, 0.15f), new Vector3(0.05f, 0.045f, 3.75f), aluminum);
        for (int i = 0; i < 12; i++)
            Cube("privacy curtain carriers", parent, new Vector3(-0.95f, RoomHeight - 0.05f, -1.55f + i * 0.26f), new Vector3(0.045f, 0.065f, 0.025f), hospitalPlastic);
    }

    static void BuildFurniture(GameObject root)
    {
        var furn = Child(root, "Realistic Hospital Furniture");
        AddHospitalBed(furn, new Vector3(-0.78f, 0.34f, 0.88f));
        AddWardrobe(furn, new Vector3(1.55f, 0.95f, -1.92f));
        AddNightstand(furn, new Vector3(-1.58f, 0.38f, 0.12f));
        AddOverbedTable(furn, new Vector3(0.14f, 0.73f, 0.58f));
        AddPatientChair(furn, new Vector3(1.22f, 0.42f, 0.18f));
        AddTelevision(furn, new Vector3(1.15f, 1.65f, -RoomDepth / 2f + 0.11f));
        AddWhiteboard(furn, new Vector3(-1.25f, 1.58f, -RoomDepth / 2f + 0.09f));
        AddTrashCan(furn, new Vector3(1.70f, 0.22f, -0.18f));
    }

    static void AddHospitalBed(GameObject parent, Vector3 pos)
    {
        Cube("behavioral health hospital bed frame", parent, pos + new Vector3(0, 0.18f, 0), new Vector3(1.04f, 0.22f, 2.12f), powderSteel);
        Cube("pressure redistribution mattress", parent, pos + new Vector3(0, 0.36f, 0), new Vector3(0.96f, 0.20f, 1.98f), hospitalPlastic);
        Cube("fitted white sheet", parent, pos + new Vector3(0, 0.49f, 0.10f), new Vector3(0.92f, 0.055f, 1.62f), CreatePbr("PBR Clean Cotton Sheet", new Color(0.86f, 0.87f, 0.84f), 0, 0.9f, 0.16f, Pattern.Fabric));
        Cube("low profile headboard", parent, pos + new Vector3(0, 0.67f, 1.10f), new Vector3(1.05f, 0.68f, 0.09f), laminateWood);
        Cube("low profile footboard", parent, pos + new Vector3(0, 0.56f, -1.10f), new Vector3(1.05f, 0.46f, 0.09f), laminateWood);
        Cube("integrated side rail left", parent, pos + new Vector3(-0.55f, 0.62f, 0.05f), new Vector3(0.055f, 0.36f, 1.25f), aluminum);
        Cube("integrated side rail right", parent, pos + new Vector3(0.55f, 0.62f, 0.05f), new Vector3(0.055f, 0.36f, 1.25f), aluminum);
        Cube("pillow", parent, pos + new Vector3(0, 0.58f, 0.78f), new Vector3(0.72f, 0.12f, 0.34f), hospitalPlastic);
    }

    static void AddWardrobe(GameObject parent, Vector3 pos)
    {
        Cube("built in laminate wardrobe carcass", parent, pos, new Vector3(0.72f, 1.90f, 0.50f), laminateWood);
        Cube("wardrobe recessed toe kick", parent, pos + new Vector3(0, -0.83f, -0.02f), new Vector3(0.58f, 0.13f, 0.42f), rubberRail);
        Cube("wardrobe vertical pull", parent, pos + new Vector3(-0.23f, 0.16f, -0.27f), new Vector3(0.035f, 0.62f, 0.035f), aluminum);
        Cube("wardrobe door seam", parent, pos + new Vector3(0.0f, 0.06f, -0.265f), new Vector3(0.025f, 1.66f, 0.025f), rubberRail);
    }

    static void AddNightstand(GameObject parent, Vector3 pos)
    {
        Cube("laminate bedside nightstand", parent, pos, new Vector3(0.48f, 0.76f, 0.42f), laminateWood);
        Cube("nightstand drawer face", parent, pos + new Vector3(0, 0.14f, -0.225f), new Vector3(0.42f, 0.19f, 0.035f), laminateWood);
        Cube("nightstand open cubby shadow", parent, pos + new Vector3(0, -0.17f, -0.225f), new Vector3(0.39f, 0.25f, 0.035f), markerInk);
        Cube("nightstand drawer pull", parent, pos + new Vector3(0, 0.14f, -0.255f), new Vector3(0.22f, 0.035f, 0.035f), aluminum);
    }

    static void AddOverbedTable(GameObject parent, Vector3 pos)
    {
        Cube("overbed table laminate top", parent, pos, new Vector3(0.86f, 0.055f, 0.46f), laminateWood);
        Cube("overbed table steel mast", parent, pos + new Vector3(0.34f, -0.34f, 0.10f), new Vector3(0.055f, 0.68f, 0.055f), aluminum);
        Cube("overbed table rolling base", parent, pos + new Vector3(0.18f, -0.69f, 0.10f), new Vector3(0.55f, 0.055f, 0.40f), powderSteel);
    }

    static void AddPatientChair(GameObject parent, Vector3 pos)
    {
        Cube("molded patient chair seat", parent, pos, new Vector3(0.58f, 0.12f, 0.54f), softFabric);
        Cube("molded patient chair back", parent, pos + new Vector3(0, 0.45f, 0.22f), new Vector3(0.58f, 0.72f, 0.10f), softFabric);
        Cube("chair left arm", parent, pos + new Vector3(-0.35f, 0.24f, 0.02f), new Vector3(0.09f, 0.15f, 0.56f), powderSteel);
        Cube("chair right arm", parent, pos + new Vector3(0.35f, 0.24f, 0.02f), new Vector3(0.09f, 0.15f, 0.56f), powderSteel);
        for (int sx = -1; sx <= 1; sx += 2)
        for (int sz = -1; sz <= 1; sz += 2)
            Cube("chair powder coated leg", parent, pos + new Vector3(sx * 0.23f, -0.26f, sz * 0.20f), new Vector3(0.055f, 0.52f, 0.055f), powderSteel);
    }

    static void AddTelevision(GameObject parent, Vector3 pos)
    {
        Cube("wall mounted patient television screen", parent, pos, new Vector3(0.92f, 0.52f, 0.045f), markerInk);
        Cube("television brushed bezel", parent, pos + new Vector3(0, 0, -0.02f), new Vector3(1.00f, 0.60f, 0.025f), aluminum);
        Cube("tamper resistant TV wall bracket", parent, pos + new Vector3(0, -0.43f, 0.03f), new Vector3(0.30f, 0.24f, 0.08f), powderSteel);
    }

    static void AddWhiteboard(GameObject parent, Vector3 pos)
    {
        Cube("patient daily plan whiteboard", parent, pos, new Vector3(0.82f, 0.52f, 0.025f), hospitalPlastic);
        Cube("whiteboard aluminum frame top", parent, pos + new Vector3(0, 0.28f, -0.015f), new Vector3(0.90f, 0.035f, 0.035f), aluminum);
        Cube("whiteboard aluminum frame bottom", parent, pos + new Vector3(0, -0.28f, -0.015f), new Vector3(0.90f, 0.035f, 0.035f), aluminum);
        Cube("whiteboard marker tray", parent, pos + new Vector3(0.18f, -0.33f, -0.02f), new Vector3(0.42f, 0.035f, 0.055f), aluminum);
    }

    static void AddTrashCan(GameObject parent, Vector3 pos)
    {
        Cube("small fire safe hospital trash can body", parent, pos, new Vector3(0.36f, 0.44f, 0.30f), powderSteel);
        Cube("trash can black liner", parent, pos + new Vector3(0, 0.24f, 0), new Vector3(0.32f, 0.035f, 0.26f), markerInk);
    }

    static void BuildProps(GameObject root)
    {
        var props = Child(root, "Believable Patient Props");
        Cube("stack of paperback books", props, new Vector3(-1.58f, 0.79f, -0.03f), new Vector3(0.25f, 0.055f, 0.18f), CreatePbr("PBR Book Cover Muted Teal", new Color(0.12f, 0.41f, 0.42f), 0, 0.72f, 0.08f, Pattern.PowderCoat));
        Cube("tissue box", props, new Vector3(-1.48f, 0.83f, 0.15f), new Vector3(0.24f, 0.11f, 0.13f), hospitalPlastic);
        Cube("plastic cup", props, new Vector3(0.05f, 0.79f, 0.46f), new Vector3(0.10f, 0.14f, 0.10f), glass);
        Cube("water pitcher", props, new Vector3(0.22f, 0.84f, 0.45f), new Vector3(0.18f, 0.24f, 0.14f), glass);
        Cube("remote control", props, new Vector3(-0.24f, 0.81f, 0.44f), new Vector3(0.09f, 0.025f, 0.24f), markerInk);
        Cube("patient paperwork", props, new Vector3(0.00f, 0.815f, 0.70f), new Vector3(0.28f, 0.012f, 0.21f), hospitalPlastic);
        Cube("behavioral health worksheets", props, new Vector3(0.09f, 0.83f, 0.76f), new Vector3(0.28f, 0.012f, 0.21f), hospitalPlastic);
        Cube("dry erase marker", props, new Vector3(-1.05f, 1.23f, -RoomDepth / 2f + 0.03f), new Vector3(0.24f, 0.035f, 0.035f), markerInk);
        Cube("quiet wall clock", props, new Vector3(1.70f, 2.10f, -RoomDepth / 2f + 0.035f), new Vector3(0.34f, 0.34f, 0.035f), hospitalPlastic);
    }

    static void UpgradeLightingAndCamera(GameObject root)
    {
        var lighting = Child(root, "Production Lighting And Camera Presentation");
        var probeObj = new GameObject("Patient Room Reflection Probe");
        probeObj.transform.SetParent(lighting.transform);
        probeObj.transform.position = new Vector3(0, 1.35f, 0);
        var probe = probeObj.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.boxProjection = true;
        probe.size = new Vector3(RoomWidth, RoomHeight, RoomDepth);
        probe.intensity = 0.55f;

        var fill = new GameObject("soft indirect wall bounce");
        fill.transform.SetParent(lighting.transform);
        fill.transform.position = new Vector3(0.2f, 2.15f, -1.8f);
        var light = fill.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(0.74f, 0.80f, 0.84f);
        light.intensity = 0.42f;
        light.range = 4.5f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.08f;

        var cam = Camera.main;
        if (cam != null)
        {
            cam.fieldOfView = 58f;
            cam.nearClipPlane = 0.03f;
            cam.farClipPlane = 80f;
            cam.transform.position = new Vector3(0.85f, 1.55f, -3.15f);
            cam.transform.rotation = Quaternion.Euler(11f, -17f, 0f);
            cam.allowHDR = true;
            cam.allowMSAA = true;
        }
    }

    static void ConfigurePostProcessing(GameObject root)
    {
        var profileType = Type.GetType("UnityEngine.Rendering.PostProcessing.PostProcessProfile, Unity.Postprocessing.Runtime");
        var volumeType = Type.GetType("UnityEngine.Rendering.PostProcessing.PostProcessVolume, Unity.Postprocessing.Runtime");
        if (profileType == null || volumeType == null)
            return;

        try
        {
            var go = new GameObject("Natural Exposure ACES Post Processing");
            go.transform.SetParent(root.transform);
            var volume = go.AddComponent(volumeType);
            volumeType.GetField("isGlobal").SetValue(volume, true);
            volumeType.GetField("priority").SetValue(volume, 10f);

            var profile = ScriptableObject.CreateInstance(profileType);
            AssetDatabase.CreateAsset(profile, $"{AssetRoot}/ProductionPatientRoomPostProcessing.asset");
            var sharedProfile = volumeType.GetField("sharedProfile");
            if (sharedProfile != null) sharedProfile.SetValue(volume, profile);
            var profileProperty = volumeType.GetProperty("profile");
            if (profileProperty != null && profileProperty.CanWrite) profileProperty.SetValue(volume, profile, null);

            AddPostEffect(profile, profileType, "UnityEngine.Rendering.PostProcessing.AmbientOcclusion, Unity.Postprocessing.Runtime", effect =>
            {
                SetParameter(effect, "intensity", 0.42f);
                SetParameter(effect, "radius", 0.55f);
            });
            AddPostEffect(profile, profileType, "UnityEngine.Rendering.PostProcessing.Bloom, Unity.Postprocessing.Runtime", effect =>
            {
                SetParameter(effect, "intensity", 0.18f);
                SetParameter(effect, "threshold", 1.15f);
                SetParameter(effect, "softKnee", 0.58f);
            });
            AddPostEffect(profile, profileType, "UnityEngine.Rendering.PostProcessing.ColorGrading, Unity.Postprocessing.Runtime", effect =>
            {
                SetParameter(effect, "postExposure", 0.05f);
                SetParameter(effect, "temperature", -2f);
                SetParameter(effect, "saturation", -4f);
                SetEnumParameter(effect, "tonemapper", "UnityEngine.Rendering.PostProcessing.Tonemapper, Unity.Postprocessing.Runtime", "ACES");
            });

            var cam = Camera.main;
            var layerType = Type.GetType("UnityEngine.Rendering.PostProcessing.PostProcessLayer, Unity.Postprocessing.Runtime");
            if (cam != null && layerType != null && cam.GetComponent(layerType) == null)
                cam.gameObject.AddComponent(layerType);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Post-processing package was detected, but automatic profile setup could not finish: " + e.Message);
        }
    }

    static void AddPostEffect(ScriptableObject profile, Type profileType, string effectTypeName, Action<object> configure)
    {
        var effectType = Type.GetType(effectTypeName);
        if (effectType == null) return;

        object effect = null;
        var addByType = profileType.GetMethod("AddSettings", new[] { typeof(Type) });
        if (addByType != null) effect = addByType.Invoke(profile, new object[] { effectType });
        if (effect == null) return;

        SetParameter(effect, "enabled", true);
        configure(effect);
    }

    static void SetParameter(object effect, string fieldName, object value)
    {
        var field = effect.GetType().GetField(fieldName);
        if (field == null) return;
        var parameter = field.GetValue(effect);
        if (parameter == null) return;
        var valueField = parameter.GetType().GetField("value");
        if (valueField != null) valueField.SetValue(parameter, value);
    }

    static void SetEnumParameter(object effect, string fieldName, string enumTypeName, string enumValue)
    {
        var enumType = Type.GetType(enumTypeName);
        if (enumType == null) return;
        SetParameter(effect, fieldName, Enum.Parse(enumType, enumValue));
    }

    static void TryAssignMaterialsToExistingGraybox()
    {
        foreach (var renderer in UnityEngine.Object.FindObjectsOfType<Renderer>())
        {
            if (renderer.transform.root.name == RootName) continue;
            var n = renderer.name.ToLowerInvariant();
            if (n.Contains("wall")) renderer.sharedMaterial = drywall;
            else if (n.Contains("floor")) renderer.sharedMaterial = vinylFloor;
            else if (n.Contains("ceil")) renderer.sharedMaterial = ceilingTile;
            else if (n.Contains("door") || n.Contains("table") || n.Contains("cabinet") || n.Contains("wardrobe")) renderer.sharedMaterial = laminateWood;
            else if (n.Contains("metal") || n.Contains("rail") || n.Contains("frame")) renderer.sharedMaterial = aluminum;
            else if (n.Contains("chair") || n.Contains("fabric")) renderer.sharedMaterial = softFabric;
            else if (n.Contains("plastic") || n.Contains("bed") || n.Contains("sink")) renderer.sharedMaterial = hospitalPlastic;
        }
    }

    static GameObject Cube(string name, GameObject parent, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent.transform);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
        var col = go.GetComponent<Collider>();
        if (col != null) UnityEngine.Object.DestroyImmediate(col);
        return go;
    }

    static GameObject Child(GameObject root, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform);
        go.transform.localPosition = Vector3.zero;
        return go;
    }

    enum Pattern
    {
        FinePlaster,
        CeilingPores,
        VinylSpeckle,
        WoodGrain,
        Brushed,
        PowderCoat,
        SubtlePlastic,
        Rubber,
        Fabric
    }
}
