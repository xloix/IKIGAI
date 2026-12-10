using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour {
    public void GoToScene (int ind) {
        SceneManager.LoadScene(ind);
        Time.timeScale = 1;
    }
}
