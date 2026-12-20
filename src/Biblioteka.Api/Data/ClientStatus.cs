// Szufladka na klasy opisujące dane biblioteki.
namespace Biblioteka.Api.Data;

/// <summary>
/// Po co: status klienta. Im lepszy status, tym więcej książek można mieć wypożyczonych naraz.
/// </summary>
/// <remarks>
/// Gdzie i w jakim celu: zapisany przy koncie klienta (<see cref="Account.Status"/>) i wypisany w JWT.
/// Liczbę książek dla każdego statusu podaje <see cref="Books.LoanLimits"/>.
/// </remarks>
public enum ClientStatus
{
    /// <summary>Brązowy. Dostaje go każdy nowy klient.</summary>
    Bronze,

    /// <summary>Srebrny.</summary>
    Silver,

    /// <summary>Złoty.</summary>
    Gold,

    /// <summary>Platynowy, najlepszy.</summary>
    Platinum
}
