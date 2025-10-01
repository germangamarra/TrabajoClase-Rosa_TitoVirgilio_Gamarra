namespace Domain;
using System.Text.RegularExpressions;
public class DeteccionDuplicado
{

    double T_alert = 0.60;  //Posible duplicado
    double T_dup   = 0.75;  //Duplicado sugerido
    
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
        result = result.Replace("á","a")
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

       
        return Regex.Replace(text, @"[^a-z0-9]", " ");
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
    
    
    
    public double JaccardSimilarity(List<string> tokensA, List<string> tokensB)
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

        if (normBrandA == normBrandB)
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
    
    
}