namespace FileApp.src;

public class Simple
{
    private string _filename;

    public Simple(string filename)
    {
        this._filename = @filename;
    }

    public void Save(string line)
    {
        try
        {
            File.AppendAllText(this._filename, line + Environment.NewLine);

        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Behörighet saknas att öppna filen saknas: {ex.Message}");

        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ett IO (input/output fel inträffade): {ex.Message}");
        }
    }

    // Läs från fil och returnera en array med strängar
    private string [] Read()
    {
        string[] list = Array.Empty<string>();

        try
        {
            // testa om filen finns)
            if (File.Exists(this._filename))
            {
                list = File.ReadAllLines(this._filename);
            }

        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Behörighet att öppna filen saknes: {ex.Message}");

        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ett IO (input/output fel inträffade): {ex.Message}");
        }
        return list;
    }

    // Presentera shoppinglistan i terminalen

    public void Present()
    {
        string[] list = Array.Empty<string>();

        list = this.Read();
        if (list.Length == 0)
        {
            Console.WriteLine("Listan är tom");
            return;
        }

        Console.WriteLine("Din shoppiinglista: ");
        foreach (string line in list)
        {
            Console.WriteLine(line);
        }
    }

    public void CheckQuantity(string quantity)
    {
        int checkedQuantity;

        if(string.IsNullOrWhiteSpace(quantity) || quantity.Length == 0)
        {
            throw new QuantityException("Antalet får inte vara tomt!");

        }
        if (!int.TryParse(quantity, out checkedQuantity))
        {
            throw new QuantityException("DU mastade inte ett tal! Talet ska vara 1 <= tal <= 20");

        }
        if (checkedQuantity > 20)
        {
            throw new QuantityException("Du matade in ett för stort tal, 1 <= tal <= 20!");
        }
        if (checkedQuantity < 1)
        {
            throw new QuantityException("Du matade in ett för litet tal, 1 <= tal <= 20!");
        }
    }


}
