using UnityEngine;

public class AudioManager : MonoBehaviour {
    public static AudioManager instance;
    void Awake () {
        if (instance != null && instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
    }
    [SerializeField] private AudioSource audioObject;
    public void PlaySoundClip (AudioClip clip, Transform parent, float volume) {
        AudioSource source = Instantiate(audioObject, parent);
        source.clip = clip;
        source.volume = volume;
        float clipLength = source.clip.length;
        source.Play();

        Destroy(source.gameObject, clipLength);
    }
    public void PlayRandomSoundClip (AudioClip[] clip, Transform parent, float volume) {
        int rand = Random.Range(0, clip.Length);
        
        AudioSource source = Instantiate(audioObject, parent);
        source.clip = clip[rand];
        source.volume = volume;
        float clipLength = source.clip.length;

        Destroy(source.gameObject, clipLength);
    }
    [SerializeField] private AudioClip[] musicClips; //5music
    AudioSource musicSource;
    void Start() {
        musicSource = GetComponent<AudioSource>();
        PlayMusic();
    }

    void Update() {
        if (!musicSource.isPlaying)
            PlayMusic();
    }
    int musicInd = -1;
    public void PlayMusic() {
        musicInd = musicInd == musicClips.Length-1 ? 0 : musicInd+1;
        
        AudioClip curMusic = musicClips[musicInd];
        musicSource.clip = curMusic;
        float clipLength = musicSource.clip.length;
        musicSource.Play();
    }
}
