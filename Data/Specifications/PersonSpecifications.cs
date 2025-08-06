using Data.Entities;

namespace Data.Specifications
{
	public class PersonSpecifications : Specification<Person>
	{
		    public PersonSpecifications(string? Name) : base
			(
			x => x.FirstName == Name || string.IsNullOrWhiteSpace(Name)
			)
		
		    { }

	}
}
