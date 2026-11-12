namespace DressMe.Services.Recommendations;

public enum ClothingSlot
{
    Outerwear,
    Top,
    Bottom,
    Shoes,
    Accessory,
    Other
}

public static class ClothingSlotClassifier
{
    public static ClothingSlot DetectSlot(string? itemType)
    {
        if (string.IsNullOrWhiteSpace(itemType))
            return ClothingSlot.Other;

        var t = itemType.ToLowerInvariant();

        if (ContainsAny(t, "куртк", "пуховик", "пальто", "плащ", "ветровк", "парк", "шуб", "дубленк", "жилет"))
            return ClothingSlot.Outerwear;

        if (ContainsAny(t, "футболк", "рубашк", "свитер", "толстовк", "худи", "свитшот", "джемпер", "лонгслив", "водолазк", "пиджак", "жакет", "майк", "топ", "кардиган", "блузк"))
            return ClothingSlot.Top;

        if (ContainsAny(t, "джинс", "брюк", "штан", "шорт", "юбк", "легинс", "спортивк", "чинос"))
            return ClothingSlot.Bottom;

        if (ContainsAny(t, "кроссовк", "ботинк", "кед", "туфл", "сапог", "сандал", "босоножк", "лофер", "угг", "берц"))
            return ClothingSlot.Shoes;

        if (ContainsAny(t, "шапк", "шарф", "перчатк", "варежк", "кепк", "панам", "ремень", "сумк", "рюкзак"))
            return ClothingSlot.Accessory;

        return ClothingSlot.Other;
    }

    private static bool ContainsAny(string source, params string[] keywords) =>
        keywords.Any(source.Contains);
}