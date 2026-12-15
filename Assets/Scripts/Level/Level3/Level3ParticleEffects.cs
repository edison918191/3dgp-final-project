using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns and manages 6 URP-compatible particle effects for Level 3 Control Center.
/// Attach this to an empty GameObject (e.g., Level3_VFX).
/// </summary>
public class Level3SceneVFX : MonoBehaviour
{
    [Header("Enable Effects")]
    [SerializeField] private bool enableAmbientDust = true;
    [SerializeField] private bool enableBarrierParticles = true;
    [SerializeField] private bool enableReactorVortex = true;
    [SerializeField] private bool enableSteamVents = true;
    [SerializeField] private bool enableElectricalSparks = true;
    [SerializeField] private bool enableChestAndTableHighlights = true;

    [Header("Optional URP Particle Materials (Recommended for Builds)")]
    [Tooltip("URP/Particles/Unlit (Transparent + Additive). Leave empty to auto-create in Editor.")]
    [SerializeField] private Material additiveParticleMaterial;
    [Tooltip("URP/Particles/Unlit (Transparent + Alpha). Leave empty to auto-create in Editor.")]
    [SerializeField] private Material alphaParticleMaterial;

    [Header("Scene References (Auto-found if empty)")]
    [SerializeField] private SciFiLightingController lightingController;

    [Header("Custom Positions (Adjust to match your walls/racks)")]
    [SerializeField] private Vector3 fallbackReactorPosition = new Vector3(0f, 2.2f, 45f);
    [SerializeField]
    private Vector3[] steamVentPositions =
    {
        new Vector3(-22f, 6.5f, -25f),
        new Vector3( 22f, 6.5f, -25f),
        new Vector3(-22f, 6.5f,   0f),
        new Vector3( 22f, 6.5f,   0f)
    };
    [SerializeField]
    private Vector3[] sparkPositions =
    {
        new Vector3(-23f, 3.2f, -18f),
        new Vector3( 23f, 3.2f, -18f),
        new Vector3(-23f, 3.2f,  12f),
        new Vector3( 23f, 3.2f,  12f)
    };

    [Header("Alert Mode Color")]
    [SerializeField] private Color normalAccentColor = new Color(0.25f, 0.85f, 1f, 0.75f);
    [SerializeField] private Color alertAccentColor = new Color(1f, 0.2f, 0.12f, 0.85f);
    [SerializeField] private float alertColorLerpSpeed = 2.5f;

    private struct LinkedVfx
    {
        public GameObject target;
        public BossGate bossGate;
        public GameObject vfxObject;
    }

    private readonly List<LinkedVfx> linkedEffects = new List<LinkedVfx>();
    private readonly List<ParticleSystem> alertTintSystems = new List<ParticleSystem>();

    private Material runtimeAdditiveMat;
    private Material runtimeAlphaMat;
    private Texture2D glowTexture;
    private Texture2D smokeTexture;
    private Transform vfxRoot;
    private float alertBlend;

    private void Start()
    {
        if (lightingController == null)
            lightingController = FindAnyObjectByType<SciFiLightingController>();

        GameObject rootObj = new GameObject("Level3_GeneratedVFX");
        vfxRoot = rootObj.transform;
        vfxRoot.SetParent(transform, false);

        PrepareMaterials();

        if (enableAmbientDust)
            CreateAmbientDust();

        if (enableBarrierParticles)
            CreateBarrierParticles();

        if (enableReactorVortex)
            CreateReactorVortex();

        if (enableSteamVents)
            CreateSteamVents();

        if (enableElectricalSparks)
            CreateElectricalSparks();

        if (enableChestAndTableHighlights)
            CreateChestAndTableHighlights();
    }

    private void Update()
    {
        UpdateLinkedEffects();
        UpdateAlertTint();
    }

    private void OnDestroy()
    {
        if (runtimeAdditiveMat != null) Destroy(runtimeAdditiveMat);
        if (runtimeAlphaMat != null) Destroy(runtimeAlphaMat);
        if (glowTexture != null) Destroy(glowTexture);
        if (smokeTexture != null) Destroy(smokeTexture);
    }

