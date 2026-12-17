using PracticeLab.Testing.Core.TestData.Models;

namespace PracticeLab.Testing.Core.Application;

public static class FormValues
{
    public static string Of(EmploymentType type) => type switch
    {
        EmploymentType.Employed => "employed",
        EmploymentType.SelfEmployed => "self-employed",
        EmploymentType.Contract => "contract",
        EmploymentType.Retired => "retired",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    public static string Of(LoanPurpose purpose) => purpose.ToString().ToLowerInvariant();

    public static string Of(ContactStatus status) => status.ToString().ToLowerInvariant();

    public static string Of(IssuePriority priority) => priority.ToString().ToLowerInvariant();
}
