using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Dropdown _resolutionDropdown;
    [SerializeField] private Toggle _fullscreenToggle;
    [SerializeField] private Slider _volumeSlider;

    private Resolution[] _resolutions;

    private void Start()
    {
        // 1. SETUP VOLUME
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        _volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        // 2. SETUP FULLSCREEN (TOGGLE)
        bool isFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        _fullscreenToggle.isOn = isFullscreen;
        SetFullscreen(isFullscreen);

        // 3. SETUP RESOLUSI
        SetupResolutions();

        // 4. DAFTARKAN LISTENER
        _volumeSlider.onValueChanged.AddListener(SetVolume);
        _resolutionDropdown.onValueChanged.AddListener(SetResolution);
        _fullscreenToggle.onValueChanged.AddListener(SetFullscreen); 
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        
        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
    }

    public void SetResolution(int index)
    {
        Resolution resolution = _resolutions[index];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    private void SetupResolutions()
    {
        _resolutions = Screen.resolutions;
        _resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < _resolutions.Length; i++)
        {
            string option = _resolutions[i].width + " x " + _resolutions[i].height;
            options.Add(option);

            if (_resolutions[i].width == Screen.currentResolution.width &&
                _resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        _resolutionDropdown.AddOptions(options);
        _resolutionDropdown.value = currentResolutionIndex;
        _resolutionDropdown.RefreshShownValue();
    }
}