namespace LspPeople;

using System;

public class PersonWithDateOfBirthV2 : PersonWithAgeV2
{
    public required DateOnly DateOfBirth { private get; init; }

    public override int Age => DateTimeHelper.YearsSince(DateOfBirth);
}
