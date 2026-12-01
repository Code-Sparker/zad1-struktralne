using CharacterSelect.Application.Factory;
using CharacterSelect.Domain.Enum;

namespace CharacterSelect
{
    public static class Program
    {
        public static void Main()
        {
            Console.Title = "Character Select";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== WYBÓR POSTACI ===");
                Console.WriteLine("1) Wojownik");
                Console.WriteLine("2) Mag");
                Console.WriteLine("3) Łotrzyk");
                Console.WriteLine("4) Paladyn");
                Console.WriteLine("5) Łucznik");
                Console.WriteLine("6) Nekromanta");
                Console.WriteLine("0) Wyjście");
                Console.Write("Wybierz klasę [0-6]: ");

                var input = Console.ReadLine();
                if (input == "0" || input == null) break;

                if (!int.TryParse(input, out var choice) || choice < 1 || choice > 6)
                {
                    Pause("Niepoprawny wybór. Naciśnij Enter…");
                    continue;
                }

                var cls = (CharacterClass)choice;
                Console.Write("Podaj imię postaci (Enter = domyślne): ");
                var name = Console.ReadLine();
                var character = CharacterFactory.Create(cls, name);

                Console.Clear();
                Console.WriteLine(">>> Utworzono postać!");
                character.Describe();
                Console.WriteLine($"  MANA: {character.Mana}  DEF: {character.Defense}");

                while (true)
                {
                    Console.WriteLine("\n1. Atak");
                    Console.WriteLine("2. Umiejętność specjalna");
                    Console.WriteLine("3. Powrót");
                    Console.Write("Wybierz akcję: ");
                    var action = Console.ReadLine();

                    if (action == null) return;
                    if (action == "3") break;

                    if (action == "1")
                    {
                        int mainStat = cls switch
                        {
                            CharacterClass.Mage or CharacterClass.Necromancer => character.Intelligence,
                            CharacterClass.Rogue or CharacterClass.Archer => character.Agility,
                            _ => character.Strength
                        };

                        int attack = mainStat * 3;
                        Console.WriteLine($"{character.Name} wykonuje atak!");
                        Console.WriteLine($"Obrażenia: {attack}");
                    }
                    else if (action == "2")
                    {
                        string special = cls switch
                        {
                            CharacterClass.Warrior => "używa Potężnego Ciosu! Przeciwnik zostaje ogłuszony!",
                            CharacterClass.Mage => "używa Kuli Ognia! Przeciwnik zostaje trafiony płomieniem!",
                            CharacterClass.Rogue => "używa Ciosu z Ukrycia! Przeciwnik zostaje zaskoczony!",
                            CharacterClass.Paladin => "używa Świętej Tarczy! Chroni się przed atakiem!",
                            CharacterClass.Archer => "używa Deszczu Strzał! Strzały trafiają przeciwnika!",
                            CharacterClass.Necromancer => "używa Przywołania Szkieletu! Szkielet atakuje przeciwnika!",
                            _ => "używa umiejętności specjalnej!"
                        };
                        Console.WriteLine($"{character.Name} {special}");
                    }
                    else
                    {
                        Console.WriteLine("Niepoprawny wybór.");
                    }
                }
            }

            Console.WriteLine("\nDzięki za grę! Do zobaczenia 👋");
        }

        private static void Pause(string msg)
        {
            Console.WriteLine(msg);
            Console.ReadLine();
        }
    }
}
