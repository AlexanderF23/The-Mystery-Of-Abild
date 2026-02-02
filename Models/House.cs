namespace The_Mystery_Of_Abild.Models;

public sealed class House
{
    public string Id { get; }
    public string DisplayName { get; }
    public string Discription { get; }
    public Npc? Resident { get; }

    public House(string id, string displayNamen, string discription, Npc? resident = null)
    {
        Id = id;
        DisplayName = displayNamen;
        Discription = discription;
        Resident = resident;
    }
}