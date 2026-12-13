namespace Mini_School.Interfaces
{
    public interface IGenaricRepo<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? Get(int id);
        int Add(T  item);
        int Update(T item);
        int Delete(T item);
   
    }
}
