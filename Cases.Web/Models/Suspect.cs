using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public class Suspect : CaseItem
{
    [Required(ErrorMessage = "Вкажіть ім'я підозрюваного")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 100 символів")]
    [Display(Name = "Ім'я")]
    public string Name { get; set; } = "";

    [StringLength(50, ErrorMessage = "Прізвисько не може перевищувати 50 символів")]
    [Display(Name = "Прізвисько")]
    public string? Alias { get; set; }

    [StringLength(1000, ErrorMessage = "Нотатки не можуть перевищувати 1000 символів")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Нотатки")]
    public string? Notes { get; set; }

    public override string Label => Name;

    public override string? Info => Alias;
}
