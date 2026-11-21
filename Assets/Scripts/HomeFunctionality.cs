using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeFunctionality : MonoBehaviour
{
    public void GoToScene (int ind) {
        SceneManager.LoadScene(ind);
    }
    public void SignOut() {
        //will issue a popup beforehand,,, in the future
        DatabaseManager.SignOut();
        SceneManager.LoadScene(1);
    }
}
