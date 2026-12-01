using CharacterSelect.Domain.Enum;

namespace CharacterSelect.Domain.Character;

public sealed class Paladin : Entity.Character
{
    public Paladin(string name) : base(name, CharacterClass.Paladin)
    {
        Health = 130;
        Strength = 15;
        Intelligence = 10;
        Agility = 7;
        Mana = 30;
        Defense = 18;
    }
}
