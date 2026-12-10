// this is the data structure of teachers, staff, and admins of the system
using Firebase.Auth;
using UnityEngine;

public class User {
    public string username;
    public string email;
    public string deptid;
    public UserRole role = 0;
    public Gender gender = 0;

    public User(string un, string em) {
        username = un;
        email = em;
    }
    public User (string un, string em, string dep, UserRole r, Gender g) {
        username = un;
        email = em;
        deptid = dep;
        role = r;
        gender = g;
    }
}