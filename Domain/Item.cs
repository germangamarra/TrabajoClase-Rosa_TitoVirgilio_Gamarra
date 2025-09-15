namespace Domain;

public class Item
{
    private string _titulo;
    
    
    public int id { get; set; }

    public string titulo
    {
        get => _titulo;
        set => _titulo = value; 
    }

    
    
    public string marca { get; set; }
    public string modelo { get; set; }
    public string descripcion { get; set; }
    public string categoria { get; set; }
    public string catalogo { get; set; }
}