namespace Paper
{
    public interface IPaper
    {
        PaperType PaperType { get; }
        float Mass { get; }
        bool IsBreakable { get; }
        bool IsFloating { get; }
    }
}