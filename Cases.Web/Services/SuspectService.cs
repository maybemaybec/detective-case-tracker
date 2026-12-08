using Cases.Web.Data;
using Cases.Web.Models;

namespace Cases.Web.Services;

public class SuspectService(IRepo<Suspect> items, IRepo<Case> cases) : CaseItemService<Suspect>(items, cases)
{
    protected override void Check(Suspect item, Case parent)
    {
        var name = item.Name.Trim();
        if (parent.Suspects.Any(s => s.Id != item.Id && string.Equals(s.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
        {
            throw new RuleException("Підозрюваний з таким іменем вже є в цій справі");
        }
    }
}
