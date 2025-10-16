namespace Services.DTOs;
using Domain;
public class ItemDTO
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string Category { get; set; }
    public CatalogDTO Catalog { get; set; }
    public bool NonCanon { get; set; }
    public bool InCluster { get; set; }
    public int id { get; set; }
    
    public ItemDTO(Item i)
    {
        Title = i.Title;
        Brand = i.Brand;
        Model = i.Model;
        Description = i.Description;
        Category = i.Category;
        Catalog = new CatalogDTO(i.Catalog);
        NonCanon = i.NonCanon;
        InCluster = i.InCluster;
        id = i.Id;
    }
    
    public ItemDTO()
    {
    }
}