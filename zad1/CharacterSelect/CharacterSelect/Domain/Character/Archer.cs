using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Archer : Entity.Character
{
    public Archer(string name) : base(name, CharacterClass.Archer)
    {
        Health = 90;
        Strength = 8;
        Intelligence = 7;
        Agility = 18;
        Mana = 15;
        Defense = 7;
    }
}
