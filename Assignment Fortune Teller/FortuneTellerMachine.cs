namespace Assignment_Fortune_Teller;

class FortuneTellingMachine
{
    public List<FortuneOption> Options;

    public FortuneTellingMachine(List<FortuneOption> options)
    {
        Options = options;
    }

    public void ShowOptions()
    {
        for (int i = 0; i < Options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Options[i].Name} - {Options[i].Price} kr");
        }
    }
}