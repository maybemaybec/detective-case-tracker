using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public class Detective : Entity
{
    [Required(ErrorMessage = "Вкажіть ім'я детектива")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ім'я має містити від 3 до 100 символів")]
    [Display(Name = "Ім'я")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть звання")]
    [StringLength(50, ErrorMessage = "Звання не може перевищувати 50 символів")]
    [Display(Name = "Звання")]
    public string Rank { get; set; } = "";

    [Range(0, 50, ErrorMessage = "Стаж має бути від 0 до 50 років")]
    [Display(Name = "Стаж (років)")]
    public int Experience { get; set; }

    public List<Case> Cases { get; set; } = [];

    public override string Label => Name;
}
