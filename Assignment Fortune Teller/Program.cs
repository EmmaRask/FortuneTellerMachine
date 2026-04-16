using Assignment_Fortune_Teller;

List<string> loveFortunes = new List<string>
{
    "Hex them. Burn their number at midnight",
    "The universe smiles at your logic. It's adorable but bad. Don't text them.",
    "They yearn for you. Now decide: yearn back or break them?",
    "No true witch can live in uncertainty, ask for what they want.",
    "The stars are lighting your way, follow!",
};

List<string> studyFortunes = new List<string>
{
    "You think you can pass your course without a blood sacrifice???",
    "Focus can be find in a dark brew and a dark phone screen.",
    "No way. Give up, lie down and cry.",
    "The assignment fears your potential. No need to fear it. ",
    "Don't blindly trust the cyber wizard too much, You can think it, you can do it.",
};

List<string> jobFortunes = new List<string>
{
    "If you work hard you might get that promotion, but hex the competition, to be sure.",
    "Somebody is noticing your talents, but it might not be your boss.",
    "Challenge yourself, you will reap the award soon.",
    "You might want to work extra hours.",
    "Your enemy at work is now in a difficult position, help them or exploit them to dark forces.",
};

List<string> cheapFortunes = new List<string>
{
    "Yes.",
    "Goddess, no.",
    "Might need work.",
    "Cheap spells are bad.",
    "Try asking the moon.",
};

List<string> lifeFortunes = new List<string>
{
    "The stars are worried about the space you are in. Are you sure the light is from the universe and not from an oncoming train?",
    "As you grow your hardships will too. Keep a dagger close and your protection rune closer. Success is possible!",
    "Oh. Oh no. You poor unfortunate soul. there is nothing the stars can do.",
    "You have what it takes. Just do it. Start that cult!",
    "Sometimes kindness is the answer to your problems to get further. Buy your coven something nice, and opportunities will arise!",
};

FortuneOption cheap = new FortuneOption("Cheap Fortune", 5, cheapFortunes);
FortuneOption study = new FortuneOption("Study Fortune", 12, studyFortunes); 
FortuneOption love = new FortuneOption("Love Fortune", 10, loveFortunes);
FortuneOption job = new FortuneOption("Job Fortune", 15, jobFortunes);
FortuneOption life = new FortuneOption("Life Fortune", 22, lifeFortunes); 
    
User user = new  User("Moody Witch", 50);

FortuneTellingMachine machine = new FortuneTellingMachine(new List<FortuneOption>
{
    cheap,
    study,
    love,
    job,
    life
});

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.WriteLine("=== Fortune Teller Machine ===");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.DarkGreen;
    Console.WriteLine("1. Show founds");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.WriteLine("2. Show available fortunes");
    Console.WriteLine("3. Purchase a fortune");
    Console.WriteLine("4. Show purchased fortunes");
    Console.ResetColor();
    Console.ForegroundColor = ConsoleColor.DarkMagenta;
    Console.WriteLine("0 Exit the realm");
    Console.WriteLine("Choose: ");
    Console.ResetColor();

    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Money in your Purse: " + user.Money);
            Console.ResetColor();
            break;

        case "2":
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Available fortunes");
            Console.ResetColor();
            machine.ShowOptions();
            break;
        case "3":
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Which fortune would you like to buy?");
            Console.ResetColor();
            machine.ShowOptions();
            
            Console.WriteLine("Enter number: ");
            int choice = int.Parse(Console.ReadLine());

            user.Buy(machine.Options[choice - 1]);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Money left: " + user.Money);
            Console.ResetColor();
            break;
        
        case "4":
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Purchased fortunes ");
            Console.ResetColor();
            if (user.PurchaseHistory.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("No fortunes purchased yet, make haste to get one before the spirits grow distant!");
                Console.ResetColor();
            }
            else
            {
                for (int i = 0; i < user.PurchaseHistory.Count; i++)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{i + 1}. {user.PurchaseHistory[i]}");
                    Console.ResetColor();
                }
            }
            break;
        
        case "0":
            running = false;
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            SlowPrint("The voices grows faint...");
            Console.ResetColor();
            break;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("The spirits do not understand that choice");
            Console.ResetColor();
            break;
    }
    static void SlowPrint(string text, int delay = 400)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delay);
        }
        Console.WriteLine();
    }
}

