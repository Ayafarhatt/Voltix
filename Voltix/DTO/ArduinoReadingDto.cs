namespace Voltix.DTO
{
    public class ArduinoReadingDto
    {
        public string MeterNumber { get; set; } = string.Empty;
        public double CurrentReading { get; set; }
        public string ApiKey { get; set; } = string.Empty;
    }
}
