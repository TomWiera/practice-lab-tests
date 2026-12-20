namespace PracticeLab.Testing.Core.TestData.Models;

public sealed record PersonalDetails(
    string FirstName,
    string LastName,
    string Pesel,
    string IdNumber,
    string Email,
    string Phone);

public sealed record EmploymentDetails(
    EmploymentType Type,
    string Employer,
    decimal MonthlyIncome,
    string BankAccount);

public sealed record LoanRequest(
    int Amount,
    int Months,
    string Product,
    LoanPurpose Purpose);

public sealed record LoanApplication(
    PersonalDetails Personal,
    EmploymentDetails Employment,
    LoanRequest Loan);

public sealed record CrmContact(
    string Name,
    string Email,
    string Company,
    string Phone,
    ContactStatus Status,
    int Value);

public sealed record BookingRequest(
    string FullName,
    string Email,
    DateOnly Date,
    int Guests);

public sealed record CheckoutDetails(
    string FullName,
    string Email,
    string Address,
    string CardNumber,
    string Expiry,
    string Cvv);

public sealed record IssueDraft(
    string Title,
    string Service,
    IssuePriority Priority);

public enum EmploymentType
{
    Employed,
    SelfEmployed,
    Contract,
    Retired,
}

public enum LoanPurpose
{
    Electronics,
    Furniture,
    Automotive,
    Medical,
    Other,
}

public enum ContactStatus
{
    Lead,
    Prospect,
    Customer,
    Churned,
}

public enum IssuePriority
{
    Critical,
    High,
    Medium,
    Low,
}

public sealed record TicketBuyer(
    IReadOnlyDictionary<string, string> NamesBySeat,
    string Email,
    string CardHolder);
