namespace Domain;

public class Item
{
    private string _titulo;
    
    private static int _contador = 0; 
    public int id { get; private set; }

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
            if (value != null && value.Length > 60)
                throw new ArgumentException("La marca debe tener entre 1 y 60 caracteres.");
            _marca = value;
        }
    }
    private string _modelo;
    public string modelo
    {
        get => _modelo;
        set
        {
            if (value != null && value.Length > 60)
                throw new ArgumentException("El modelo debe tener entre 1 y 60 caracteres.");
            _modelo = value;
        }
    }
public string _descripcion;
    public string descripcion
    {
        get => _descripcion;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("La Descripción no puede estar vacía.");
            
            if (value.Length > 400)
                throw new ArgumentException("La Descripción debe tener entre 1 y 400 caracteres.");
            
            _descripcion = value;
        }
        
        
    }
 
    private string _categoria;
    public string categoria 
    { get => _categoria;
        set
        {
            if (value != null && value.Length > 40)
                throw new ArgumentException("La Categoria debe tener entre 1 y 40 caracteres.");
            _categoria = value;
        } }

    private string _catalogo;
    public string catalogo 
    { get => _catalogo;
        set
        {
            if (value != null && value.Length > 120)
                throw new ArgumentException("El catalogo debe de tener entre 1 y 120 caracteres");
            _catalogo = value;
        }
    }
    public Item()
    {
        id = ++_contador;
    }
}