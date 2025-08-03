using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AudioDownloaderWeb
{
    [Route("[controller]")]
    [ApiController]
    public class DownloadController : ControllerBase
    {
        private readonly IDownloadPackage _downloadPackage;

        public DownloadController(IDownloadPackage downloadPackage)
        {
            _downloadPackage = downloadPackage;
        }

        [HttpGet("download")]
        public IActionResult DownloadFile()
        {
            var stream = new MemoryStream();
            _downloadPackage.Stream.CopyTo(stream);
            stream.Position = 0;
            return new FileStreamResult(stream, "application/octet-stream")
            {
                FileDownloadName = "audio.mp3"
            };
        }
    }
}
