namespace Services.DTOs;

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
}