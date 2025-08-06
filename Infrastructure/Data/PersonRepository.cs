using Data.Entities;
using Data.Interfaces;

namespace Infrastructure.Data
{
	public class PersonRepository(HotelDbContext _ctx) : IPersonRepository
	{
		public void AddPerson(Person person)
		{
			try
			{
				_ctx.Add(person);
			}
			catch (Exception ex)
			{
				throw new Exception("An error occurred while adding the person.", ex);
			}
		}

		public void DeletePerson(int id)
		{
			try
			{
				_ctx.Remove(id);
			}
			catch(Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		public IReadOnlyList<Person> GetAllPersons(ISpecification<Person> spec)
		{
			return _ctx.Set<Person>().Where(spec.Criteria).ToList();
		}

		public Person GetPersonById(int id)
		{
			return _ctx.Set<Person>().Find(id) ?? throw new KeyNotFoundException($"Person with ID {id} not found.");
		}

		public TResult? GetPersonWithSelect<TResult>(ISpecification<Person, TResult> spec)
		{
			return _ctx.Set<Person>()
				.Where(spec.Criteria)
				.Select(spec.Select)
				.FirstOrDefault();
		}

		public Person? GetPersonWithSpecification(ISpecification<Person> spec)
		{
			return _ctx.Set<Person>().Where(spec.Criteria).FirstOrDefault();
		}

		public bool? RemovePersonWithSpecification(ISpecification<Person> spec)
		{
			var item = _ctx.Set<Person>()
				.Where(spec.Criteria);

			if (!item.Any())
				throw new ArgumentNullException(nameof(Person));

			_ctx.Set<Person>().Remove(item.ElementAt(0));

			return true;
		}

		public async Task<bool> SaveChanges()
		{
			return  await _ctx.SaveChangesAsync() > 0;
		}

		public Person? GetByEmail(string Email)
		{
			return _ctx.Set<Person>().Where(x => x.Email == Email).FirstOrDefault();
		}
	}
}
