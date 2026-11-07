using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BookStore.Web.Models;

public class NotInFutureAttribute : ValidationAttribute
{
    public NotInFutureAttribute() => ErrorMessage = "Data nie może być z przyszłości";
    public override bool IsValid(object? value) => value is not DateTime d || d.Date <= DateTime.Today;
}

public class IsbnAttribute : ValidationAttribute
{
    public bool RequireChecksum { get; set; } = false;

    public IsbnAttribute() => ErrorMessage = "Niepoprawny format numeru ISBN";

    public override bool IsValid(object? value)
    {
        if (value is not string raw || string.IsNullOrWhiteSpace(raw))
            return true;

        var clean = Regex.Replace(raw, @"[-\s]", "");

        if (!Regex.IsMatch(clean, @"^(\d{10}|\d{13})$"))
            return false;

        if (RequireChecksum && clean.Length == 13)
        {
            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                int digit = clean[i] - '0';
                sum += (i % 2 == 0) ? digit : digit * 3;
            }
            int checkDigit = (10 - (sum % 10)) % 10;
            return (clean[12] - '0') == checkDigit;
        }

        return true;
    }
}