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
    
    private string ConvertLowercase(string text)
    {
        return text.ToLower();
    }
}