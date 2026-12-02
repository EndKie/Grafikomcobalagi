using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsAudioController : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    private const string MusicKey = "MusicVolume";
    private const string SFXKey = "SFXVolume";

    void Start()
    {
        float music = PlayerPrefs.GetFloat(MusicKey, 0.7f);
        float sfx = PlayerPrefs.GetFloat(SFXKey, 0.7f);

        musicSlider.minValue = 0f;
        musicSlider.maxValue = 1f;
        sfxSlider.minValue = 0f;
        sfxSlider.maxValue = 1f;

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        ApplyMusic(music);
        ApplySFX(sfx);

        musicSlider.onValueChanged.AddListener(ApplyMusic);
        sfxSlider.onValueChanged.AddListener(ApplySFX);
    }

    void ApplyMusic(float value)
    {
        audioMixer.SetFloat("MusicVolume",
            value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f);
    }

    void ApplySFX(float value)
    {
        float db = value <= 0.0001f
            ? -80f
            : Mathf.Log10(value) * 20f;

        bool berhasil = audioMixer.SetFloat("SFXVolume", db);

        Debug.Log($"SFX Slider: {value} | DB: {db} | Berhasil: {berhasil}");
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat(MusicKey, musicSlider.value);
        PlayerPrefs.SetFloat(SFXKey, sfxSlider.value);
        PlayerPrefs.Save();

        Debug.Log("Pengaturan audio berhasil disimpan!");
    }

        public void CancelSettings()
    {
        float music = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 0.7f);

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        ApplyMusic(music);
        ApplySFX(sfx);
    }
}
