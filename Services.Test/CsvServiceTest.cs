using System.Text;
using Repository;
using Repository.Tests.ContextFactory;

namespace Services.Test;

[TestClass]
public class CsvServiceTest
{
    private CsvService _csvService;
    private CatalogRepository _catalogRepository;
    private SqlContext _context;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextFactory.CreateInMemoryContext();
        _catalogRepository = new CatalogRepository(_context);
        _csvService = new CsvService(_catalogRepository);
        
    }

    private Stream CreateStream(string content) => new MemoryStream(Encoding.UTF8.GetBytes(content));

    [TestMethod]
    public async Task ImportCsvAsync_ValidCsv_ShouldImportItems()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,Monitor LG,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,
2,Mouse Logitech,Logitech,M185,Mouse inalámbrico,Periféricos,Electrónica,29.99,8,";

        using var stream = CreateStream(csv);
        var items = await _csvService.ImportCsvAsync(stream);

        Assert.AreEqual(2, items.Count);
        Assert.AreEqual("Monitor LG", items[0].Title);
        Assert.AreEqual("Mouse Logitech", items[1].Title);

        var catalog = _catalogRepository.FindByTitle("Electrónica");
        Assert.IsNotNull(catalog);
        Assert.AreEqual(2, catalog.Items.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(System.Exception))]
    public async Task ImportCsvAsync_ShouldFail_InvalidHeader()
    {
        string csv = "id,titulo,categoria\n1,Algo,Cat";
        using var stream = CreateStream(csv);
        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    [ExpectedException(typeof(Exception))]
    public async Task ImportCsvAsync_ShouldFail_EmptyTitle()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,";
        using var stream = CreateStream(csv);
        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    [ExpectedException(typeof(System.Exception))]
    public async Task ImportCsvAsync_ShouldFail_DuplicateId()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,Monitor LG,LG,M24,Monitor FullHD,Periféricos,Electrónica,459.99,5,
1,Mouse Logitech,Logitech,M185,Mouse inalámbrico,Periféricos,Electrónica,29.99,8,";
        using var stream = CreateStream(csv);
        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    public async Task ImportCsvAsync_ShouldAssignSequentialIds_WhenEmpty()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
,ItemA,BrandA,ModelA,DescA,CatA,Electrónica,10,1,
,ItemB,BrandB,ModelB,DescB,CatB,Electrónica,12,1,";

        using var stream = CreateStream(csv);
        var items = await _csvService.ImportCsvAsync(stream);

        Assert.AreEqual(2, items.Count);
        Assert.IsTrue(items[0].Id > 0);
        Assert.AreEqual(items[0].Id + 1, items[1].Id);
    }

    [TestMethod]
    [ExpectedException(typeof(System.Exception))]
    public async Task ImportCsvAsync_ShouldFail_MoreThan15Items()
    {
        var sb = new StringBuilder();
        sb.AppendLine("id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen");
        for (int i = 0; i < 16; i++)
            sb.AppendLine($",Item{i},Brand{i},M{i},Desc{i},Cat{i},CatCSV,10,1,");

        using var stream = CreateStream(sb.ToString());
        await _csvService.ImportCsvAsync(stream);
    }

    [TestMethod]
    public async Task ImportCsvAsync_ShouldCreateCatalogIfNotExist()
    {
        string csv =
@"id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen
1,Producto1,Marca,Modelo,Desc,Cat,NuevoCat,100,2,";

        using var stream = CreateStream(csv);
        await _csvService.ImportCsvAsync(stream);

        var catalog = _catalogRepository.FindByTitle("NuevoCat");
        Assert.IsNotNull(catalog);
        Assert.AreEqual("NuevoCat", catalog.Title);
        Assert.AreEqual(1, catalog.Items.Count);
    }
}