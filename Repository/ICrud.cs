namespace VetCarePro.Repository
{
    public interface ICrud<T> where T:class
    {
        string agregar(T entidad);
        string actualizar(T entidad);
        string eliminar(T entidad);
    }
}
