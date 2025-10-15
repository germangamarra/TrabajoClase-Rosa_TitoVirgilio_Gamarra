namespace Services.DTOs;

public class DeteccionResultadoDTO
{
    public CatalogDTO Catalogo { get; set; }
    public ItemDTO Item1 { get; set; }
    public ItemDTO Item2 { get; set; }
    public double J_Titulo { get; set; }
    public double J_Desc { get; set; }
    public int Marca_Eq { get; set; }
    public int Modelo_Eq { get; set; }
    public double Score { get; set; }
    
    public string Clasification
    {
        get
        {
            if (Score >= 0.75) return "Duplicado sugerido";
            if (Score >= 0.60) return "Posible duplicado";
            return "Sin relación";
        }
        set { }
    }
}