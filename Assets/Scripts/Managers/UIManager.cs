using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour {

    [SerializeField] private AudioClip click;

    public void MakeSound() {
        AudioManager.instance.PlaySoundClip(click, AudioManager.instance.transform, 1f);
    }
    public void GoToScene (int ind) {
        SceneManager.LoadScene(ind);
        Time.timeScale = 1;
    }
}