    private void UpdateLinkedEffects()
    {
        for (int i = linkedEffects.Count - 1; i >= 0; i--)
        {
            LinkedVfx entry = linkedEffects[i];
            if (entry.vfxObject == null)
            {
                linkedEffects.RemoveAt(i);
                continue;
            }

            bool shouldBeActive = entry.target != null && entry.target.activeInHierarchy;
            if (shouldBeActive && entry.bossGate != null && entry.bossGate.IsUnlocked)
                shouldBeActive = false;

            if (entry.vfxObject.activeSelf != shouldBeActive)
                entry.vfxObject.SetActive(shouldBeActive);
        }
    }

    private void UpdateAlertTint()
    {
        if (lightingController == null || alertTintSystems.Count == 0)
            return;

        float target = lightingController.isAlertMode ? 1f : 0f;
        if (Mathf.Approximately(alertBlend, target))
            return;

        alertBlend = Mathf.MoveTowards(alertBlend, target, Time.deltaTime * alertColorLerpSpeed);
        Color currentColor = Color.Lerp(normalAccentColor, alertAccentColor, alertBlend);

        for (int i = 0; i < alertTintSystems.Count; i++)
        {
            ParticleSystem ps = alertTintSystems[i];
            if (ps == null) continue;

            ParticleSystem.MainModule main = ps.main;
            main.startColor = currentColor;
        }
    }

    // 1. 全場懸浮科技微塵
    private void CreateAmbientDust()
    {
        ParticleSystem ps = CreateBaseSystem("VFX_AmbientDataDust", new Vector3(0f, 4.2f, 0f), GetAdditiveMat());

        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 11f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.13f);
        main.startColor = new Color(normalAccentColor.r, normalAccentColor.g, normalAccentColor.b, 0.45f);
        main.maxParticles = 240;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.prewarm = true;

        var emission = ps.emission;
        emission.rateOverTime = 24f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(48f, 7.5f, 92f);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.25f;
        noise.frequency = 0.35f;

