using Cases.Web.Data;
using Cases.Web.Models;

namespace Cases.Web.Services;

public class EvidenceService(IRepo<Evidence> items, IRepo<Case> cases, TimeProvider time)
    : CaseItemService<Evidence>(items, cases)
{
    protected override void Check(Evidence item, Case parent)
    {
        if (item.CollectedAt.Date < parent.OpenedAt.Date)
        {
            throw new RuleException("Доказ не може бути зібраний раніше за відкриття справи");
        }
        if (item.CollectedAt.Date > time.GetLocalNow().Date)
        {
            throw new RuleException("Дата збору доказу не може бути в майбутньому");
        }
    }
}
