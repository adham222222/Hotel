using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
	public class GenericRepository<T>(HotelDbContext ctx) : IGeneric<T> where T : BaseEntity
	{
		public void Add(T entity)
		{
			ctx.Set<T>().Add(entity);
			ctx.SaveChanges();
		}

		public void Delete(int id)
		{
			var entity = ctx.Set<T>().Where(a => a.Id == id).FirstOrDefault();

			if (entity == null)
				throw new Exception();

			    ctx.Set<T>().Remove(entity);
			    ctx.SaveChanges();
		}

		public IReadOnlyList<T> GetAll(ISpecification<T> spec)
		{
			return ApplySpecification(spec).ToList();
		}

		public T? GetByID(int id)
		{
			    return ctx.Set<T>().Find(id); 
		}

		public void SaveChanges()
		{
			    ctx.SaveChanges();
		}

		public void Update(T entity)
		{	
			ctx.Set<T>().Attach(entity);
			ctx.Set<T>().Entry(entity).State = EntityState.Modified;
			    ctx.SaveChanges();
		}

		public T? GetItemWithSpecification(ISpecification<T> spec)
		{
			return ApplySpecification(spec).FirstOrDefault();
		}


		public TResult? GetItemWithSelect<TResult>(ISpecification<T,TResult> spec)
		{
			return ApplySpecification(spec).FirstOrDefault();	
		}

		public IQueryable<T> ApplySpecification(ISpecification<T> spec)
		{
			return SpecificationEvaluator<T>.GetQuery(ctx.Set<T>().AsQueryable(), spec);
		}
		private IQueryable<TResult> ApplySpecification<TResult>(ISpecification<T, TResult> spec)
		{
			return SpecificationEvaluator<T>.GetQuery<T,TResult>(ctx.Set<T>().AsQueryable(), spec);
		}
		public bool? RemoveItemWithSpecification(ISpecification<T> spec)
		{
			var item = GetItemWithSpecification(spec);
			if (item == null)  return null;
			   ctx.Set<T>().Remove(item);
			ctx.SaveChanges();
			   return true;
		}
	}
}
