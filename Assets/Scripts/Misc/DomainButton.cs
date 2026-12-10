using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DomainButton : MonoBehaviour {

    public Domain domn;
    public Text domText;
    Button butt;
    void Start() {
        butt = GetComponent<Button>();
        domText = GetComponentInChildren<Text>();
    }

    void Update() {
        if (domn == UserFunctionality.instance.curDomain) {
            butt.image.color = EventSystem.current.currentSelectedGameObject ? butt.colors.selectedColor : butt.colors.normalColor;
        }
    }
}