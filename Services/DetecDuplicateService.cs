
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

    public List<DeteccionResultadoDTO> DetectDuplicatesInSystem()
    {
        _repo.CleanDetect();
        List<Catalog> catalogos = _catalogRepo.GetCatalog();
        var resultsRet = new List<DeteccionResultadoDTO>();
        foreach (var catalogo in catalogos)
        {
            var items = _catalogRepo.GetItemsByCatalogId(catalogo.Id);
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
                        Catalog = new CatalogDTO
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
                            InCluster = itemA.InCluster,
                            Image = itemA.Image,
                            Price = itemA.Price,
                            Stock = itemA.Stock,
                                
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
                            InCluster = itemB.InCluster,
                            Image = itemB.Image,
                            Price = itemB.Price,
                            Stock = itemB.Stock,
                        },
                        J_Title = titulo,
                        J_Desc = desc,
                        Brand_Eq = marca,
                        Model_Eq = modelo,
                        Score = score
                    };

                    if (score >= 0.6)
                    {
                        _repo.SaveDetection(resultado); 
                        resultsRet.Add(resultadoDTO);
                    }
                   }
                }
            }
        }

        return resultsRet.Where(r => !_descartados.Contains(r.Item1.id) && !_descartados.Contains(r.Item2.id))
            .Distinct()
            .ToList();
    }

   
    public void DeleteDetection(DeteccionResultadoDTO result)
    {
       
        _descartados.Add(result.Item1.id);
        _descartados.Add(result.Item2.id);
    }

   
    
    public bool SearchIdInDetections(int id)
    {
        return _repo.SearchIdInDetections(id);
    }
    
  
    
 

    
    
}
