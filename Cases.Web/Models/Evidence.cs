using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public class Evidence : CaseItem
{
    [Required(ErrorMessage = "Вкажіть назву доказу")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має містити від 2 до 100 символів")]
    [Display(Name = "Назва")]
    public string Title { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Опис не може перевищувати 1000 символів")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Дата збору")]
    public DateTime CollectedAt { get; set; }

    public override string Label => Title;

    public override string? Info => CollectedAt.ToString("dd.MM.yyyy");
}
