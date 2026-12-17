using System.Collections.Generic;
using UnityEngine;

public static class Level3ProceduralSfx
{
    private const int SampleRate = 44100;
    private static readonly Dictionary<string, AudioClip> Cache = new Dictionary<string, AudioClip>();

    public static AudioClip GetThunderChargeClip() => GetOrCreate("SFX_ThunderCharge", CreateThunderCharge);
    public static AudioClip GetThunderBeamLoopClip() => GetOrCreate("SFX_ThunderBeamLoop", CreateThunderBeamLoop);
    public static AudioClip GetThunderDeathClip() => GetOrCreate("SFX_ThunderDeath", CreateThunderDeath);

    public static AudioClip GetTeleportWarpClip() => GetOrCreate("SFX_TeleportWarp", CreateTeleportWarp);
    public static AudioClip GetTeleportAttackClip() => GetOrCreate("SFX_TeleportAttack", CreateTeleportAttack);
    public static AudioClip GetTeleportRecoveryClip() => GetOrCreate("SFX_TeleportRecovery", CreateTeleportRecovery);
    public static AudioClip GetRobotDeathClip() => GetOrCreate("SFX_RobotDeath", CreateRobotDeath);

    public static AudioClip GetOmegaProjectileClip() => GetOrCreate("SFX_OmegaProjectile", CreateOmegaProjectile);
    public static AudioClip GetOmegaBeamChargeClip() => GetOrCreate("SFX_OmegaBeamCharge", CreateOmegaBeamCharge);
    public static AudioClip GetOmegaBeamLoopClip() => GetOrCreate("SFX_OmegaBeamLoop", CreateOmegaBeamLoop);
    public static AudioClip GetOmegaSummonClip() => GetOrCreate("SFX_OmegaSummon", CreateOmegaSummon);
    public static AudioClip GetOmegaDeathClip() => GetOrCreate("SFX_OmegaDeath", CreateOmegaDeath);

    public static AudioClip GetEnergySoldierShotClip() => GetOrCreate("SFX_EnergySoldierShot", CreateEnergySoldierShot);
    public static AudioClip GetEnergyShieldActivateClip() => GetOrCreate("SFX_EnergyShieldActivate", CreateEnergyShieldActivate);
    public static AudioClip GetEnergyShieldHitClip() => GetOrCreate("SFX_EnergyShieldHit", CreateEnergyShieldHit);
    public static AudioClip GetEnergySoldierDeathClip() => GetOrCreate("SFX_EnergySoldierDeath", CreateEnergySoldierDeath);

    public static void PlayOneShot3D(
        AudioClip clip,
        Vector3 position,
        float volume = 1f,
        float spatialBlend = 1f,
        float minDistance = 4f,
        float maxDistance = 40f,
        float pitch = 1f)
    {
        if (clip == null || volume <= 0f)
            return;

        GameObject temp = new GameObject("TempSFX_" + clip.name);
        temp.transform.position = position;

        AudioSource source = temp.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.spatialBlend = spatialBlend;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.Play();

        Object.Destroy(temp, clip.length / Mathf.Max(0.1f, Mathf.Abs(pitch)) + 0.1f);
    }

    private static AudioClip GetOrCreate(string key, System.Func<AudioClip> factory)
    {
        if (Cache.TryGetValue(key, out AudioClip clip) && clip != null)
            return clip;

        clip = factory();
        Cache[key] = clip;
        return clip;
    }

    // --- Thunder Sentinel ---

