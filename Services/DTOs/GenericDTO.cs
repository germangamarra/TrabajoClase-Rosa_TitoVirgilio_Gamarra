namespace Services.DTOs;

public interface GenericDTO<T> {
    public abstract T ToEntity();
    
}