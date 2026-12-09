using UnityEngine;
using UnityEngine.Audio;

public class MixerManager : MonoBehaviour {
    [SerializeField] private AudioMixer mixer;
    void Start() {
        mixer.SetFloat("masterVol", PlayerPrefs.GetFloat("masterVol"));
        mixer.SetFloat("musicVol", PlayerPrefs.GetFloat("musicVol"));
        mixer.SetFloat("sfxVol", PlayerPrefs.GetFloat("sfxVol"));
    }
    public void SetMasterVolume (float level) {
        mixer.SetFloat("masterVol", level);
        PlayerPrefs.SetFloat("masterVol", level);
    }
    public void SetMusicVolume (float level) {
        mixer.SetFloat("musicVol", level);
        PlayerPrefs.SetFloat("musicVol", level);
    }
    public void SetSFXVolume (float level) {
        mixer.SetFloat("sfxVol", level);
        PlayerPrefs.SetFloat("sfxVol", level);
    }
    public void ToggleSlider (GameObject obj) {
        obj.SetActive(!obj.activeSelf);
    }
}