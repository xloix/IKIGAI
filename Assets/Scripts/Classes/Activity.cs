using System;
using System.Linq;

public class Activity {
    public string id;
    public string name, description;
    public int numRounds;
    public Question[] questions;
    public ActivityType type = 0;

    public Activity (string n, string d, int r) {
        id = Guid.NewGuid().ToString();
        name = n;
        description = d;
        numRounds = r;
    }
}