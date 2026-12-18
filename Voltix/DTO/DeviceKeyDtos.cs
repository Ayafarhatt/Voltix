namespace Voltix.DTO
{
    // Hal el key (el plain key ma byenhafaz abadan, bas el hint)
    public class DeviceKeyStatusDto
    {
        public bool HasKey { get; set; }
        public string? Hint { get; set; }
        public DateTime? CreatedAt { get; set; }   // UTC
    }
}
