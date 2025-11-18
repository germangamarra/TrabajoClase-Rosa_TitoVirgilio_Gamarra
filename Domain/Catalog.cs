namespace Domain;

public class Catalog
{
    public int Id { get; set; }

    private string _title;
    private string _description;
    private List<Item> _items = new List<Item>();
    public List<Cluster> Clusters { get; } = new();

    public ICollection<DeteccionResultado> DeteccionResultados { get; set; } = new List<DeteccionResultado>();

    public string Title
    {
        get => _title;
        set
        {
           
            validateTitle(value); 
            _title = value;
        }
    }

    public List<Item> Items
    {
        get => _items;
        set => _items = value;
    }

    private void validateTitle(string value)
    {
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException("El título no puede estar vacío.");

        if (value.Length > 120)
            throw new ArgumentException("El título debe tener entre 1 y 120 caracteres.");

    }
    
    
    public string Description
    {
        get => _description;
        set
        {
            ValidateDescription(value);
            _description = value;
        }
    }
    private void ValidateDescription(string value)
    {
        if (value != null && value.Length > 400)
            throw new ArgumentException("La descripción debe de tener entre 1 y 400 caracteres.");
        
   
    }
    protected Catalog() { }

    
    public Catalog(string titulo, string descripcion)
    {
        Title = titulo;
        Description = descripcion;
        
    }
    
    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public List<Item> GetItems()
    {
        return _items;
    }

    public Item GetItemById(int id)
    {
        return _items.FirstOrDefault(item => item.Id == id);
    }
    
}