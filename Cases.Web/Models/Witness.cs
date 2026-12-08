using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public class Witness : CaseItem
{
    [Required(ErrorMessage = "Вкажіть ім'я свідка")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 100 символів")]
    [Display(Name = "Ім'я")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть свідчення")]
    [StringLength(2000, ErrorMessage = "Свідчення не можуть перевищувати 2000 символів")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Свідчення")]
    public string Statement { get; set; } = "";

    [RegularExpression(@"^\+?[0-9 ()-]{7,20}$", ErrorMessage = "Некоректний номер телефону")]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    public override string Label => Name;

    public override string? Info => Phone;
}
