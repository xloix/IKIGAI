using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UserFunctionality : MonoBehaviour {
    public static UserFunctionality instance;
    void Awake() {
        if (instance == null) instance = this;
    } 
    User curUser;
    Department curDept;

    [Header("UI References")]
    [SerializeField] private Text nameText;
    [SerializeField] private Text subText;
    [SerializeField] private Transform domContent, actContent;
    [Header("Object References")]
    [SerializeField] private GameObject domainBut;
    [SerializeField] private GameObject activityBut;

    public Domain curDomain {get; private set;}
    
    async Task Start() {
        // get user data
        curUser = await DatabaseManager.GetUserData();
        nameText.text = (curUser.gender == Gender.Male ? "Mr. " : (curUser.gender == Gender.Female ? "Ms. " : "Inst. ")) + curUser.username;

        curDept = await DatabaseManager.GetDepartment(curUser.deptid);
        subText.text = curDept.name + " - " + curUser.role.ToString();

        //initialize domains within department
        foreach (Domain d in curDept.domains) {
            DomainButton db = Instantiate(domainBut, domContent).GetComponent<DomainButton>();
            db.domn = d;
            db.domText.text = d.name;
            // set the texts and functions here
        }

        //list all activities that's authored by user
        LoadActivities();
    }

    void LoadActivities() {
        curDomain = curDept.domains[0];
        foreach (Activity a in curDomain.activities) {
            Instantiate(activityBut, actContent);
            // set the texts here
        }
    }

    public void SelectDomain (Domain d) {
        curDomain = d;
    }
}
