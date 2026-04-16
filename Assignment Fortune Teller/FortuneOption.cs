using System.Reflection.Metadata.Ecma335;

namespace Assignment_Fortune_Teller;

class FortuneOption
{
    public string Name;
    public int Price;
    public List<string> Fortunes;

    public FortuneOption(string name, int price, List<string> fortunes)
    {
        Name = name;
        Price = price;
        Fortunes = fortunes;
    }
}

