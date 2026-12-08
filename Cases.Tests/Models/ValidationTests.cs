using System.ComponentModel.DataAnnotations;
using Cases.Web.Models;

namespace Cases.Tests.Models;

public class ValidationTests
{
    private static List<ValidationResult> Check(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("  ", false)]
    [InlineData("ab", false)]
    [InlineData("abc", true)]
    public void Case_Title_Length(string title, bool isValid)
    {
        Assert.Equal(isValid, Check(new Case { Title = title }).Count == 0);
    }

    [Fact]
    public void Case_TitleOver150_IsInvalid()
    {
        Assert.NotEmpty(Check(new Case { Title = new string('а', 151) }));
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Detective_Experience_Range(int years, bool isValid)
    {
        var model = new Detective { Name = "Іван Петров", Rank = "Детектив", Experience = years };

        Assert.Equal(isValid, Check(model).Count == 0);
    }

    [Fact]
    public void Detective_WithoutRank_IsInvalid()
    {
        Assert.NotEmpty(Check(new Detective { Name = "Іван Петров", Rank = "" }));
    }

    [Theory]
    [InlineData("+380501234567", true)]
    [InlineData("050 123 45 67", true)]
    [InlineData("abc", false)]
    [InlineData("123", false)]
    public void Witness_Phone_Format(string phone, bool isValid)
    {
        var model = new Witness { Name = "Марія", Statement = "Бачила", Phone = phone };

        Assert.Equal(isValid, Check(model).Count == 0);
    }

    [Fact]
    public void Witness_WithoutStatement_IsInvalid()
    {
        Assert.NotEmpty(Check(new Witness { Name = "Марія", Statement = "" }));
    }

    [Theory]
    [InlineData(CaseStatus.Open, "Відкрита")]
    [InlineData(CaseStatus.InProgress, "У розслідуванні")]
    [InlineData(CaseStatus.Closed, "Закрита")]
    public void CaseStatus_Title(CaseStatus status, string expected)
    {
        Assert.Equal(expected, status.Title());
    }
}
