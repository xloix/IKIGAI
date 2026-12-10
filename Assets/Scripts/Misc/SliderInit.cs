using UnityEngine;
using UnityEngine.UI;

public class SliderInit : MonoBehaviour {
    [SerializeField] private string savedVal = "masterVol";
    void Start() {
        GetComponent<Slider>().value = PlayerPrefs.GetFloat(savedVal);
    }
}
