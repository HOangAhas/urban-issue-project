using UrbanIssue.Application.Services;
using UrbanIssue.Infrastructure.Auth;

var tests = new List<(string Name, Action Body)>
{
    ("PasswordHasher verifies the original password", () =>
    {
        var hash = PasswordHasher.HashPassword("Admin123!");
        AssertTrue(PasswordHasher.VerifyPassword("Admin123!", hash), "Original password should verify.");
        AssertFalse(PasswordHasher.VerifyPassword("WrongPassword1!", hash), "Wrong password should not verify.");
    }),
    ("ReportRoutingPolicy maps infrastructure categories to departments", () =>
    {
        AssertEqual(4, ReportRoutingPolicy.GetDefaultDepartmentId(1), "Road issues should route to road maintenance.");
        AssertEqual(1, ReportRoutingPolicy.GetDefaultDepartmentId(2), "Lighting issues should route to lighting department.");
        AssertEqual(2, ReportRoutingPolicy.GetDefaultDepartmentId(5), "Manhole issues should route to drainage department.");
        AssertEqual(null, ReportRoutingPolicy.GetDefaultDepartmentId(999), "Unknown categories should remain manually assignable.");
    })
};

var failures = 0;
foreach (var test in tests)
{
    try
    {
        test.Body();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception ex)
    {
        failures++;
        Console.WriteLine($"FAIL {test.Name}: {ex.Message}");
    }
}

if (failures > 0)
{
    Environment.ExitCode = 1;
    Console.WriteLine($"{failures} service unit test(s) failed.");
}
else
{
    Console.WriteLine($"{tests.Count} service unit test(s) passed.");
}

static void AssertTrue(bool value, string message)
{
    if (!value) throw new InvalidOperationException(message);
}

static void AssertFalse(bool value, string message)
{
    if (value) throw new InvalidOperationException(message);
}

static void AssertEqual<T>(T expected, T actual, string message)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{message} Expected {expected}, got {actual}.");
    }
}
