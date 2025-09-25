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
        string cad = text;
        string[] tokens = cad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return new List<string>(tokens);
    }
    
    
}