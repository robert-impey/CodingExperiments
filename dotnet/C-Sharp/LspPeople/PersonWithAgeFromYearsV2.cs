namespace LspPeople;

public class PersonWithAgeFromYearsV2 : PersonWithAgeV2
{
    public required int YearsOld { private get; init; }

    public override int Age => YearsOld;
}
