using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;
using System.Threading;

namespace Assignment_Fortune_Teller;

class User
{
    public string Name;
    public int Money;
    public List<string> PurchaseHistory;

    public User(string name, int money)
    {
        Name = name;
        Money = money;
        PurchaseHistory = new List<string>();
    }

    public bool CanAfford(int price)
    {
        return Money >= price;
    }


    public void Buy(FortuneOption option)
    {
        if (Money >= option.Price)
        {
            Money -= option.Price;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("The stars approve your purchase  ");
            Console.WriteLine("The purchase is written in the stars now: " + option.Name);
            Console.ResetColor();
            
            Random random = new Random();
            int index = random.Next(option.Fortunes.Count);
            
            string chosenFortune = option.Fortunes[index];
            
            PurchaseHistory.Add(option.Name + " - " + chosenFortune);
            
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("🔮 Your fortune:");
            Console.ResetColor();

            Thread.Sleep(200);
            
            Console.WriteLine("--------------------");
            Console.WriteLine(option.Fortunes[index]);
            Console.WriteLine("--------------------\n");

        }
        else
        {
            Console.WriteLine("The stars do not approve broke witches");
            Console.WriteLine("Do not tempt fate! No money? No fortune");
        }
    }
}