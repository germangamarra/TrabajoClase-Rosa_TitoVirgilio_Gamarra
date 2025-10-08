namespace Services;
using Domain;

public class DetecDuplicateService
{
    private readonly DeteccionDuplicado _detector = new();
    public List<(Item, Item, string)> DetectarDuplicados(Catalog catalogo)
    {
        var resultados = new List<(Item, Item, string)>();
        var items = catalogo.Items;

        for (int i = 0; i < items.Count; i++)
        {
            for (int j = i + 1; j < items.Count; j++)
            {
                var resultado = _detector.DeteccionDuplicados(items[i], items[j]);
                if (resultado.Item3 != "Sin relación")
                    resultados.Add(resultado);
            }
        }

        return resultados;

    }

}