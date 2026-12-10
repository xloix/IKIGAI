using System;
using System.Linq;
using UnityEngine;

public class Domain {
    public string key; // = "cogdev"
    public string name; // = "Cognitive Development"
    public Activity[] activities;

    string glyphs = "qwertyuiopasdfghjklzxcvbnm1234567890";
    public Domain (string n) {
        key = String.Join("", Enumerable.Range(0,8).Select(k => glyphs[UnityEngine.Random.Range(0, glyphs.Length)]));
        name = n;
    }
}