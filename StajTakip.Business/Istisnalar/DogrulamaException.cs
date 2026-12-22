namespace StajTakip.Business.Istisnalar;

/// <summary>Kullanıcının girdiği veriler kurallara uymadığında fırlatılır.</summary>
public class DogrulamaException : Exception
{
    public List<string> Hatalar { get; }

    public DogrulamaException(List<string> hatalar)
        : base(string.Join(Environment.NewLine, hatalar))
    {
        Hatalar = hatalar;
    }

    public DogrulamaException(string hata) : this(new List<string> { hata }) { }
}
