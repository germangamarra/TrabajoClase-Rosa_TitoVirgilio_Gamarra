namespace Domain;

public class Item
{
    private string _title;
    
    private static int _counter = 0; 
    public int Id { get; private set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("El título no puede estar vacío.");

            if (value.Length > 120)
                throw new ArgumentException("El título debe tener entre 1 y 120 caracteres.");

            _title = value;
        }
    }

    
    private string _brand;  
    public string Brand
    {
        get => _brand;
        set
        {
            if (value != null && value.Length > 60)
                throw new ArgumentException("La marca debe tener entre 1 y 60 caracteres.");
            _brand = value;
        }
    }
    
    private string _model;
    public string Model
    {
        get => _model;
        set
        {
            if (value != null && value.Length > 60)
                throw new ArgumentException("El modelo debe tener entre 1 y 60 caracteres.");
            _model = value;
        }
    }
public string _description;
    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("La Descripción no puede estar vacía.");
            
            if (value.Length > 400)
                throw new ArgumentException("La Descripción debe tener entre 1 y 400 caracteres.");
            
            _description = value;
        }
        
    }
 
    private string _category;
    public string Category 
    { get => _category;
        set
        {
            if (value != null && value.Length > 40)
                throw new ArgumentException("La Categoria debe tener entre 1 y 40 caracteres.");
            _category = value;
        } }

    private string _catalog;
    public string Catalog
    { get => _catalog;
        set
        {
            if (value != null && value.Length > 120)
                throw new ArgumentException("El catalogo debe de tener entre 1 y 120 caracteres");
            _catalog = value;
        }
    }
    public Item()
    {
        Id = ++_counter;
        
    }
}