namespace Services.DTOs;

public class CatalogDTO
{
   public List<ItemDTO> Items { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    
    public List<ClusterDTO> Clusters { get; set; }
}