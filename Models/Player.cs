namespace The_Mystery_Of_Abild.Models;

public sealed class Player
{
    public Location CurrentLocation { get; set; }

    public Player(Location startLocation)
    {
        CurrentLocation = startLocation;
    }
}