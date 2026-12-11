public class Department {
    public string id;
    public string name;
    public Domain[] domains;

    public Department (string n, Domain[] d = null) {
        domains = d;
        name = n;
    }
}