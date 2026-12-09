using UnityEngine;
using UnityEngine.Audio;

public class MixerManager : MonoBehaviour {
    [SerializeField] private AudioMixer mixer;
    public void SetMasterVolume (float level) {
        mixer.SetFloat("masterVol", level);
    }
    public void SetMusicVolume (float level) {
        mixer.SetFloat("musicVol", level);
    }
    public void SetSFXVolume (float level) {
        mixer.SetFloat("sfxVol", level);
    }
    public void ToggleSlider (GameObject obj) {
        obj.SetActive(!obj.activeSelf);
    }
}