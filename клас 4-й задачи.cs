namespace ZACHETD;

class Redaktor
{
    public string text = "";

    public Stack<string> istoriaOtmen = new Stack<string>();
    public Stack<string> istoriaPovtor = new Stack<string>();

    public void DobavText(string novText)
    {
        if (novText.Length == 0)
            return;

        istoriaOtmen.Push(text);
        text += novText;
        istoriaPovtor.Clear();
    }

    public void UdalitSlovo()
    {
        string novText = text.TrimEnd();

        if (novText.Length == 0)
            return;

        istoriaOtmen.Push(text);

        int poz = novText.LastIndexOf(' ');

        if (poz == -1)
            text = "";
        else
            text = novText.Substring(0, poz).TrimEnd();

        istoriaPovtor.Clear();
    }

    public void Ochistit()
    {
        if (text.Length == 0)
            return;

        istoriaOtmen.Push(text);
        text = "";
        istoriaPovtor.Clear();
    }

    public void Otmena()
    {
        if (istoriaOtmen.Count == 0)
        {
            Console.WriteLine("Нет действий для отмены");
            return;
        }

        istoriaPovtor.Push(text);
        text = istoriaOtmen.Pop();
    }

    public void Povtor()
    {
        if (istoriaPovtor.Count == 0)
        {
            Console.WriteLine("Нет действий для повторения");
            return;
        }

        istoriaOtmen.Push(text);
        text = istoriaPovtor.Pop();
    }

    public void Pokazat()
    {
        Console.WriteLine("Документ:");
        Console.WriteLine(text);
    }
}