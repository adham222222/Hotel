namespace Data.Interfaces
{
	public interface IGeneric<T> 
	{
		void Add(T entity);

		void Update(T person);

		void Delete(int id);

		IReadOnlyList<T> GetAll(ISpecification<T> spec);

		T GetByID(int id);

		void SaveChanges();

		T? GetItemWithSpecification(ISpecification<T> spec);
        
		TResult? GetItemWithSelect<TResult>(ISpecification<T,TResult> spec);

		bool? RemoveItemWithSpecification(ISpecification<T> spec);
	}
}
