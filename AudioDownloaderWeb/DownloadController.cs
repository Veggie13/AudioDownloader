using System.Diagnostics;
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
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = "-i pipe:0 -f mp3 pipe:1",
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            var mainTask = Task.Run(async () =>
            {
                var stderrTask = process.StandardError.ReadToEndAsync(); // Read the error output to avoid deadlocks

                var stdinTask = Task.Run(async () =>
                {
                    await using var ffmpegIn = process.StandardInput.BaseStream;
                    await _downloadPackage.Stream.CopyToAsync(ffmpegIn);
                    ffmpegIn.Close();
                });

                var outputTask = Task.Run(async () =>
                {
                    var stream = new MemoryStream();
                    await process.StandardOutput.BaseStream.CopyToAsync(stream);
                    return stream;
                });

                var stream = await outputTask;
                await stdinTask;
                await process.WaitForExitAsync();
                var stderr = await stderrTask;
                return stream;
            });

            var stream = mainTask.Result;
            stream.Position = 0;

            return new FileStreamResult(stream, "application/octet-stream")
            {
                FileDownloadName = "audio.mp3"
            };
        }
    }
}
