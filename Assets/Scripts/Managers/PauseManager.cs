using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour {
    [SerializeField] private InputActionReference pause;
    [SerializeField] private GameObject menu;

    void Update() {
        if (pause.action.triggered)
            TogglePause();
    }
    bool paused = false;
    public void TogglePause() {
        paused = !paused;
        Time.timeScale = paused ? 0 : 1;
        menu.SetActive(paused);
    }
}
