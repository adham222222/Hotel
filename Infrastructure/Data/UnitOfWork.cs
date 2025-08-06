using Data.Interfaces;
using System.Collections.Concurrent;

namespace Infrastructure.Data
{
	public class UnitOfWork(HotelDbContext ctx) : IUnitOfWork
	{

		private readonly ConcurrentDictionary<string, object> _repositories = new();

		public async Task<bool> CompleteAsync()
		{
			return await ctx.SaveChangesAsync() > 0;
		}

		public IGeneric<TEntity> genericRepository<TEntity>()
		{
			var type = typeof(TEntity).Name;

			return (IGeneric<TEntity>)_repositories.GetOrAdd(type, t =>
			{
				var repositoryType = typeof(GenericRepository<>).MakeGenericType(typeof(TEntity));
				return Activator.CreateInstance(repositoryType, ctx) ??
				throw new InvalidOperationException($"Can't Create repository {t}");
			});
		}
	}
}