    private static AudioClip CreateThunderCharge()
    {
        const float duration = 0.55f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(101);
        float phase = 0f;
        float humPhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(240f, 1750f, t * t);
            phase += 2f * Mathf.PI * freq / SampleRate;
            humPhase += 2f * Mathf.PI * 60f / SampleRate;

            float spark = rng.NextDouble() < (0.015 + 0.04 * t) ? (float)(rng.NextDouble() * 2.0 - 1.0) * 0.45f : 0f;
            float env = FadeEnvelope(i, count, 0.02f, 0.04f) * (0.35f + 0.65f * t);
            float sample = (Mathf.Sin(phase) * 0.55f + Mathf.Sin(phase * 2f) * 0.2f + Mathf.Sin(humPhase) * 0.25f + spark) * env;
            data[i] = Mathf.Clamp(sample * 0.7f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_ThunderCharge", data);
    }

    private static AudioClip CreateThunderBeamLoop()
    {
        const float duration = 1.5f;
        const float fadeSec = 0.06f;
        int loopCount = Mathf.CeilToInt(SampleRate * duration);
        int fadeCount = Mathf.CeilToInt(SampleRate * fadeSec);
        float[] raw = new float[loopCount + fadeCount];
        System.Random rng = new System.Random(102);

        float lp = 0f;
        float crackle = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float sec = i / (float)SampleRate;
            float hum = Mathf.Sin(2f * Mathf.PI * 60f * sec) * 0.3f
                      + Mathf.Sin(2f * Mathf.PI * 120f * sec) * 0.2f
                      + Mathf.Sin(2f * Mathf.PI * 240f * sec) * 0.12f;

            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += (white - lp) * 0.25f;
            float hp = white - lp;

            if (rng.NextDouble() < 0.025)
                crackle = (float)(rng.NextDouble() * 2.0 - 1.0);
            crackle *= 0.92f;

            float mod = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 18f * sec);
            raw[i] = Mathf.Clamp((hum + hp * 0.35f * mod + crackle * 0.5f) * 0.65f, -0.95f, 0.95f);
        }

