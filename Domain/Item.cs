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
                throw new ArgumentException("El título no puede estar vacío.");

            if (value.Length > 120)
                throw new ArgumentException("El título debe tener entre 1 y 120 caracteres.");

            _titulo = value;
        }
    }

    
    private string _marca;  
    public string marca
    {
        get => _marca;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("La marca no puede estar vacía.");
            _marca = value;
        }
    }
     
    public string modelo { get; set; }
    public string descripcion { get; set; }
    public string categoria { get; set; }
    public string catalogo { get; set; }
}