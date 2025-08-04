namespace Hospital.Model
{
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; } = null!;
        public RoomType Type { get; set; }
        public bool IsAvailable { get; set; }
        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();

    }
    public enum RoomType
    {
        Regular,
        ICU,
        VIP
    }
}
