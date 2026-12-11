using UnityEngine;

public class Choice {
    public string authId;
    public string question, answer;
    public Sprite qimg, aimg;

    public Choice(string aid, string q, string a, Sprite qi = null, Sprite ai = null) {
        authId = aid;
        question = q;
        answer = a;
        qimg = qi;
        aimg = ai;
    }
}