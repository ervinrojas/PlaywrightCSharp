using System;

namespace PlaywrightTests.Utilities;

public static class Config
{
    public static string BaseUrl = GetEnvironmentVariable("ENV_URL", "https://opensource-demo.orangehrmlive.com");
    public static string AdminUser = GetEnvironmentVariable("ENV_USER", "Admin");
    public static string AdminPassword = GetEnvironmentVariable("ENV_PASSWORD", "admin123");
    public static string EmployeeUser = GetEnvironmentVariable("ENV_EMPLOYEE_USER", "Employee");
    public static string EmployeePassword = GetEnvironmentVariable("ENV_EMPLOYEE_PASSWORD", "employee123");

    private static string GetEnvironmentVariable(string variableName, string defaultValue = "")
    {
        var value = Environment.GetEnvironmentVariable(variableName);
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }
    public static string CurrentEnvironment => GetEnvironmentVariable("ENV_NAME", "QA-Local");
}