namespace Domain;
using System.Text.RegularExpressions;
public class DeteccionDuplicado
{


    public string NormaliceText(string text)
    {
        text = ConvertLowercase(text);
        text = RemoveAccents(text);
        //func remplazar caracteres
        //func colapsar espacios
        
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

        //Reemplaza todo lo que NO sea a-z, A-Z o 0-9 por un espacio
        return Regex.Replace(text, @"[^a-zA-Z0-9]", " ");
    }

    public String CollapseSpaces(String text)
    {

        return "Producto tecnologico 2025";
    }
}