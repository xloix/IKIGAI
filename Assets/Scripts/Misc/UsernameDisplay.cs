using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UsernameDisplay : MonoBehaviour {
    TMP_Text nameText;
    async Task Start() {
        nameText = GetComponent<TMP_Text>();
        User curU = await DatabaseManager.GetUserData();
        nameText.text = "Ms. " + curU.username;
    }
}
