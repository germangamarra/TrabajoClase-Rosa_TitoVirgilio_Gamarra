namespace Domain;

public class DeteccionResultado
{
    public int Id { get; set; }  

    public Catalog Catalogo { get; set; }
    public Item Item1 { get; set; }
    public Item Item2 { get; set; }
    public int CatalogoId { get; set; }

    public int Item1Id { get; set; }

    public int Item2Id { get; set; }

    public double J_Titulo { get; set; }
    public double J_Desc { get; set; }
    public int Marca_Eq { get; set; }
    public int Modelo_Eq { get; set; }
    public double Score { get; set; }

    public DeteccionResultado() { }
    
    protected DeteccionResultado(DeteccionResultado other)
    {
        Catalogo = other.Catalogo;
        Item1 = other.Item1;
        Item2 = other.Item2;
        J_Titulo = other.J_Titulo;
        J_Desc = other.J_Desc;
        Marca_Eq = other.Marca_Eq;
        Modelo_Eq = other.Modelo_Eq;
        Score = other.Score;
    }
    
    public string Clasificacion
    {
        get
        {
            if (Score >= 0.75) return "Duplicado sugerido";
            if (Score >= 0.60) return "Posible duplicado";
            return "Sin relación";
        }
        set => throw new NotImplementedException();
  }
    public override bool Equals(object obj)
    {
        if (obj is DeteccionResultado other)
        {
            return Catalogo?.Title == other.Catalogo?.Title &&
                   Item1?.Id == other.Item1?.Id &&
                   Item2?.Id == other.Item2?.Id;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Catalogo?.Title, Item1?.Id, Item2?.Id);
    }
}