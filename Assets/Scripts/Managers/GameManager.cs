using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour {
    public static GameManager instance;
    void Awake() {
        if (instance == null) instance = this;
    }
    public Activity curActivity {get; private set;}

    public void SetActivity (Activity a) {
        curActivity = a;
    }
}
