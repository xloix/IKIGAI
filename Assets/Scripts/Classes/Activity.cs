public class Activity {
    public string name, description;
    public int numRounds;
    public Choice[] choices;
    public ActivityType type = 0;

    public Activity (string n, string d, int r, ActivityType t = ActivityType.Identification, Choice[] q = null) {
        name = n;
        description = d;
        numRounds = r;
        type = t;
        choices = q;
    }
}