namespace SyncNode.Settings
{
    public class CarAPISettings : ICarAPISettings
    {
        public string[] Hosts { get; set; } = Array.Empty<string>();
    }
}
