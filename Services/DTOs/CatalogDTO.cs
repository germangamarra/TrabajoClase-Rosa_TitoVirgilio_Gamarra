namespace Services.DTOs;
using Domain;
public class CatalogDTO
{
   public List<ItemDTO> Items { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    
    public List<ClusterDTO> Clusters { get; set; }
    
    public CatalogDTO(Catalog catalog)
    {
        Title = catalog.Title;
        Description = catalog.Description;
        Items = new List<ItemDTO>();
        Clusters = new List<ClusterDTO>();
    }

    public CatalogDTO()
    {
    }
}