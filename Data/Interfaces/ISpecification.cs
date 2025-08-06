using System.Linq.Expressions;

namespace Data.Interfaces
{
	public interface ISpecification<T>
	{
		Expression<Func<T,bool>>? Criteria { get;  }
		Expression<Func<T,object>>? OrderBy { get; set; }
		Expression<Func<T,object>>? OrderByDescending { get; set; }

		List<Expression<Func<T,object>>>? Include { get; set; } 

	}


	public interface ISpecification<T, TResult> : ISpecification<T>
	{
		Expression<Func<T, TResult>>? Select { get; set; }
	}
}
