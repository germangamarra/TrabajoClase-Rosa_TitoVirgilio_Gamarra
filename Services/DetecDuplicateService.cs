
using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class DetecDuplicateService
{
    private readonly DeteccionDuplicado _detector = new DeteccionDuplicado();
    private readonly DeteccionRepository _repo;
    private readonly HashSet<int> _descartados = new();
    private readonly CatalogRepository _catalogRepo;

    public DetecDuplicateService(DeteccionRepository repo, CatalogRepository catalogRepo)
    {
        _repo = repo;
        _catalogRepo = catalogRepo;
    }

    public List<DeteccionResultadoDTO> DetectarDuplicadosEnSistema()
    {
        _repo.CleanDetect();
        List<Catalog> catalogos = _catalogRepo.GetCatalog();
        var resultadosRet = new List<DeteccionResultadoDTO>();
        foreach (var catalogo in catalogos)
        {
            var items = catalogo.Items;
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = i + 1; j < items.Count; j++)
                {
                    bool canBeComparedA = (items[i].InCluster && !items[i].NonCanon)||!items[i].InCluster;
                    bool canBeComparedB = (items[j].InCluster && !items[j].NonCanon)||!items[j].InCluster;
                    
                   if(canBeComparedA && canBeComparedB)
                   {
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
                    
                    var resultadoDTO = new DeteccionResultadoDTO
                    {
                        Catalogo = new CatalogDTO
                        {
                            Title = catalogo.Title,
                            Description = catalogo.Description
                        },
                        Item1 = new ItemDTO
                        {
                            id = itemA.Id,
                            Title = itemA.Title,
                            Brand = itemA.Brand,
                            Model = itemA.Model,
                            Description = itemA.Description,
                            Category = itemA.Category,
                            NonCanon = itemA.NonCanon,
                            InCluster = itemA.InCluster
                        },
                        Item2 = new ItemDTO
                        {
                            id = itemB.Id,
                            Title = itemB.Title,
                            Brand = itemB.Brand,
                            Model = itemB.Model,
                            Description = itemB.Description,
                            Category = itemB.Category,
                            NonCanon = itemB.NonCanon,
                            InCluster = itemB.InCluster
                        },
                        J_Titulo = titulo,
                        J_Desc = desc,
                        Marca_Eq = marca,
                        Modelo_Eq = modelo,
                        Score = score
                    };

                    if (score >= 0.6)
                    {
                        _repo.SaveDetection(resultado); 
                        resultadosRet.Add(resultadoDTO);
                    }
                   }
                }
            }
        }

        return resultadosRet.Where(r => !_descartados.Contains(r.Item1.id) && !_descartados.Contains(r.Item2.id))
            .Distinct()
            .ToList();
    }

   
    public void EliminarDeteccion(DeteccionResultadoDTO resultado)
    {
       
        _descartados.Add(resultado.Item1.id);
        _descartados.Add(resultado.Item2.id);
    }

   
    
    public bool SearchIdInDetections(int id)
    {
        return _repo.SearchIdInDetections(id);
    }
    
    public void AgregarItemADuplicadoCluster(ItemDTO itemA, ItemDTO itemB, CatalogDTO catalogo)
    {
        Catalog c = _catalogRepo.FindByTitle(catalogo.Title);
        Item itemAEntity = c.Items.FirstOrDefault(i => i.Id == itemA.id);
        Item itemBEntity = c.Items.FirstOrDefault(i => i.Id == itemB.id);
        
        if (itemAEntity == null || itemBEntity == null)
        {
            throw new ArgumentException("Uno o ambos ítems no existen en el catálogo.");
        }
        var clusterA = c.Clusters.FirstOrDefault(c => c.ClusterItems.Contains(itemAEntity));
        
        if (clusterA != null)
        {
            clusterA.AddItemToCluster(itemBEntity, clusterA);
            itemAEntity.InCluster = true;
            itemBEntity.InCluster = true;
            if (clusterA.CanonicalItem == itemAEntity)
            {
                itemBEntity.NonCanon = true;
                itemAEntity.NonCanon = false;
            }
            else
            {
                itemBEntity.NonCanon = false;
                itemAEntity.NonCanon = true;
            }
        }
        else
        {
            var nuevoCluster = new Cluster(c);
            itemAEntity.InCluster = true;
            itemBEntity.InCluster = true;
            nuevoCluster.AddItemToCluster(itemAEntity, nuevoCluster);
            nuevoCluster.AddItemToCluster(itemBEntity, nuevoCluster);
            if (nuevoCluster.CanonicalItem == itemAEntity)
            {
                itemBEntity.NonCanon = true;
                itemAEntity.NonCanon = false;
            }
            else
            {
                itemBEntity.NonCanon = false;
                itemAEntity.NonCanon = true;
            }

            c.Clusters.Add(nuevoCluster);
        }
    }
    
    

    
    
}
