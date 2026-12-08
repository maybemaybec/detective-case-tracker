using System.Reflection;
using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public enum CaseStatus
{
    [Display(Name = "Відкрита")]
    Open,

    [Display(Name = "У розслідуванні")]
    InProgress,

    [Display(Name = "Закрита")]
    Closed
}

public static class CaseStatusExtensions
{
    public static string Title(this CaseStatus status) =>
        typeof(CaseStatus).GetField(status.ToString())!.GetCustomAttribute<DisplayAttribute>()!.Name!;
}
