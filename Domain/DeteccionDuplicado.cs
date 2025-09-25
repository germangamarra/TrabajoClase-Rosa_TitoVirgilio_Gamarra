namespace Domain;

public class DeteccionDuplicado
{
    public string NormaliceText(string text)
    {
        text = ConvertLowercase(text);
        //func remover tildes
        //func remplazar caracteres
        //func colapsar espacios
        
        return text;
    }
    public string ConvertLowercase(string text)
    {
        return text.ToLower();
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
    
    
}