namespace AudioDownloaderWeb
{
    public interface IDownloadPackage
    {
        Stream Stream { get; }
    }
    public class DownloadPackage : IDownloadPackage
    {
        public Stream Stream { get; set; } = new MemoryStream();
    }
}
