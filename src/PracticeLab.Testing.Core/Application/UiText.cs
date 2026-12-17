namespace PracticeLab.Testing.Core.Application;

public static class UiText
{
    public static class Shop
    {
        public const string OrderPlaced = "Order placed successfully! Thank you for your purchase.";
    }

    public static class Installment
    {
        public const string InvalidPesel = "PESEL must be 11 digits";
        public const string InvalidEmail = "Invalid email address";
        public const string SubmittedTitle = "Application Submitted!";
    }

    public static class Booking
    {
        public const string Confirmed = "Booking confirmed. This state is ready to verify in an automated test.";
        public const string NameTooShort = "Enter at least 2 characters.";
        public const string DateInPast = "Choose today or a future date.";
        public const string FormHasErrors = "Choose a date and at least one guest before continuing.";
    }

    public static class QualityOperations
    {
        public const string TitleTooShort = "Enter at least 8 characters.";
        public const string StatusOpen = "Open";
        public const string StatusResolved = "Resolved";
        public const string Unassigned = "Unassigned";
        public const string MarkResolved = "Mark resolved";
    }

    public static class Validators
    {
        public const string ValidPesel = "Valid PESEL number";
        public const string ValidNip = "Valid NIP number";
        public const string ValidRegon = "Valid REGON number";
        public const string ChecksumMismatchPrefix = "Checksum mismatch";
    }
}
