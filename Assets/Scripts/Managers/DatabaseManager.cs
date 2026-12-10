using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DatabaseManager : MonoBehaviour {
    public static DatabaseManager instance;
    void Awake() {
        if (instance != null & instance != this) Destroy(this.gameObject);
        if (instance == null) instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
    public static FirebaseAuth auth {get; private set;}
    private static DatabaseReference dbReference;
    void Start() {
        auth = FirebaseAuth.DefaultInstance;
        FirebaseDatabase db = FirebaseDatabase.GetInstance(
            FirebaseApp.DefaultInstance,
            "https://ikigai-e33d1-default-rtdb.asia-southeast1.firebasedatabase.app/"
        );
        dbReference = db.RootReference;

        FirebaseUser curUser = auth.CurrentUser;
        if (curUser == null) {
            SceneManager.LoadScene(0);
        }
    }

    // ==================== USER CREATION =====================

    public static async Task<bool> CreateUser(string em, string un, string pw, string rp) {
        // check for existing users first (emails, usernames)
        // double check for password integrity
        try {
            string lem = UsernameToEmail(un);
            AuthResult result = await auth.CreateUserWithEmailAndPasswordAsync(lem,pw);

            FirebaseUser user = result.User;
            User newUser = new User (un,em);
            string json = JsonUtility.ToJson(newUser);

            await dbReference.Child("users").Child(user.UserId).SetRawJsonValueAsync(json);
            Debug.Log("user has been created!");
            return true;
        } catch (Exception e) {
            Debug.LogError(e.Message);
            return false;
        }
    }

    // ================= USER LOGIN =============================
    public static async Task<bool> LoginUser (string un, string pw) {
        try {
            string lem = UsernameToEmail(un);

            await auth.SignInWithEmailAndPasswordAsync(lem, pw);
            Debug.Log("signed in successfully!");
            return true;
        } catch (Exception e) {
            Debug.LogError(e.Message);
            return false;
        }
    }

    private static string UsernameToEmail (string username) {
        return username.Trim() + "@sweetbook.ikigai.com";
    }

    // =========================== SIGN OUT =================================
    public static void SignOut() {
        auth.SignOut();
    }

    // ================ GET DATA ===============================
    public static async Task<User> GetUserData () {
        try {
            FirebaseUser user = auth.CurrentUser;
            if (user == null) {
                Debug.LogError("User is not logged in");
                return null;
            }

            DataSnapshot snapshot = await dbReference.Child("users").Child(user.UserId).GetValueAsync();

            if (snapshot.Exists) {
                User userData = JsonUtility.FromJson<User>(snapshot.GetRawJsonValue());

                Debug.Log("data has been got!");
                return userData;
            }
            return null;
        } catch (Exception e) {
            Debug.LogError(e.Message);
            return null;
        }
    }
    public static async Task<Department> GetDepartment (string did) {
        try {
            FirebaseUser user = auth.CurrentUser;
            if (user == null) {
                Debug.LogError("User is not logged in");
                return null;
            }
            Query que = dbReference.Child("departments").Child(did);

            DataSnapshot snapshot = await que.GetValueAsync();

            if (snapshot.Exists) {
                Department tempS = JsonUtility.FromJson<Department>(snapshot.GetRawJsonValue());

                List<Domain> tempD = new List<Domain>();
                DataSnapshot domS = snapshot.Child("domains");

                foreach (DataSnapshot child in domS.Children) {
                    Domain tD = JsonUtility.FromJson<Domain>(child.GetRawJsonValue());

                    List<Activity> tempA = new List<Activity>();
                    DataSnapshot actS = child.Child("activities");

                    foreach (DataSnapshot chil in actS.Children) {
                        Activity tA = JsonUtility.FromJson<Activity>(chil.GetRawJsonValue());
                        
                        List<Question> tempQ = new List<Question>();
                        DataSnapshot queS = chil.Child("choices");
                        foreach (DataSnapshot chi in queS.Children) {
                            Question tQ = JsonUtility.FromJson<Question>(chi.GetRawJsonValue());
                            tempQ.Add(tQ);
                        }
                        tA.questions = tempQ.ToArray();
                        tempA.Add(tA);
                    }
                    tD.activities = tempA.ToArray();
                    tempD.Add(tD);
                }

                tempS.domains = tempD.ToArray();
                return tempS;
            }
            return null;
        } catch (Exception e) {
            Debug.LogError(e.Message);
            return null;
        }
    }

    // ============================= SET DATA ======================================
    
    

    // ============================ MISC FUNCTIONS ====================================
        public static Sprite ConvertToSprite (byte[] imageBytes) {
        if (imageBytes == null || imageBytes.Length == 0)
            return null;
        
        Texture2D texture = new Texture2D(2,2);
        if (!texture.LoadImage(imageBytes))
            return null;
        
        return (Sprite.Create(texture, new Rect(0,0,texture.width, texture.height), new Vector2(0.5f, 0.5f)));
        }
}
