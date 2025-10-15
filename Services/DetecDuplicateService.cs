
using Domain;
using Repository;

namespace Services;

public class DetecDuplicateService
{
    private readonly DeteccionDuplicado _detector = new DeteccionDuplicado();
    private readonly DeteccionRepository _repo;
    
    private readonly HashSet<int> _descartados = new();


    public DetecDuplicateService(DeteccionRepository repo)
    {
        _repo = repo;
    }

    public List<DeteccionResultado> DetectarDuplicadosEnSistema(List<Catalog> catalogos)
    {
        _repo.Limpiar();
        var resultados = new List<DeteccionResultado>();

        foreach (var catalogo in catalogos)
        {
            var items = catalogo.Items;
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = i + 1; j < items.Count; j++)
                {
                   if(!items[i].NonCanon && !items[j].NonCanon) {
                       
                    var (itemA, itemB, clasificacion,titulo, desc, marca, modelo, score) = _detector.DeteccionDuplicados(items[i], items[j]);

                    var resultado = new DeteccionResultado
                    {
                        Catalogo = catalogo,
                        Item1 = itemA,
                        Item2 = itemB,
                        J_Titulo = titulo,
                        J_Desc = desc,
                        Marca_Eq = marca,
                        Modelo_Eq = modelo,
                        Score = score
                    };

                    if (score >= 0.6)
                    {
                        _repo.GuardarDeteccion(resultado);
                        resultados.Add(resultado);
                    }
                   }
                }
            }
        }

        return resultados
            .Where(r => !_descartados.Contains(r.Item1.Id) && !_descartados.Contains(r.Item2.Id))
            .Distinct()
            .ToList();    
    }

   
    public void EliminarDeteccion(DeteccionResultado resultado)
    {
        // Guarda los IDs de los ítems descartados
        _descartados.Add(resultado.Item1.Id);
        _descartados.Add(resultado.Item2.Id);
    }

   
    
    public bool SearchIdInDetections(int id)
    {
        return _repo.SearchIdInDetections(id);
    }
    
    public void AgregarItemADuplicadoCluster(Item itemA, Item itemB, Catalog catalogo)
    {
        var clusterA = catalogo.Clusters.FirstOrDefault(c => c.ClusterItems.Contains(itemA));
        
        if (clusterA != null)
        {
            clusterA.AddItemToCluster(itemB, clusterA);
            itemA.InCluster = true;
            itemB.InCluster = true;
            if (clusterA.CanonicalItem == itemA)
            {
                itemB.NonCanon = true;
            }
            else
            {
                itemA.NonCanon = true;
            }
        }
        else
        {
            var nuevoCluster = new Cluster(catalogo);
            itemA.InCluster = true;
            itemB.InCluster = true;
            nuevoCluster.AddItemToCluster(itemA, nuevoCluster);
            nuevoCluster.AddItemToCluster(itemB, nuevoCluster);
            if (nuevoCluster.CanonicalItem == itemA)
            {
                itemB.NonCanon = true;
            }
            else
            {
                itemA.NonCanon = true;
            }

            catalogo.Clusters.Add(nuevoCluster);
        }
    }
    
    

    
    
}
