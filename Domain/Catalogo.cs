namespace Domain;

public class Catalogo
{
    private string _titulo;
    private string _descripcion;

    public string titulo
    {
        get => _titulo;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("El título no puede estar vacío.");

            if (value.Length > 120)
                throw new ArgumentException("El título debe tener entre 1 y 120 caracteres.");

            _titulo = value;
        }
    }

    public string descripcion
    {
        get => _descripcion;
        set
        {
            if (value !=null && value.Length > 400)
                throw new ArgumentException("La descripción debe de tener entre 1 y 400 caracteres.");
            _descripcion = value;
        }
    }

   
    
    
}