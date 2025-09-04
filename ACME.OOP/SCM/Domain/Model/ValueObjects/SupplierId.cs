namespace ACME.OOP.SCM.Domain.Model.ValueObjects;

public record SupplierId
{
   public string Identifier { get; init; }
   /// <summary>
   ///  Creates a new instance of <see cref="SupplierId"/>
   /// </summary>
   /// <param name="identifier">The unique identifier for the supplier</param>
   /// <exception cref="ArgumentException">Thrown when the identifier is null or empty</exception>
   public SupplierId(string identifier)
   {
      if (string.IsNullOrWhiteSpace(identifier))
      
         throw new ArgumentException("SupplierId cannot be null or empty.", nameof(identifier));
      
      Identifier = identifier;
   }
}