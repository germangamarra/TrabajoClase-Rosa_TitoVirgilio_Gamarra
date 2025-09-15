namespace Domain;

public class Item
{
    private string _titulo;
    
    
    public int id { get; set; }

    public string titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("El título no puede estar vacío.");
                _titulo = value;
            }
        }

    }

    
    
    public string marca { get; set; }
    public string modelo { get; set; }
    public string descripcion { get; set; }
    public string categoria { get; set; }
    public string catalogo { get; set; }
}