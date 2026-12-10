using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DomainButton : MonoBehaviour {

    public Domain domn;
    public Text domText;
    Button butt;

    void OnEnable() {
        butt.onClick.AddListener(SelectThisDomain);
    }
    void OnDisable() {
        butt.onClick.RemoveListener(SelectThisDomain);
    }
    void Start() {
        butt = GetComponent<Button>();
        domText = GetComponentInChildren<Text>();
        domText.text = domn.name;
    }

    void SelectThisDomain () {
        UserFunctionality.instance.SelectDomain(domn);
    }

    void Update() {
        if (domn == UserFunctionality.instance.curDomain) {
            butt.image.color = EventSystem.current.currentSelectedGameObject ? butt.colors.selectedColor : butt.colors.normalColor;
        }
    }
}