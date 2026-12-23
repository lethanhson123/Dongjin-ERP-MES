namespace Helper
{
    public class VideoHelper
    {
        public static void MediaToolkitGetFirstFrame(string videoPath, string outputImagePath)
        {
            var inputFile = new MediaFile { Filename = videoPath };
            var outputFile = new MediaFile { Filename = outputImagePath };

            using (var engine = new Engine())
            {
                engine.GetMetadata(inputFile);

                var options = new ConversionOptions { Seek = TimeSpan.FromSeconds(0) };
                engine.GetThumbnail(inputFile, outputFile, options);
            }
        }
    }
}