        return BuildSeamlessLoop("SFX_ThunderBeamLoop", raw, loopCount, fadeCount);
    }

    private static AudioClip CreateThunderDeath()
    {
        const float duration = 0.85f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(103);
        float phase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(820f, 55f, Mathf.Pow(t, 0.6f));
            phase += 2f * Mathf.PI * freq / SampleRate;

            float burst = (t < 0.25f ? 1f - t / 0.25f : 0f) * (float)(rng.NextDouble() * 2.0 - 1.0) * 0.65f;
            float crackle = rng.NextDouble() < 0.02 * (1f - t) ? (float)(rng.NextDouble() * 2.0 - 1.0) * 0.6f : 0f;
            float env = FadeEnvelope(i, count, 0.005f, 0.2f) * (1f - t * 0.75f);
            float sample = (Mathf.Sin(phase) * 0.45f + Mathf.Sign(Mathf.Sin(phase * 1.5f)) * 0.15f + burst + crackle) * env;
            data[i] = Mathf.Clamp(sample * 0.75f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_ThunderDeath", data);
    }

    // --- Teleport Robot ---

    private static AudioClip CreateTeleportWarp()
    {
        const float duration = 0.42f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(201);
        float phase = 0f;
        float subPhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float step = Mathf.Floor(t * 14f) / 14f;
            float freq = t < 0.55f
                ? Mathf.Lerp(320f, 1900f, step)
                : Mathf.Lerp(1400f, 180f, (t - 0.55f) / 0.45f);

            phase += 2f * Mathf.PI * freq / SampleRate;
            float subFreq = Mathf.Lerp(160f, 48f, t);
            subPhase += 2f * Mathf.PI * subFreq / SampleRate;

            float glitch = Mathf.Sin(phase) * 0.45f + Mathf.Sign(Mathf.Sin(phase * 0.5f)) * 0.12f;
            float sub = (t > 0.45f ? Mathf.Exp(-(t - 0.45f) * 8f) : 0f) * Mathf.Sin(subPhase) * 0.6f;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.18f * (1f - Mathf.Abs(t - 0.5f) * 2f);

            float env = FadeEnvelope(i, count, 0.015f, 0.08f);
            data[i] = Mathf.Clamp((glitch + sub + noise) * env * 0.75f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_TeleportWarp", data);
    }

    private static AudioClip CreateTeleportAttack()
    {
        const float duration = 0.28f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(202);
        float phase = 0f;
        float lp = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(1100f, 220f, Mathf.Pow(t, 0.55f));
            phase += 2f * Mathf.PI * freq / SampleRate;

            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += (white - lp) * Mathf.Lerp(0.45f, 0.08f, t);
            float slash = (white - lp) * 0.6f + Mathf.Sin(phase + Mathf.Sin(phase * 2.7f) * 1.8f) * 0.35f;

            float env = Mathf.Exp(-t * 6.5f) * FadeEnvelope(i, count, 0.004f, 0.04f);
            data[i] = Mathf.Clamp(slash * env * 0.85f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_TeleportAttack", data);
    }

    private static AudioClip CreateTeleportRecovery()
    {
        const float duration = 0.4f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(203);
        float phase = 0f;
        float lp = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(420f, 130f, t);
            phase += 2f * Mathf.PI * freq / SampleRate;

            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += (white - lp) * 0.18f;
            float hiss = (white - lp) * 0.35f;

            float env = FadeEnvelope(i, count, 0.02f, 0.12f) * (1f - t * 0.65f);
            data[i] = Mathf.Clamp((Mathf.Sin(phase) * 0.35f + hiss) * env * 0.6f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_TeleportRecovery", data);
    }

    private static AudioClip CreateRobotDeath()
    {
        const float duration = 0.65f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(204);
        float phase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float stutter = Mathf.Sin(2f * Mathf.PI * 22f * t) > 0f ? 1f : 0.35f;
            float freq = Mathf.Lerp(640f, 65f, Mathf.Pow(t, 0.7f));
            phase += 2f * Mathf.PI * freq / SampleRate;

            float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.35f * Mathf.Exp(-t * 5f);
            float env = FadeEnvelope(i, count, 0.008f, 0.18f) * (1f - t * 0.7f);
            data[i] = Mathf.Clamp((Mathf.Sin(phase) * 0.5f * stutter + noise) * env * 0.75f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_RobotDeath", data);
    }

    // --- Energy Soldier ---

    private static AudioClip CreateEnergySoldierShot()
    {
        const float duration = 0.24f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(401);
        float phase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(1350f, 240f, Mathf.Pow(t, 0.35f));
            phase += 2f * Mathf.PI * freq / SampleRate;

            float snap = t < 0.08f ? (float)(rng.NextDouble() * 2.0 - 1.0) * (1f - t / 0.08f) * 0.45f : 0f;
            float env = Mathf.Exp(-t * 9f) * FadeEnvelope(i, count, 0.003f, 0.04f);
            float tone = Mathf.Sin(phase) * 0.65f + Mathf.Sin(phase * 2.5f) * 0.2f;
            data[i] = Mathf.Clamp((tone + snap) * env * 0.8f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_EnergySoldierShot", data);
    }

    private static AudioClip CreateEnergyShieldActivate()
    {
        const float duration = 0.55f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        float basePhase = 0f;
        float glassPhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float baseFreq = Mathf.Lerp(180f, 520f, Mathf.SmoothStep(0f, 1f, t));
            float glassFreq = Mathf.Lerp(620f, 1480f, t);
            basePhase += 2f * Mathf.PI * baseFreq / SampleRate;
            glassPhase += 2f * Mathf.PI * glassFreq / SampleRate;

            float env = FadeEnvelope(i, count, 0.03f, 0.16f);
            float sample = Mathf.Sin(basePhase) * 0.5f
                         + Mathf.Sin(basePhase * 2f) * 0.22f
                         + Mathf.Sin(glassPhase) * 0.2f * (0.4f + 0.6f * t);
            data[i] = Mathf.Clamp(sample * env * 0.7f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_EnergyShieldActivate", data);
    }

    private static AudioClip CreateEnergyShieldHit()
    {
        const float duration = 0.26f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        float phase = 0f;
        float modPhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(1650f, 920f, t);
            phase += 2f * Mathf.PI * freq / SampleRate;
            modPhase += 2f * Mathf.PI * (freq * 1.414f) / SampleRate;

            float ring = Mathf.Sin(phase + Mathf.Sin(modPhase) * 1.6f * (1f - t));
            float env = Mathf.Exp(-t * 10f) * FadeEnvelope(i, count, 0.002f, 0.04f);
            data[i] = Mathf.Clamp(ring * env * 0.8f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_EnergyShieldHit", data);
    }

    private static AudioClip CreateEnergySoldierDeath()
    {
        const float duration = 0.55f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random(402);
        float phase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(520f, 80f, Mathf.Pow(t, 0.65f));
            phase += 2f * Mathf.PI * freq / SampleRate;

            float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.3f * Mathf.Exp(-t * 6f);
            float env = FadeEnvelope(i, count, 0.008f, 0.15f) * (1f - t * 0.65f);
            data[i] = Mathf.Clamp((Mathf.Sin(phase) * 0.55f + noise) * env * 0.75f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_EnergySoldierDeath", data);
    }

    // --- OMEGA Core (Boss) ---

    private static AudioClip CreateOmegaProjectile()
    {
        const float duration = 0.35f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        float phase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(360f, 62f, Mathf.Pow(t, 0.45f));
            phase += 2f * Mathf.PI * freq / SampleRate;

            float env = Mathf.Exp(-t * 6f) * FadeEnvelope(i, count, 0.005f, 0.05f);
            float sample = Mathf.Sin(phase) * 0.75f + Mathf.Sin(phase * 2f) * 0.25f;
            data[i] = Mathf.Clamp(sample * env * 0.85f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_OmegaProjectile", data);
    }

    private static AudioClip CreateOmegaBeamCharge()
    {
        const float duration = 0.8f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        float lowPhase = 0f;
        float highPhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            lowPhase += 2f * Mathf.PI * Mathf.Lerp(65f, 160f, t) / SampleRate;
            highPhase += 2f * Mathf.PI * Mathf.Lerp(220f, 1450f, t * t) / SampleRate;

            float env = FadeEnvelope(i, count, 0.03f, 0.03f) * (0.25f + 0.75f * t);
            float sample = Mathf.Sin(lowPhase) * 0.55f + Mathf.Sin(highPhase) * 0.4f + Mathf.Sin(highPhase * 1.5f) * 0.15f;
            data[i] = Mathf.Clamp(sample * env * 0.75f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_OmegaBeamCharge", data);
    }

    private static AudioClip CreateOmegaBeamLoop()
    {
        const float duration = 1.6f;
        const float fadeSec = 0.08f;
        int loopCount = Mathf.CeilToInt(SampleRate * duration);
        int fadeCount = Mathf.CeilToInt(SampleRate * fadeSec);
        float[] raw = new float[loopCount + fadeCount];
        System.Random rng = new System.Random(301);
        float lp = 0f;

        for (int i = 0; i < raw.Length; i++)
        {
            float sec = i / (float)SampleRate;
            float bass = Mathf.Sin(2f * Mathf.PI * 55f * sec) * 0.45f
                       + Mathf.Sin(2f * Mathf.PI * 110f * sec) * 0.25f
                       + Mathf.Sin(2f * Mathf.PI * 165f * sec) * 0.12f;

            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += (white - lp) * 0.2f;
            float sizzle = (white - lp) * 0.28f;
            float pulse = 0.85f + 0.15f * Mathf.Sin(2f * Mathf.PI * 10f * sec);

            raw[i] = Mathf.Clamp((bass + sizzle) * pulse * 0.75f, -0.95f, 0.95f);
        }

        return BuildSeamlessLoop("SFX_OmegaBeamLoop", raw, loopCount, fadeCount);
    }

    private static AudioClip CreateOmegaSummon()
    {
        const float duration = 0.9f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        float pulsePhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float sec = i / (float)SampleRate;
            float t = i / (float)count;

            // 兩段警戒提示音 + 傳送脈衝
            float chime = 0f;
            if (sec < 0.18f)
                chime = Mathf.Sin(2f * Mathf.PI * 660f * sec) * Mathf.Exp(-sec * 10f);
            else if (sec >= 0.22f && sec < 0.45f)
                chime = Mathf.Sin(2f * Mathf.PI * 880f * (sec - 0.22f)) * Mathf.Exp(-(sec - 0.22f) * 9f);

            pulsePhase += 2f * Mathf.PI * Mathf.Lerp(110f, 340f, t) / SampleRate;
            float portal = Mathf.Sin(pulsePhase) * Mathf.Sin(Mathf.PI * t) * 0.45f;

            float env = FadeEnvelope(i, count, 0.01f, 0.1f);
            data[i] = Mathf.Clamp((chime * 0.55f + portal) * env * 0.8f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_OmegaSummon", data);
    }

    private static AudioClip CreateOmegaDeath()
    {
        const float duration = 2.6f;
        int count = Mathf.CeilToInt(SampleRate * duration);
        float[] data = new float[count];
        float downPhase = 0f;

        for (int i = 0; i < count; i++)
        {
            float sec = i / (float)SampleRate;
            float t = i / (float)count;

            // 前 1.1 秒過載降頻，之後轉為穩定淨化和弦
            float overload = 0f;
            if (sec < 1.2f)
            {
                float lt = sec / 1.2f;
                downPhase += 2f * Mathf.PI * Mathf.Lerp(520f, 45f, lt * lt) / SampleRate;
                overload = Mathf.Sin(downPhase) * (1f - lt) * 0.55f;
            }

            float chord = 0f;
            if (sec > 0.7f)
            {
                float ct = (sec - 0.7f) / (duration - 0.7f);
                float cEnv = Mathf.Sin(Mathf.Min(1f, ct * 3f) * Mathf.PI * 0.5f) * (1f - ct);
                chord = (Mathf.Sin(2f * Mathf.PI * 261.63f * sec) * 0.35f
                       + Mathf.Sin(2f * Mathf.PI * 392.00f * sec) * 0.28f
                       + Mathf.Sin(2f * Mathf.PI * 523.25f * sec) * 0.22f
                       + Mathf.Sin(2f * Mathf.PI * 659.25f * sec) * 0.15f) * cEnv;
            }

            float env = FadeEnvelope(i, count, 0.02f, 0.25f);
            data[i] = Mathf.Clamp((overload + chord) * env * 0.8f, -0.95f, 0.95f);
        }

        return BuildClip("SFX_OmegaDeath", data);
    }

    // --- Helpers ---

    private static float FadeEnvelope(int index, int total, float fadeInSec, float fadeOutSec)
    {
        int fadeInSamples = Mathf.Max(1, Mathf.CeilToInt(SampleRate * fadeInSec));
        int fadeOutSamples = Mathf.Max(1, Mathf.CeilToInt(SampleRate * fadeOutSec));

        float gain = 1f;
        if (index < fadeInSamples)
            gain *= index / (float)fadeInSamples;
        if (index > total - fadeOutSamples)
            gain *= Mathf.Max(0f, (total - index) / (float)fadeOutSamples);

        return gain;
    }

    private static AudioClip BuildSeamlessLoop(string name, float[] raw, int loopCount, int fadeCount)
    {
        float[] result = new float[loopCount];
        System.Array.Copy(raw, result, loopCount);

        for (int i = 0; i < fadeCount; i++)
        {
            float alpha = i / (float)fadeCount;
            result[i] = result[i] * alpha + raw[loopCount + i] * (1f - alpha);
        }

        return BuildClip(name, result);
    }

    private static AudioClip BuildClip(string name, float[] samples)
    {
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}