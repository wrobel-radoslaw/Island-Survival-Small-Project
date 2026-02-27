using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public AudioMixer mixerAudio;
    public Slider MasterVolume;
    public Slider MusicVolume;
    public Slider SFXVolume;
    public Slider Sensitivity;

    void Start()
    {
        MasterVolume.value = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        MusicVolume.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        SFXVolume.value = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
        Sensitivity.value = PlayerPrefs.GetFloat("Sensitivity", 1.55f);

        Invoke("ApplySensitivityOnStart", 0.5f);
    }

    void ApplySensitivityOnStart()
    {
        SetSensitivity(Sensitivity.value);
    }

    public void SetMasterVolume(float volume)
    {
        mixerAudio.SetFloat("Master", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        mixerAudio.SetFloat("Music", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        mixerAudio.SetFloat("SFX", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void SetSensitivity(float sensitivity)
    {
        PlayerPrefs.SetFloat("Sensitivity", sensitivity);

        GameObject playerObj = GameObject.Find("PlayerCapsule");
        if(playerObj != null)
        {
            playerObj.GetComponent<StarterAssets.FirstPersonController>().RotationSpeed = sensitivity;
        }
    }
}