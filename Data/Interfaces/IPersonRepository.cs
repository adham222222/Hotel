using Data.Entities;
namespace Data.Interfaces
{
	public interface IPersonRepository
	{
		void AddPerson(Person person);
		void DeletePerson(int id);
		IReadOnlyList<Person> GetAllPersons(ISpecification<Person> spec);
		Person GetPersonById(int id);
		 Task<bool> SaveChanges();
		Person? GetPersonWithSpecification(ISpecification<Person> spec);

		TResult? GetPersonWithSelect<TResult>(ISpecification<Person, TResult> spec);
		bool? RemovePersonWithSpecification(ISpecification<Person> spec);

		Person GetByEmail(string Email);
	}
}
