using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Dropdown graphicsDropdown;
    public TMP_Dropdown resolutionDropdown;
    public Slider volumeSlider;

    private Resolution[] resolutions;

    void OnEnable()
    {
        InitializeVolume();
        InitializeGraphics();
        InitializeResolution();
    }

    private void InitializeVolume()
    {
        // Set slider value from SoundManager
        if (volumeSlider != null)
        {
            volumeSlider.value = SoundManager.MasterVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    private void InitializeGraphics()
    {
        if (graphicsDropdown == null) return;

        // Populate graphics dropdown with Quality Settings names
        graphicsDropdown.ClearOptions();
        List<string> options = new List<string>(QualitySettings.names);
        graphicsDropdown.AddOptions(options);

        // Set current value
        int savedQuality = PlayerPrefs.GetInt("GraphicsQuality", QualitySettings.GetQualityLevel());
        graphicsDropdown.value = savedQuality;
        graphicsDropdown.RefreshShownValue();

        graphicsDropdown.onValueChanged.AddListener(SetGraphics);
    }

    private void InitializeResolution()
    {
        if (resolutionDropdown == null) return;

        // Get unique resolutions (ignoring refresh rate duplicates)
        resolutions = Screen.resolutions.Select(r => new Resolution { width = r.width, height = r.height }).Distinct().ToArray();

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        int savedWidth = PlayerPrefs.GetInt("ResolutionWidth", Screen.width);
        int savedHeight = PlayerPrefs.GetInt("ResolutionHeight", Screen.height);

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == savedWidth && resolutions[i].height == savedHeight)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.AddListener(SetResolution);
    }

    public void SetVolume(float volume)
    {
        SoundManager.SetMasterVolume(volume);
    }

    public void SetGraphics(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("GraphicsQuality", qualityIndex);
        PlayerPrefs.Save();
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionWidth", resolution.width);
        PlayerPrefs.SetInt("ResolutionHeight", resolution.height);
        PlayerPrefs.Save();
    }

}
