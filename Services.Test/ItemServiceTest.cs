using Domain;

namespace Services.Test;
using Services;
using Repository;

[TestClass]
public class ItemServiceTest
{
    

    [TestMethod]
    public void CreateItem_ShouldAddToRepository()
    {
        
        
        var catalog = new Catalog("Catálogo Principal", "MarcaX");
        var repo = new DeteccionRepository();
        var duplicateService = new DetecDuplicateService(repo);
        var auditService = new AuditService();
        var session = new SessionManager();

        
        var service = new ItemService(duplicateService, auditService, session);
        string title = "Smartwatch";
        string brand = "FitTech";
        string model = "FT100";
        string description = "Reloj inteligente con GPS";
        string category = "Tecnología";
        
        service.CreateItem(title, brand, model, description, category, catalog);
        var items = service.GetAllItems(catalog);            
        Assert.AreEqual(1, items.Count);            
        Assert.AreEqual("Smartwatch", items[0].Title);
        
    }

    [TestMethod]
    public void GetItemById_ShouldReturnCorrectItem()
    {
        // Arrange
        var catalog = new Catalog("Catálogo Principal", "MarcaX");
    
        // 🔹 Crear dependencias requeridas
        var repo = new DeteccionRepository();
        var duplicateService = new DetecDuplicateService(repo);
        var auditService = new AuditService();
        var session = new SessionManager();

        // 🔹 Crear instancia del servicio principal
        var service = new ItemService(duplicateService, auditService, session);
    
        var item = new Item
        {
            Title = "Auriculares",
            Brand = "SoundPro",
            Model = "Auriculares",
            Description = "Auriculares con cancelacion",
            Category = "Audio"
        };

        // Act
        service.AddItemOnCatalog(catalog, item, "test-user");
        var foundItem = service.GetItemById(catalog, item.Id);
    
        // Assert
        Assert.IsNotNull(foundItem, "El ítem no debería ser nulo");
        Assert.AreEqual(item.Id, foundItem.Id, "El ID del ítem encontrado no coincide");
        Assert.AreEqual("Auriculares", foundItem.Title, "El título del ítem no coincide");
    }
    
}





    