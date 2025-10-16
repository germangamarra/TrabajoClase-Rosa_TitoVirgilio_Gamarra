namespace Services.DTOs;

public class ClusterDTO
{
    public List<ItemDTO> _items { get; set; }
    public ItemDTO _canonical { get; set; }
}