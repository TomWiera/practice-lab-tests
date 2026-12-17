using NUnit.Framework;

namespace PracticeLab.Testing.Core.Scenarios;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ScenarioAttribute(string id) : PropertyAttribute(PropertyName, id)
{
    public const string PropertyName = "Scenario";

    public string Id { get; } = id;
}
