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

    public static class TicketRush
    {
        public const string Level = "Expert";
        public const string LastMinute = "Less than a minute left to finish your order.";
        public const string ExpiredTitle = "Your hold has expired";
        public const string MaxSeats = "You can hold up to 6 seats.";
        public const string GroupDiscount = "Group discount (4+ tickets)";
        public const string UnknownCode = "Unknown promo code.";
        public const string EarlyBirdExpired = "This code expired on 21 Oct 2027.";
        public const string TesterMinimum = "TESTER needs tickets worth at least 200.00 zł.";
        public const string OnceUsed = "ONCE has already been used in this browser.";
        public const string GroupIsBetter = "The group discount is bigger, so it is applied instead.";
        public const string NameTooShort = "Enter at least 2 characters.";
        public const string NameDuplicate = "Each ticket needs a different name.";
        public const string EmailInvalid = "Enter a valid email address.";
        public const string EmailMismatch = "Email addresses do not match.";
        public const string CardInvalid = "Card number is not valid.";
        public const string ExpiryInvalid = "Enter the expiry date as MM/YY.";
        public const string CardExpired = "This card has expired.";
        public const string CvcInvalid = "Enter the 3-digit security code.";
        public const string HolderInvalid = "Enter the name on the card.";
        public const string CardDeclined = "Your card was declined. Try another card.";
        public const string PaymentLocked = "Too many incorrect codes. The payment was declined.";
        public const string ChallengeCode = "123456";
        public const string DeclinedCard = "4000000000000002";

        public static string SeatTaken(string seatId) => $"Seat {seatId} was taken by someone else a moment ago.";

        public static string SeatNotReached(string seatId) => $"Could not reach the box office. Seat {seatId} is not reserved.";

        public static string PromoLine(string code) => $"Promo {code}";

        public static string PromoApplied(string code) => $"{code} applied.";

        public static string WrongCode(int attemptsLeft) => $"Incorrect code. {attemptsLeft} attempts left.";
    }

    public static class Validators
    {
        public const string ValidPesel = "Valid PESEL number";
        public const string ValidNip = "Valid NIP number";
        public const string ValidRegon = "Valid REGON number";
        public const string ChecksumMismatchPrefix = "Checksum mismatch";
    }
}
