using System.Collections;
using UnityEngine;

public class DayNightController : MonoBehaviour
{
    [Header("Music during Day/Night")]
    [SerializeField] MusicManager musicManager;

    [Header("Lighting")]
    [SerializeField] private Light sun;
    [SerializeField] private Light moon;
    [SerializeField] private float dayDuration;
    [SerializeField] private float nightDuration;
    [SerializeField] private float sunIntensity = 1f;
    [SerializeField] private float moonIntensity = 0.5f;

    [Header("Sunset/Sunrise Colors")]
    [SerializeField] private Color daySunColor = Color.white;
    [SerializeField] private Color nightMoonColor = Color.black;
    [SerializeField] private Color horizonSunColor = new Color(1f, 0.45f, 0.1f, 1f);

    [Header("Environment lighting")]
    [SerializeField] private float dayAmbientIntensity;
    [SerializeField] private float nightAmbientIntensity;

    [Header("Rays")]
    [SerializeField] private float dayIntensity;
    [SerializeField] private float nightIntensity;

    [Header("Fog color")]
    [SerializeField] private Color dayColor;
    [SerializeField] private Color nightColor;

    [Header("Skyboxes")]
    [SerializeField] private Material skyboxBlenderMat;
    [SerializeField] private Cubemap[] daySkybox;
    [SerializeField] private Cubemap[] sunriseSkybox;
    [SerializeField] private Cubemap[] sunsetSkybox;
    [SerializeField] private Cubemap[] nightSkybox;
    
    private float timeTimer;
    private string currentPhase = "";
    private Coroutine skyboxCoroutine;
    float currentTime;

    void Start()
    {
        float startRatio = (10f + 90f) / 360f;
        timeTimer = (dayDuration + nightDuration) * startRatio;

        if (musicManager != null)
        {
            musicManager.PlayMusicPlayList(musicManager.daySongs);
        }

        RenderSettings.skybox = skyboxBlenderMat;
    }
    void Update()
    {
        // Czas
        timeTimer += Time.deltaTime;
        currentTime = timeTimer % (dayDuration + nightDuration);

        // Cykl zmiany dnia i nocy (od 0.0 do 1.0)
        float ratio = currentTime / (dayDuration + nightDuration);

        // Kąt obrotu słońca i księżyca
        float sunAngle = (ratio * 360) - 90;
        sun.transform.rotation = Quaternion.Euler(sunAngle, 0, 0);
        moon.transform.rotation = Quaternion.Euler(sunAngle + 180, 0, 0);

        // Obliczamy, jak bardzo słońce świeci w dół (1 = południe, 0 = horyzont, -1 = północ)
        float dotProduct = Vector3.Dot(sun.transform.forward, Vector3.down);

        // Przeliczamy kąt słońca (-1 do 1) na zakres 0 do 1
        float sunHeight = (dotProduct * 0.5f) + 0.5f;

        //Bierzemy tylko wartości dodatnie (0-1), ucinamy noc (wartości ujemne) do zera
        float dayStrength = Mathf.Clamp01(dotProduct);
        Color targetColor = Color.Lerp(horizonSunColor, daySunColor, sunHeight);
        sun.color = Color.Lerp(nightMoonColor, targetColor, dayStrength);

        // --- 2. LOGIKA ZMIANY SKYBOXA (Skalibrowana) ---

        // 1. Faza: NOC (Start cyklu, od -90 do -20 stopni)
        if (sunAngle < -10 && currentPhase != "Night")
        {
            currentPhase = "Night";
            ChangeSkybox(nightSkybox);
        }
        // 2. Faza: WSCHÓD (Od -20 do 10 stopni)
        else if (sunAngle >= -10 && sunAngle < 10 && currentPhase != "Sunrise")
        {
            currentPhase = "Sunrise";
            musicManager.PlayMusicPlayList(musicManager.daySongs);
            ChangeSkybox(sunriseSkybox);
        }
        // 3. Faza: DZIEŃ (Od 10 do 170 stopni - słońce wysoko)
        else if (sunAngle >= 10 && sunAngle < 170 && currentPhase != "Day")
        {
            currentPhase = "Day";
            ChangeSkybox(daySkybox);
        }
        // 4. Faza: ZACHÓD (Od 170 do 200 stopni)
        else if (sunAngle >= 170 && sunAngle < 190 && currentPhase != "Sunset")
        {
            currentPhase = "Sunset";
            musicManager.PlayMusicPlayList(musicManager.nightSongs);
            ChangeSkybox(sunsetSkybox);
        }
        // 5. Faza: NOC (Koniec cyklu, powyżej 200 stopni)
        else if (sunAngle >= 190 && currentPhase != "Night")
        {
            currentPhase = "Night";
            ChangeSkybox(nightSkybox);
        }

        // Intensywnosc księżyca
        float moonDot = Vector3.Dot(moon.transform.forward, Vector3.down);
        float moonStrength = Mathf.Clamp01(moonDot);

        // Zmiana jasności otoczenia
        sun.intensity = sunIntensity * dayStrength;
        moon.intensity = moonIntensity * moonStrength;

        RenderSettings.ambientIntensity = Mathf.Lerp(nightAmbientIntensity, dayAmbientIntensity, sunHeight);
        RenderSettings.reflectionIntensity = Mathf.Lerp(nightIntensity, dayIntensity, dayStrength);
        RenderSettings.fogColor = Color.Lerp(nightColor, dayColor, dayStrength);
    }
    
    IEnumerator BlendSkybox (Cubemap targetTexture)
    {
        Cubemap current = (Cubemap)skyboxBlenderMat.GetTexture("_TexB");
        if (current == null) current = targetTexture;

        skyboxBlenderMat.SetTexture("_TexA", current);
        skyboxBlenderMat.SetTexture("_TexB", targetTexture);

        float blendTimer = 0f;
        float blendingDuration = 7.5f;

        while (blendTimer < blendingDuration)
        {
            blendTimer += Time.deltaTime;
            float progress = blendTimer / blendingDuration;

            skyboxBlenderMat.SetFloat("_Blend",progress);
            yield return null;
        }
        skyboxBlenderMat.SetFloat("_Blend", 1.0f);
    }

    void ChangeSkybox(Cubemap[] skyboxes)
    {
        if (skyboxes.Length == 0) return;

        int randomIndex = Random.Range(0, skyboxes.Length);
        Cubemap target = skyboxes[randomIndex];

        if (skyboxCoroutine != null) StopCoroutine(skyboxCoroutine);
        skyboxCoroutine = StartCoroutine(BlendSkybox(target));
    }
}