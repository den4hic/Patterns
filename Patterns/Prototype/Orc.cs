namespace Patterns.Prototype;

public class Orc : GameEntity
{
    public int RageLevel { get; set; }

    public override GameEntity Clone()
    {
        return new Orc
        {
            Name = this.Name,
            Health = this.Health,
            RageLevel = this.RageLevel,
            CurrentWeapon = new Weapon { Model = this.CurrentWeapon.Model, Damage = this.CurrentWeapon.Damage }
        };
    }

    public override void Stats()
    {
        Console.WriteLine($"Rage Level: {RageLevel}");
        Console.WriteLine($"Current Health: {Health}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Weapon model: {CurrentWeapon.Model}; Weapon Damage: {CurrentWeapon.Damage}");
    }
}
