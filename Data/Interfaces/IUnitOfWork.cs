namespace Data.Interfaces
{
	public interface IUnitOfWork
	{
		IGeneric<TEntity> genericRepository<TEntity>();

		Task<bool> CompleteAsync();
	}
}
