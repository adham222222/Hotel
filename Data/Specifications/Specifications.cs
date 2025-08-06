using Data.Interfaces;
using System.Linq.Expressions;

namespace Data.Specifications
{
	public class Specification<T>(Expression<Func<T, bool>>? criteria) : ISpecification<T> 
	{
		public Expression<Func<T, bool>>? Criteria => criteria;

		public Expression<Func<T, object>>? OrderBy { get;  set; }

		public Expression<Func<T, object>>? OrderByDescending { get ;    set; }
		public List<Expression<Func<T, object>>>? Include { get; set ; }

		public IQueryable<T>? ApplyCriteria(IQueryable<T> query)
		{
			if (criteria != null)
			{
				query = query.Where(criteria);
			}
			return query;
		}

		public void AddOrderBy(Expression<Func<T, object>>? orderby)
		{
			OrderBy = orderby;

		}
		public void AddOrderByDescending(Expression<Func<T, object>>? orderbydescending)
		{
			OrderByDescending = orderbydescending;
		}

		public void AddInclude(List<Expression<Func<T,object>>>? include)
		{
			Include = include;
		}
	}

	public class Specification<T, TResult>(Expression<Func<T, bool>>? criteria) :
    Specification<T>(criteria), ISpecification<T, TResult>
	{
		protected Specification() : this(null!) { }
		public Expression<Func<T, TResult>>? Select { get;  set; }
		protected void AddSelect(Expression<Func<T, TResult>> expression)
		{
			Select = expression;
		}
	}






}
