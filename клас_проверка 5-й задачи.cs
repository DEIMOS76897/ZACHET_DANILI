namespace ZACHETD;

class Proverka<T>
{
    public Dictionary<string, Func<T, bool>> pravila =new Dictionary<string, Func<T, bool>>();

    public void DobavPravilo(string name, Func<T, bool> pravilo)
    {
        if (pravila.ContainsKey(name))
            pravila[name] = pravilo;
        else
            pravila.Add(name, pravilo);
    }

    public void UdalitPravilo(string name)
    {
        pravila.Remove(name);
    }

    public List<string> Oshibki(T obj)
    {
        List<string> oshibki = new List<string>();

        foreach (KeyValuePair<string, Func<T, bool>> p in pravila)
        {
            if (!p.Value(obj))
                oshibki.Add(p.Key);
        }

        return oshibki;
    }

    public bool Proverit(T obj)
    {
        return Oshibki(obj).Count == 0;
    }
}