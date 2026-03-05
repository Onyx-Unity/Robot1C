namespace Robot.Domain.Entities
{
    public class ExecutionLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }

        public string? ScenarioName { get; set; }
        public string? Message { get; set; }

        public string Status { get; set; } = "Info";
    }
}
