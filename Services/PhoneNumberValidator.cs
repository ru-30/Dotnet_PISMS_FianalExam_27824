using System.Text.RegularExpressions;

namespace PISMS_Project.Services;

public static partial class PhoneNumberValidator
{
    [GeneratedRegex("^\\+250[0-9]{9}$")]
    private static partial Regex RwandaPhonePattern();

    public static bool IsValidRwandaPhone(string? phone) =>
        !string.IsNullOrWhiteSpace(phone) && RwandaPhonePattern().IsMatch(phone.Trim());
}
