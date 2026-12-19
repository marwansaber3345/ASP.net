namespace FirstASP.Repositories.Base
{
    public interface IRepositories<T> where T:class
    {
        public T FindByid(int id);
        public IEnumerable<T> FindAll();

        public Task<T> FindByidAsync(int id);
        public Task<IEnumerable<T>> FindAllAsync();
    }
}
