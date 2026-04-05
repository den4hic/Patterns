namespace Patterns.Prototype;

public class SpawnerService
{
    private Dictionary<string, GameEntity> _prototypes = new Dictionary<string, GameEntity>();

    public void AddPrototype(string key, GameEntity entity) => _prototypes[key] = entity;

    public GameEntity Spawn(string key)
    {
        if (_prototypes.ContainsKey(key))
        {
            return _prototypes[key].Clone();
        }
        throw new Exception("Prototype not found");
    }
}
