using System.ComponentModel.DataAnnotations;

namespace Cases.Web.Models;

public abstract class Entity
{
    [ScaffoldColumn(false)]
    public int Id { get; set; }

    public abstract string Label { get; }
}

public abstract class CaseItem : Entity
{
    [ScaffoldColumn(false)]
    public int CaseId { get; set; }

    public Case? Case { get; set; }

    public virtual string? Info => null;
}
