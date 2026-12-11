public class Domain {
    public string name; // = "Cognitive Development"
    public Activity[] activities;

    public Domain (string n, Activity[] a = null) {
        name = n;
        activities = a;
    }
}