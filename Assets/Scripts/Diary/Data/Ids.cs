namespace DiaryPrototype
{
    public enum EntryId
    {
        First,
        Second,
        Third
    }

    public enum SlotId
    {
        FirstMood,
        SecondJob,
        ThirdFeeling
    }

    public enum WordId
    {
        FirstJustAboutBearable,
        FirstNormal,

        SecondKnocking,
        SecondNothing,
        ThirdTired,
        ThirdNotSure,
        FourthWarm,
        FourthGone,

        SecondDontHaveAJob,
        ThirdSick
    }

    public enum WorldChannel
    {
        None,
        Color,
        Health
    }

    public enum WorldEffect
    {
        Grey,
        CursorOnly,
        Full,
        Sick,
        NotSick
    }

    public enum PlaceResult
    {
        Ok,
        WrongSlot,
        NotInTray,
        EntryLocked
    }
}
