using System;
using System.Linq;
using UnityEngine;

public class Department {
    public string id;
    public string name;
    public Domain[] domains;

    string glyphs = "qwertyuiopasdfghjklzxcvbnm1234567890";
    public Department (string n, string i = "def") {
        id = i == "def" ? String.Join("", Enumerable.Range(0,8).Select(k => glyphs[UnityEngine.Random.Range(0, glyphs.Length)])) : i;
        name = n;
    }
}