namespace FinanceTracker.Server.Models;

public static class Categories
{
    public const string Other = "Другое";
    public const string Income = "Доход";
    public static readonly string[] Predefined = 
    {
        "Продукты",
        "Развлечения",
        "Транспорт",
        "Здоровье",
        "Образование",
        "Путешествия",
        "Коммунальные услуги",
        "Одежда и обувь",
        "Дом и сад",
        "Электроника",
        "Красота и уход за собой",
        "Спорт и фитнес",
        "Подарки и праздники",
        Other
    };
}