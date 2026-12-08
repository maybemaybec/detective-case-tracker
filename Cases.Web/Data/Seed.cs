using Cases.Web.Models;

namespace Cases.Web.Data;

public static class Seed
{
    public static void Fill(AppDb db)
    {
        if (db.Detectives.Any())
        {
            return;
        }
        var today = DateTime.Today;
        var koval = new Detective { Name = "Олександр Коваль", Rank = "Старший детектив", Experience = 15 };
        var melnyk = new Detective { Name = "Ірина Мельник", Rank = "Детектив", Experience = 6 };
        var bondar = new Detective { Name = "Андрій Бондар", Rank = "Молодший детектив", Experience = 2 };
        db.Detectives.AddRange(koval, melnyk, bondar);

        var theft = new Case
        {
            Title = "Крадіжка в галереї",
            Description = "Зникла картина з приватної галереї на Подолі",
            OpenedAt = today.AddDays(-10),
            Status = CaseStatus.InProgress,
            Detective = koval,
            Suspects = [new Suspect { Name = "Віктор Шевчук", Alias = "Тінь", Notes = "Раніше працював охоронцем галереї" }],
            Evidence = [new Evidence { Title = "Відбитки пальців", Description = "Знайдені на рамі", CollectedAt = today.AddDays(-9) }],
            Witnesses = [new Witness { Name = "Марія Гончар", Statement = "Бачила чоловіка біля чорного входу о 23:40", Phone = "+380501234567" }]
        };
        var fraud = new Case
        {
            Title = "Шахрайство з нерухомістю",
            Description = "Фіктивні договори оренди квартир",
            OpenedAt = today.AddDays(-5),
            Status = CaseStatus.Open
        };
        var arson = new Case
        {
            Title = "Підпал складу",
            Description = "Пожежа на складі за адресою вул. Промислова, 14",
            OpenedAt = today.AddDays(-30),
            ClosedAt = today.AddDays(-2),
            Status = CaseStatus.Closed,
            Detective = melnyk,
            Evidence = [new Evidence { Title = "Залишки пального", CollectedAt = today.AddDays(-28) }]
        };
        db.Cases.AddRange(theft, fraud, arson);
        db.SaveChanges();
    }
}
