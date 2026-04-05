namespace Patterns.Prototype;

public abstract class GameEntity
{
    public int Health { get; set; }
    public string Name { get; set; }
    public Weapon CurrentWeapon { get; set; }

    public abstract GameEntity Clone();

    public abstract void Stats();
}
