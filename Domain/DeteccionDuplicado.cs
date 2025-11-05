namespace Domain;
using System.Text.RegularExpressions;

public class DeteccionDuplicado
{
    public DeteccionDuplicado() { }
    double T_alert = 0.60; //Posible duplicado
    double T_dup = 0.75; //Duplicado sugerido

    public string NormaliceText(string text)
    {
        text = ConvertLowercase(text);
        text = RemoveAccents(text);
        text = ReplaceNonAlphanumeric(text);
        text = CollapseSpaces(text);
        return text;
    }

    public string ConvertLowercase(string text)
    {
        return text.ToLower();
    }

    public string RemoveAccents(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        string result = text;

        //Remplazo todas las vocales minusculas
        result = result.Replace("á", "a")
            .Replace("é", "e")
            .Replace("í", "i")
            .Replace("ó", "o")
            .Replace("ú", "u");
        // Vocales mayúsculas, teoricamente paso por "ConvertLowercase" entonces no deberia haber mayusculas
        result = result.Replace("Á", "A")
            .Replace("É", "E")
            .Replace("Í", "I")
            .Replace("Ó", "O")
            .Replace("Ú", "U");

        return result;
    }

    public String ReplaceNonAlphanumeric(String text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // Solo reemplaza los caracteres no alfanuméricos
        var result = Regex.Replace(text, @"[^a-zA-Z0-9]", " ");
        return result.TrimStart(); // Elimina espacios al inicio
    }


    public String CollapseSpaces(String text)
    {

        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // Reemplaza varios espacios seguidos por uno solo
        string result = Regex.Replace(text, @"\s+", " ");

        // Quita espacios al principio y al final
        return result.Trim();
    }


    public List<string> TokenizeText(string text)
    {
        var tokens = SplitBySpaces(text);
        return RemoveShortTokens(tokens);
    }

    public List<string> SplitBySpaces(string text)
    {
        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    public List<string> RemoveShortTokens(List<string> tokens)
    {
        return tokens.Where(t => t.Length > 1).ToList();
    }



    public double JaccardSimilarity(List<string> tokensA , List<string> tokensB)
    {
        if (tokensA.Count == 0 && tokensB.Count == 0)
            return 0;

        var intersection = tokensA.Intersect(tokensB).Count();

        var union = tokensA.Union(tokensB).Count();

        if (union == 0)
            return 0;

        return (double)intersection / union;
    }

    public int BrandSimilarity(string brandA, string brandB)
    {
        if (string.IsNullOrWhiteSpace(brandA) || string.IsNullOrWhiteSpace(brandB))
            return 0;

        var normBrandA = NormaliceText(brandA);
        var normBrandB = NormaliceText(brandB);

        if (normBrandA == normBrandB || normBrandA.Contains(normBrandB) || normBrandB.Contains(normBrandA))
            return 1;

        return 0;
    }


    public int ModelSimilarity(string ModelA, string ModelB)
    {
        if (string.IsNullOrWhiteSpace(ModelA) || string.IsNullOrWhiteSpace(ModelB))
            return 0;

        var normModelA = NormaliceText(ModelA);
        var normModelB = NormaliceText(ModelB);

        if (normModelA == normModelB)
            return 1;

        return 0;
    }



    public double ScoreItems(double jaccardTitle, double jaccardDesc, int EqBrand, int EqModel)
    {
        return 0.45 * jaccardTitle
               + 0.35 * jaccardDesc
               + 0.10 * EqBrand
               + 0.10 * EqModel;
    }

    public string Umbrales(double score)
    {
        if (score >= T_alert && score < T_dup) return "Posible duplicado";
        else if (score >= T_dup) return "Duplicado sugerido";
        else return null;
    }

    public (Item, Item, string , double , double, int, int, double ) DeteccionDuplicados(Item item1, Item item2)
    {
        // Paso 1: Normalización
        var normTitle1 = NormaliceText(item1.Title);
        var normDesc1 = NormaliceText(item1.Description);
        var normTitle2 = NormaliceText(item2.Title);
        var normDesc2 = NormaliceText(item2.Description);

        // Paso 2: Tokenización
        var tokensTitle1 = TokenizeText(normTitle1);
        var tokensDesc1 = TokenizeText(normDesc1);
        var tokensTitle2 = TokenizeText(normTitle2);
        var tokensDesc2 = TokenizeText(normDesc2);

        // Paso 3: Similitudes
        double jaccardTitle = JaccardSimilarity(tokensTitle1, tokensTitle2);
        double jaccardDesc = JaccardSimilarity(tokensDesc1, tokensDesc2);
        int eqBrand = BrandSimilarity(item1.Brand, item2.Brand);
        int eqModel = ModelSimilarity(item1.Model, item2.Model);

        // Paso 4: Score combinado
        double score = ScoreItems(jaccardTitle, jaccardDesc, eqBrand, eqModel);

        // Paso 5: Umbral
        string resultado = Umbrales(score);

        // Retorno de ítems y resultado
        return (item1, item2, resultado, jaccardTitle, jaccardDesc, eqBrand, eqModel, score);
    }
    

}