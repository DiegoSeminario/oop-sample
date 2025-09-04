using ACME.OOP.SCM.Domain.Model.ValueObjects;
namespace ACME.OOP.SCM.Domain.Model.Aggregates;
/// <summary>
///   Represents a supplier aggregate in the supply chain management bounded context.
/// </summary>
/// <param name="identifier">The unique identifier for the supplier</param>
/// <param name="name">The name of the supplier</param>
/// <param name="address">The see  </param>

public class Supplier(string identifier, string name, Address address)
{
   public string Identifier { get; } = identifier;
   public string Name { get; } = name;
   public Address Address { get; } = address;
}