using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public class Case : Entity
{
    [Required(ErrorMessage = "Вкажіть назву справи")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Назва має містити від 3 до 150 символів")]
    [Display(Name = "Назва")]
    public string Title { get; set; } = "";

    [StringLength(2000, ErrorMessage = "Опис не може перевищувати 2000 символів")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Опис")]
    public string? Description { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "Відкрито")]
    public DateTime OpenedAt { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "Закрито")]
    public DateTime? ClosedAt { get; set; }

    [ScaffoldColumn(false)]
    [Display(Name = "Статус")]
    public CaseStatus Status { get; set; }

    [ScaffoldColumn(false)]
    public int? DetectiveId { get; set; }

    [Display(Name = "Детектив")]
    public Detective? Detective { get; set; }

    public List<Suspect> Suspects { get; set; } = [];

    public List<Evidence> Evidence { get; set; } = [];

    public List<Witness> Witnesses { get; set; } = [];

    public override string Label => Title;
}
