namespace Services.DTOs;

public class CatalogDTO
{
    List<ItemDTO> Items { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    List<ClusterDTO> Clusters { get; set; }
}