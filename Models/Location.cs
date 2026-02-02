namespace The_Mystery_Of_Abild.Models;

public class Location
{
    public string Id{ get; }
    public string Name{ get; }
    public string Description{ get; }


    public Dictionary<string, Location> Connection { get; } = new();
    
    
    public List<House> Houses { get; } = new();
    public List<Npc> Npcs { get; } = new();

    public Location(string id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }
}