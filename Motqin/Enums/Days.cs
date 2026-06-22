namespace Motqin.Enums
{
    [Flags]
    public enum Days : byte
    {
        Sat = 1,
        Sun = 2,
        Mon = 4,
        Tue = 8,
        Wed = 16,
        Thr = 32,
        Fri = 64
    }
}
