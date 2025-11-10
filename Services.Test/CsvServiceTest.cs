using System.Text;
using Repository;
using Repository.Tests.ContextFactory;
using Services;

namespace Services.Test;

[TestClass]
public class CsvServiceTest
{
    private CatalogService _catalogService;
    private CsvService _csvService;
    private SqlContext sqlContext;

    [TestInitialize]
    public void Setup()
    {
        sqlContext = SqlContextFactory.CreateInMemoryContext();
        _catalogService = new CatalogService(new CatalogRepository(sqlContext), new AuditService(), new SessionManager());
        _csvService = new CsvService(_catalogService);
    }

    private Stream CreateCsvStream(string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        return new MemoryStream(bytes);
    }

    [TestMethod]
    public async Task ImportCsvAsync_ShouldImportCorrectlyAValidCsv()
    {
        // Arrange
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,Monitor LG,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,
2,Mouse Logitech,Logitech,M185,Mouse inalámbrico,Periféricos,Electrónica,29.99,8,";

        using var stream = CreateCsvStream(csv);

        // Act
        var items = await _csvService.ImportCsvAsync(stream);

        // Assert
        Assert.AreEqual(2, items.Count);
        Assert.AreEqual("Monitor LG", items[0].Title);
        Assert.AreEqual("Mouse Logitech", items[1].Title);
        Assert.AreEqual(459.99, items[0].Price);
        Assert.AreEqual(29.99, items[1].Price);
        Assert.AreEqual(5, items[0].Stock);
        Assert.AreEqual(8, items[1].Stock);

        var catalog = _catalogService.GetCatalogByTitleEntity("Electrónica");
        Assert.IsNotNull(catalog);
        Assert.AreEqual(2, catalog.Items.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(System.Exception))]
    public async Task ImportCsvAsync_ShouldFailIfInvalidHeaders()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo
1,Monitor LG,LG,M24,Monitor FullHD,Periféricos,Electrónica";

        using var stream = CreateCsvStream(csv);

        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    [ExpectedException(typeof(System.Exception))]
    public async Task ImportCsvAsync_ShouldFailIfRequiredFieldIsEmpty()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,";

        using var stream = CreateCsvStream(csv);

        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    [ExpectedException(typeof(System.Exception))]
    public async Task ImportCsvAsync_ShouldFailIfDuplicateId()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,Monitor LG,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,
1,Mouse Logitech,Logitech,M185,Mouse inalámbrico,Periféricos,Electrónica,29.99,8,";

        using var stream = CreateCsvStream(csv);

        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    public async Task ImportCsvAsync_ShouldCreateCatalogIfItDoesNotExist()
    {
        // Arrange
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,Monitor LG,LG,M24,Monitor FullHD,Periféricos,NuevoCatalogo,459.99,5,";

        using var stream = CreateCsvStream(csv);

        // Act
        var items = await _csvService.ImportCsvAsync(stream);

        // Assert
        var catalog = _catalogService.GetCatalogByTitleEntity("NuevoCatalogo");
        Assert.IsNotNull(catalog);
        Assert.AreEqual("NuevoCatalogo", catalog.Title);
        Assert.AreEqual(1, catalog.Items.Count);
        Assert.AreEqual(items[0], catalog.Items[0]);
    }
    [TestMethod]
    public async Task ImportCsvAsync_ShouldImportEvenWithMoreThan15Items()
    {
        // Arrange
        var sb = new StringBuilder();
        sb.AppendLine("id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen");
        var sharedCatalog = "CatalogoCompartido";
        for (int i = 1; i <= 16; i++)
        {
            // id vacío para que el servicio asigne Ids automáticamente y evitar duplicados/tracking
            sb.AppendLine($",Item{i},Marca{i},M{i},Descripcion{i},Categoria{i},{sharedCatalog},10.0,5,");
        }

        using var stream = CreateCsvStream(sb.ToString());

        // Act
        var items = await _csvService.ImportCsvAsync(stream);

        // Assert
        Assert.AreEqual(16, items.Count);
        Assert.IsTrue(items.All(it => it.Id > 0));

        var catalog = _catalogService.GetCatalogByTitleEntity(sharedCatalog);
        Assert.IsNotNull(catalog);
        Assert.AreEqual(16, catalog.Items.Count);
    }



   
    // csharp
    [TestMethod]
    public async Task ImportCsvAsync_ShouldAutomaticallyAssignIdsIfNotProvided()
    {
        // Arrange
        string csv =
            @"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
,Monitor LG,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,
,Mouse Logitech,Logitech,M185,Mouse inalámbrico,Periféricos,Electrónica,29.99,8,";

        using var stream = CreateCsvStream(csv);

        // Act
        var items = await _csvService.ImportCsvAsync(stream);

        // Assert
        Assert.AreEqual(2, items.Count);

        Assert.AreEqual(2, items[0].Id);
        Assert.AreEqual(3, items[1].Id);
    }


}
