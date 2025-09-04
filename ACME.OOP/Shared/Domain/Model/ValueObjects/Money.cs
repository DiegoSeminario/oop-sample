namespace ACME.OOP.Shared.Domain.Model.ValueObjects;

public record Money
{
   public decimal Amount { get; init; }
   public string Currency { get; init; }
   //// <summary>
   /// Creates a new instance of the <see cref="Money"/> Value Object.
   /// 
   /// </summary>
   /// <param name="amount">the monetary amount </param>
   /// <exception cref="ArgumentException">Thrown when currency code is invalid.</exception>
   
   public Money (decimal amount, string currency)
   {
     if(string.IsNullOrWhiteSpace(currency)||currency.Length != 3)
         throw new ArgumentException("Currency must be a valid 3-letter ISO code", nameof(currency));
     Amount = amount;
     Currency = currency;
   }
   /// <summary>
   /// Returns a string representation of the monetary value.
   /// </summary>
   /// <returns>A string in the format "Amount Currency"</returns>
   public override string ToString() => $"{Amount} {Currency}";
}