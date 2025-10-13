using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using Domain;
using Repository;

namespace Services;

public class DetecDuplicateService
{
    private readonly DeteccionDuplicado _detector = new();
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
                    // Supongamos que tu clase DeteccionDuplicado devuelve los scores individuales
                    var (titulo, desc, marca, modelo, score) = CalcularScore(items[i], items[j]);

                    var resultado = new DeteccionResultado
                    {
                        Catalogo = catalogo,
                        Item1 = items[i],
                        Item2 = items[j],
                        J_Titulo = titulo,
                        J_Desc = desc,
                        Marca_Eq = marca,
                        Modelo_Eq = modelo,
                        Score = score
                    };

                    if (resultado.Clasificacion != "Sin relación")
                    {
                        _repo.GuardarDeteccion(resultado);
                        resultados.Add(resultado);
                    }
                }
            }
        }

        return resultados;
    }

    private (double jTitulo, double jDesc, int marcaEq, int modeloEq, double score) CalcularScore(Item a, Item b)
    {
        // Tokenizamos título y descripción
        var titleTokensA = Tokenize(a?.Title);
        var titleTokensB = Tokenize(b?.Title);

        var descTokensA = Tokenize(a?.Description);
        var descTokensB = Tokenize(b?.Description);

        // Llamamos al método real de tu Domain.DeteccionDuplicado
        double jTitulo = _detector.JaccardSimilarity(titleTokensA, titleTokensB);
        double jDesc = _detector.JaccardSimilarity(descTokensA, descTokensB);

        // Igualdad de marca/modelo (case-insensitive, trim)
        int marcaEq = string.Equals(a?.Brand?.Trim(), b?.Brand?.Trim(), StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        int modeloEq = string.Equals(a?.Model?.Trim(), b?.Model?.Trim(), StringComparison.OrdinalIgnoreCase) ? 1 : 0;

        // Fórmula de score
        double score = 0.45 * jTitulo + 0.35 * jDesc + 0.10 * marcaEq + 0.10 * modeloEq;

        

        return (jTitulo, jDesc, marcaEq, modeloEq, score);
    }
    
    private List<string> Tokenize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return new List<string>();

        // Normalizar a minúsculas y quitar acentos
        text = text.ToLowerInvariant();
        text = RemoveDiacritics(text);

        // Separar por cualquier cosa que no sea letra/dígito (mejor que Split(' '))
        var tokens = Regex.Split(text, @"\W+")
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .ToList();

        return tokens;
    }

    private string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
    
    public void EliminarDeteccion(DeteccionResultado resultado)
    {
        _repo.EliminarDeteccion(resultado);
    }

    public List<DeteccionResultado> ObtenerDetecciones()
    {
        return _repo.ObtenerTodas();
    }
}
