namespace VetCarePro.Repository
{
    public interface IConsulta<T> where T:class
    {
        IEnumerable<T> listado();
        T buscar(int id);
    }
}
