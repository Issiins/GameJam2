namespace Paper
{
    public interface IOrigami
    {
        PaperData paperData { get; }
        void SetPaperData(PaperData paperData);
    }
}