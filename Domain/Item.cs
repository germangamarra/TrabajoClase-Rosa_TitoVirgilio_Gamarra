using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

public class Item
{
    private string _title;
    private const int MaxTitleLength = 120;
    private const int MaxBrandLength = 60;
    private const int MaxModelLength = 60;
    private const int MaxDescriptionLength = 400;
    private const int MaxCategoryLength = 40;
    
    public ICollection<DeteccionResultado> DeteccionesComoItem1 { get; set; } = new List<DeteccionResultado>();
    public ICollection<DeteccionResultado> DeteccionesComoItem2 { get; set; } = new List<DeteccionResultado>();
    public int Id { get; set; }
    
    public int CatalogId { get; set; }

    protected Item(int id, string title)
    {
        throw new NotImplementedException();
    }

    public string Title
    {
        get => _title;
        set
        {
           ValidateTitle(value);
            _title = value;
        }
    }
    private void ValidateTitle(string value)
    {
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException("El título no puede estar vacío.");

        if (value.Length > MaxTitleLength)
            throw new ArgumentException("El título debe tener entre 1 y 120 caracteres.");
        
       
        

    }


    
    private string? _brand;  
    public string? Brand
    {
        get => _brand;
        set
        {
            ValidateBrand(value);
            _brand = value;
        }
    }
    
    private void ValidateBrand(string value)
    {
        if (value != null && value.Length > MaxBrandLength)
            throw new ArgumentException("La marca debe tener entre 1 y 60 caracteres.");
    }
    
    
    private string? _model;
    public string? Model
    {
        get => _model;
        set
        {
            ValidateModel(value);
            _model = value;
        }
    }
    private void ValidateModel(string value)
    {
        if (value != null && value.Length > MaxModelLength)
            throw new ArgumentException("El modelo debe tener entre 1 y 60 caracteres.");
    }
    
    
private string _description;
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
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException("La Descripción no puede estar vacía.");

        if (value.Length > MaxDescriptionLength)
            throw new ArgumentException("La Descripción debe tener entre 1 y 400 caracteres.");
    }
 
    
    private string? _category;
    public string? Category 
    { get => _category;
        set
        {
            ValidateCategory(value);
            _category = value;
        } }
private void ValidateCategory(string value)
    {
        if (value != null && value.Length > MaxCategoryLength)
            throw new ArgumentException("La Categoria debe tener entre 1 y 40 caracteres.");
    }
    
    
    private Catalog _catalog;
    
    public Catalog Catalog
    { get => _catalog;
        set
        {
            ValidateCatalog(value);
            _catalog = value;  }
    }

    private bool _nonCanon;
    public bool NonCanon { get => _nonCanon; set => _nonCanon = value; }
    
    private bool _inCluster;

    public bool InCluster
    {
        get => _inCluster;
        set => _inCluster = value;
    }

    private void ValidateCatalog(Catalog value)
    {
        if (value == null)
            throw new ArgumentException("El catálogo es obligatorio.");
    }
    
    public Item()
    {
    }
    
    public double Price
    {
        get => _price;
        set
        {
            if (value <= 0)
                throw new ArgumentException("El precio debe ser mayor que 0.");
            _price = value;
        }
    }
    private double _price;

    public int Stock
    {
        get => _stock;
        set
        {
            if (value < 0)
                throw new ArgumentException("El stock debe ser mayor o igual que 0.");
            _stock = value;
        }
    }
    private int _stock;

    public string? Image
    {
        get => _image;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                try { Convert.FromBase64String(value); }
                catch { throw new ArgumentException("La imagen debe estar en formato Base64."); }
            }
            _image = value;
        }
    }
    private string? _image;
}