namespace The_Mystery_Of_Abild.Models;

public class Npc
{
    public string Id { get; }
    public string Name { get; }
    public string RoleHint { get; }
    
    public List<string> DialogLines { get; } = new();

    public Npc(string id, string name, string roleHint)
    {
        Id = id;
        Name = name;
        RoleHint = roleHint;
    }

    public string GetLine(int index)
    {
        if (DialogLines.Count == 0) return "...";
        if (index < 0) index = 0;
        return DialogLines[index % DialogLines.Count];
    }
}