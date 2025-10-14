
using Domain;
using Repository;

namespace Services;

public class DetecDuplicateService
{
    private readonly DeteccionDuplicado _detector = new DeteccionDuplicado();
    private readonly DeteccionRepository _repo;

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
                   if(!items[i].EnCluster && !items[j].EnCluster) {
                       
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

        return resultados;
    }

   
    public void EliminarDeteccion(DeteccionResultado resultado)
    {
        _repo.EliminarDeteccion(resultado);
    }

    public List<DeteccionResultado> ObtenerDetecciones()
    {
        return _repo.ObtenerTodas();
    }
    
    public void AgregarItemADuplicadoCluster(Item itemA, Item itemB, Catalog catalogo)
    {
        var clusterA = catalogo.Clusters.FirstOrDefault(c => c.ClusterItems.Contains(itemA));
        if (clusterA != null)
        {
            clusterA.AddItemToCluster(itemB, clusterA);
            if (clusterA.GetCanonicalItem() == itemA)
            {
                itemB.EnCluster = true;
            }
            else
            {
                itemA.EnCluster = true;
            }
        }
        else
        {
            var nuevoCluster = new Cluster(catalogo);
            nuevoCluster.AddItemToCluster(itemA, nuevoCluster);
            nuevoCluster.AddItemToCluster(itemB, nuevoCluster);
            if (nuevoCluster.GetCanonicalItem() == itemA)
            {
                itemB.EnCluster = true;
            }
            else
            {
                itemA.EnCluster = true;
            }

            catalogo.Clusters.Add(nuevoCluster);
        }
    }
    
    

    
    
}
