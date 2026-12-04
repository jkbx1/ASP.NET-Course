using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class BookFormViewModel : IValidatableObject
{   
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Tytuł jest wymagany")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Tytuł: 2–200 znaków")]
    [Display(Name = "Tytuł")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Numer ISBN jest wymagany")]
    [Isbn(RequireChecksum = true, ErrorMessage = "Niepoprawny format ISBN lub suma kontrolna")]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = "";

    [DataType(DataType.Date)]
    [NotInFuture]
    [Display(Name = "Data wydania")]
    public DateTime? PublicationDate { get; set; }

    [Range(1, 20000, ErrorMessage = "Liczba stron musi wynosić od 1 do 20000")]
    [Display(Name = "Liczba stron")]
    public int NumPages { get; set; } = 100;

    [Range(0.01, 10000, ErrorMessage = "Cena musi być dodatnia i nie większa niż 10000 zł")]
    [Display(Name = "Cena")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Autor jest wymagany")]
    [Display(Name = "Autor")]
    public string Author { get; set; } = "";

    // Zad 1 samodzielne kod wydawcy w formacie ABC-1234
    [RegularExpression(@"^[A-Z]{3}-\d{4}$",
        ErrorMessage = "Kod wydawcy musi mieć format XXX-0000 (3 wielkie litery, myślnik, 4 cyfry)")]
    [Display(Name = "Kod wydawcy")]
    public string? PublisherCode { get; set; }

    // Zad 2 samodzielne  walidacja wielopolowa IValidatableObject
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PublicationDate.HasValue && PublicationDate.Value.Year < 1900 && Price > 100m)
        {
            yield return new ValidationResult(
                "Książka wydana przed 1900 rokiem nie może kosztować więcej niż 100 zł.",
                new[] { nameof(Price) }
            );
        }
    }
}