        ApplyFadeInOut(ps, 0.15f, 0.85f);
        alertTintSystems.Add(ps);
    }

    // 2. 能量屏障微粒（Energy Barrier 0 / 1 / BossGate）
    private void CreateBarrierParticles()
    {
        string[] barrierNames = { "Energy Barrier 0", "Energy Barrier 1", "BossGate" };

        foreach (string targetName in barrierNames)
        {
            GameObject target = GameObject.Find(targetName);
            if (target == null)
                continue;

            Bounds bounds = GetObjectBounds(target, new Vector3(14f, 6f, 0.5f));
            Vector3 spawnPos = new Vector3(bounds.center.x, bounds.min.y + 0.3f, bounds.center.z);
            ParticleSystem ps = CreateBaseSystem("VFX_Barrier_" + targetName, spawnPos, GetAdditiveMat());

            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.8f, 3.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.2f);
            main.startColor = new Color(0.25f, 0.9f, 1f, 0.8f);
            main.maxParticles = 120;
            main.prewarm = true;

            var emission = ps.emission;
            emission.rateOverTime = 28f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(Mathf.Max(2f, bounds.size.x * 0.9f), 0.2f, Mathf.Max(0.2f, bounds.size.z));

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(0f);
            vel.y = new ParticleSystem.MinMaxCurve(1.4f);
            vel.z = new ParticleSystem.MinMaxCurve(0f);

            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.3f;
            noise.frequency = 1.2f;

            ApplyFadeInOut(ps, 0.1f, 0.8f);

            linkedEffects.Add(new LinkedVfx
            {
                target = target,
                bossGate = target.GetComponent<BossGate>(),
                vfxObject = ps.gameObject
            });
        }
    }

    // 3. 反應爐／核心室上升能量流
    private void CreateReactorVortex()
    {
        GameObject reactorLight = GameObject.Find("Reactor cyan light");
        Vector3 pos = reactorLight != null
            ? new Vector3(reactorLight.transform.position.x, 1.2f, reactorLight.transform.position.z)
            : fallbackReactorPosition;

        ParticleSystem ps = CreateBaseSystem("VFX_ReactorCoreVortex", pos, GetAdditiveMat());

        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.32f);
        main.startColor = normalAccentColor;
        main.maxParticles = 160;
        main.prewarm = true;

        var emission = ps.emission;
        emission.rateOverTime = 38f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 2.6f;
        shape.radiusThickness = 0.35f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(0f);
        vel.y = new ParticleSystem.MinMaxCurve(2.2f);
        vel.z = new ParticleSystem.MinMaxCurve(0f);
        vel.orbitalY = new ParticleSystem.MinMaxCurve(1.6f);
        vel.radial = new ParticleSystem.MinMaxCurve(-0.25f);

        ApplyFadeInOut(ps, 0.15f, 0.75f);
        alertTintSystems.Add(ps);
    }

    // 4. 走道冷卻管洩壓蒸氣
    private void CreateSteamVents()
    {
        for (int i = 0; i < steamVentPositions.Length; i++)
        {
            Vector3 pos = steamVentPositions[i];
            ParticleSystem ps = CreateBaseSystem("VFX_CoolantSteam_" + i, pos, GetAlphaMat());

            // 讓噴嘴朝向走道中央斜下方
            float inwardX = pos.x >= 0f ? -0.45f : 0.45f;
            ps.transform.rotation = Quaternion.LookRotation(new Vector3(inwardX, -1f, 0f));

            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.2f, 3.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);
            main.startColor = new Color(0.75f, 0.88f, 1f, 0.16f);
            main.maxParticles = 60;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            ParticleSystem.Burst burst = new ParticleSystem.Burst(i * 1.1f, (short)10, (short)16);
            burst.cycleCount = 0;
            burst.repeatInterval = 4.8f + (i % 2) * 1.3f;
            emission.SetBursts(new[] { burst });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 18f;
            shape.radius = 0.15f;

            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 2.2f));

            var damping = ps.limitVelocityOverLifetime;
            damping.enabled = true;
            damping.limit = 1.2f;
            damping.dampen = 0.18f;

            ApplyFadeInOut(ps, 0.12f, 0.65f);
        }
    }

    // 5. 伺服器機櫃／牆面故障電弧火花
    private void CreateElectricalSparks()
    {
        for (int i = 0; i < sparkPositions.Length; i++)
        {
            Vector3 pos = sparkPositions[i];
            ParticleSystem ps = CreateBaseSystem("VFX_ElectricalSparks_" + i, pos, GetAdditiveMat());

            float inwardX = pos.x >= 0f ? -1f : 1f;
            ps.transform.rotation = Quaternion.LookRotation(new Vector3(inwardX, 0.25f, 0f));

            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.85f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6.0f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.72f, 0.2f, 1f),
                new Color(0.55f, 0.92f, 1f, 1f));
            main.gravityModifier = 1.4f;
            main.maxParticles = 40;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            ParticleSystem.Burst burst = new ParticleSystem.Burst(0.6f + i * 0.9f, (short)8, (short)16);
            burst.cycleCount = 0;
            burst.repeatInterval = 3.6f + (i % 3) * 1.1f;
            emission.SetBursts(new[] { burst });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 32f;
            shape.radius = 0.12f;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.08f;
            renderer.lengthScale = 1.6f;

            ApplyFadeInOut(ps, 0.05f, 0.7f);
        }
    }

    // 6. 寶箱暖金光點 & 中央操作台互動光點
    private void CreateChestAndTableHighlights()
    {
        string[] chestNames = { "Chest", "Chest (1)", "Chest (2)", "Chest (3)", "Chest (4)", "Chest (5)" };
        foreach (string chestName in chestNames)
        {
            GameObject chest = GameObject.Find(chestName);
            if (chest == null)
                continue;

            Bounds bounds = GetObjectBounds(chest, Vector3.one);
            Vector3 pos = new Vector3(bounds.center.x, bounds.center.y + 0.15f, bounds.center.z);
            ParticleSystem ps = CreateBaseSystem("VFX_LootGlow_" + chestName, pos, GetAdditiveMat());

            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.65f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
            main.startColor = new Color(1f, 0.76f, 0.22f, 0.85f);
            main.maxParticles = 30;
            main.prewarm = true;

            var emission = ps.emission;
            emission.rateOverTime = 8f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(0.9f, 0.25f, 0.9f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(0f);
            vel.y = new ParticleSystem.MinMaxCurve(0.55f);
            vel.z = new ParticleSystem.MinMaxCurve(0f);

            ApplyFadeInOut(ps, 0.15f, 0.75f);

            linkedEffects.Add(new LinkedVfx
            {
                target = chest,
                vfxObject = ps.gameObject
            });
        }

        GameObject table = GameObject.Find("Central operations table");
        if (table != null)
        {
            Bounds bounds = GetObjectBounds(table, new Vector3(2.5f, 1f, 2.5f));
            Vector3 pos = new Vector3(bounds.center.x, bounds.max.y + 0.15f, bounds.center.z);
            ParticleSystem ps = CreateBaseSystem("VFX_CentralTableHolo", pos, GetAdditiveMat());

            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
            main.startColor = new Color(0.2f, 0.9f, 1f, 0.75f);
            main.maxParticles = 45;
            main.prewarm = true;

            var emission = ps.emission;
            emission.rateOverTime = 14f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(Mathf.Min(3.5f, bounds.size.x * 0.7f), 0.1f, Mathf.Min(3.5f, bounds.size.z * 0.7f));

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(0f);
            vel.y = new ParticleSystem.MinMaxCurve(0.75f);
            vel.z = new ParticleSystem.MinMaxCurve(0f);

            ApplyFadeInOut(ps, 0.15f, 0.75f);
        }
    }

    // --- Helpers ---

    private ParticleSystem CreateBaseSystem(string objectName, Vector3 worldPosition, Material mat)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(vfxRoot, false);
        go.transform.position = worldPosition;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        ps.Play();
        return ps;
    }

    private static void ApplyFadeInOut(ParticleSystem ps, float fadeInEnd, float fadeOutStart)
    {
        var col = ps.colorOverLifetime;
        col.enabled = true;

        Gradient grad = new Gradient();
        grad.SetKeys(
            new[]
            {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, fadeInEnd),
                new GradientAlphaKey(1f, fadeOutStart),
                new GradientAlphaKey(0f, 1f)
            });

        col.color = new ParticleSystem.MinMaxGradient(grad);
    }

    private static Bounds GetObjectBounds(GameObject target, Vector3 fallbackSize)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return new Bounds(target.transform.position, fallbackSize);

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }

    private void PrepareMaterials()
    {
        if (additiveParticleMaterial == null)
        {
            glowTexture = CreateRadialTexture(64, 2.4f);
            runtimeAdditiveMat = CreateUrpParticleMaterial(glowTexture, true);
        }

        if (alphaParticleMaterial == null)
        {
            smokeTexture = CreateRadialTexture(64, 1.35f);
            runtimeAlphaMat = CreateUrpParticleMaterial(smokeTexture, false);
        }
    }

    private Material GetAdditiveMat() => additiveParticleMaterial != null ? additiveParticleMaterial : runtimeAdditiveMat;
    private Material GetAlphaMat() => alphaParticleMaterial != null ? alphaParticleMaterial : runtimeAlphaMat;

    private static Material CreateUrpParticleMaterial(Texture2D texture, bool additive)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        Material mat = new Material(shader);
        mat.SetTexture("_BaseMap", texture);
        mat.SetTexture("_MainTex", texture);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetColor("_Color", Color.white);
        mat.SetFloat("_Surface", 1f); // Transparent
        mat.SetFloat("_Blend", additive ? 2f : 0f); // 2 = Additive, 0 = Alpha
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)(additive
            ? UnityEngine.Rendering.BlendMode.One
            : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return mat;
    }

    private static Texture2D CreateRadialTexture(int size, float falloffPower)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];
        float half = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float dist = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                float alpha = Mathf.Pow(1f - dist, falloffPower);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }
}