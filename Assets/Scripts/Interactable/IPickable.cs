namespace Paper
{
    public interface IPickable
    {
        byte PaperAmount { get; set; }
        PaperType PaperType { get; }
        public void PickUp();
    }
}