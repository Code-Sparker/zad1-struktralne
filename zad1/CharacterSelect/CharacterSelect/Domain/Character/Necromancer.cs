using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Necromancer : Entity.Character
{
    public Necromancer(string name) : base(name, CharacterClass.Necromancer)
    {
        Health = 75;
        Strength = 5;
        Intelligence = 19;
        Agility = 9;
        Mana = 80;
        Defense = 4;
    }
}
