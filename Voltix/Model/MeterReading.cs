namespace Voltix.Model
{
    public class MeterReading
    {
        public int Id { get; set; }
        public int SubscriberId { get; set; }
        public Subscriber Subscriber { get; set; } = default!;

        public double PreviousReading { get; set; }
        public double CurrentReading { get; set; }
        public double Consumption => CurrentReading - PreviousReading;

        public DateTime ReadingDate { get; set; } = DateTime.UtcNow;

        public bool IsAutomated { get; set; } = true;
    }
}
