using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SciFiLightingController : MonoBehaviour
{
    [Header("Lights To Control")]
    [Tooltip("警戒時需要變色的主要燈光（例如走廊 Spot Light、Security Light）")]
    public Light[] accentLights;

    [Tooltip("平時微幅呼吸脈動、警戒時加快閃爍的燈光（例如核心室／反應爐燈光）")]
    public Light[] pulsingLights;

    [Header("Alert Palette")]
    public Color alertLightColor = new Color(1f, 0.18f, 0.12f);
    public Color alertFogColor = new Color(0.14f, 0.025f, 0.025f);

    [Header("Transition & Pulse")]
    public float transitionSpeed = 2.5f;
    public float normalPulseSpeed = 1.8f;
    public float alertPulseSpeed = 5.0f;
    [Range(0f, 0.6f)] public float normalPulseAmplitude = 0.12f;
    [Range(0f, 0.8f)] public float alertPulseAmplitude = 0.35f;

    [Header("State & Demo Toggle")]
    public bool isAlertMode = false;
    public bool enableDebugToggleKey = true;

#if ENABLE_INPUT_SYSTEM
    public Key debugToggleKey = Key.L;
#else
    public KeyCode debugToggleKey = KeyCode.L;
#endif

    private Color[] accentBaseColors;
    private Color[] pulsingBaseColors;
    private float[] pulsingBaseIntensities;
    private Color normalFogColor;
    private float alertBlend = 0f;

    private void Start()
    {
        normalFogColor = RenderSettings.fogColor;

        if (accentLights != null)
        {
            accentBaseColors = new Color[accentLights.Length];
            for (int i = 0; i < accentLights.Length; i++)
            {
                if (accentLights[i] != null)
                    accentBaseColors[i] = accentLights[i].color;
            }
        }

        if (pulsingLights != null)
        {
            pulsingBaseColors = new Color[pulsingLights.Length];
            pulsingBaseIntensities = new float[pulsingLights.Length];
            for (int i = 0; i < pulsingLights.Length; i++)
            {
                if (pulsingLights[i] != null)
                {
                    pulsingBaseColors[i] = pulsingLights[i].color;
                    pulsingBaseIntensities[i] = pulsingLights[i].intensity;
                }
            }
        }
    }

    private void Update()
    {
        if (enableDebugToggleKey && IsToggleKeyPressed())
        {
            isAlertMode = !isAlertMode;
        }

        float targetBlend = isAlertMode ? 1f : 0f;
        alertBlend = Mathf.MoveTowards(alertBlend, targetBlend, Time.deltaTime * transitionSpeed);

        // 平滑切換 Fog 顏色
        RenderSettings.fogColor = Color.Lerp(normalFogColor, alertFogColor, alertBlend);

        // 平滑切換一般場景燈光顏色
        if (accentLights != null && accentBaseColors != null)
        {
            for (int i = 0; i < accentLights.Length; i++)
            {
                if (accentLights[i] != null)
                    accentLights[i].color = Color.Lerp(accentBaseColors[i], alertLightColor, alertBlend);
            }
        }

        // 脈動燈光（顏色過渡 + 強度正弦波）
        if (pulsingLights != null && pulsingBaseIntensities != null)
        {
            float speed = Mathf.Lerp(normalPulseSpeed, alertPulseSpeed, alertBlend);
            float amp = Mathf.Lerp(normalPulseAmplitude, alertPulseAmplitude, alertBlend);
            float wave = 1f + Mathf.Sin(Time.time * speed) * amp;

            for (int i = 0; i < pulsingLights.Length; i++)
            {
                if (pulsingLights[i] != null)
                {
                    pulsingLights[i].color = Color.Lerp(pulsingBaseColors[i], alertLightColor, alertBlend);
                    pulsingLights[i].intensity = pulsingBaseIntensities[i] * wave;
                }
            }
        }
    }

    private bool IsToggleKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current[debugToggleKey].wasPressedThisFrame;
#else
        return Input.GetKeyDown(debugToggleKey);
#endif
    }

    /// 供其他腳本（解謎、BossGate）呼叫切換警戒狀態
    public void SetAlertMode(bool active)
    {
        isAlertMode = active;
    }
}