using Myrmec;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Webserver.Services;

namespace Webserver.Backend
{
    public class Files
    {
        public System.Drawing.Image ResizeImage(System.Drawing.Image imgToResize, Size size)
        {
            // Get the image current width
            int sourceWidth = imgToResize.Width;
            // Get the image current height
            int sourceHeight = imgToResize.Height;
            float nPercent = 0;
            float nPercentW = 0;
            float nPercentH = 0;
            // Calculate width and height with new desired size
            nPercentW = ((float)size.Width / (float)sourceWidth);
            nPercentH = ((float)size.Height / (float)sourceHeight);
            nPercent = Math.Min(nPercentW, nPercentH);
            // New Width and Height
            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);
            Bitmap b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage((System.Drawing.Image)b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            // Draw image with new width and height
            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();
            return (System.Drawing.Image)b;
        }
        public async Task<bool> IsValidFile(string path)
        {
            byte[] filed;
            try
            {
                filed = File.ReadAllBytes(path);
            }
            catch (Exception)
            {
                return false;
            }

            return await IsValidFile(filed, System.IO.Path.GetExtension(path));
        }

        public async Task<bool> IsValidFile(byte[] filed, string extension = "")
        {
            int ImageMinimumBytes = 512;


            try
            {
                var allowedextensions = new[]
                {

                (new byte[] { 0x89, 0x50, 0x4E, 0x47 }, new[] { "png" }),
                (new byte[] { 0xFF, 0xD8, 0xFF }, new[] { "jpg", "jpeg" }),
                (new byte[] { 0x47, 0x49, 0x46, 0x38 }, new[] { "gif" }),
                (new byte[] { 0x42, 0x4D }, new[] { "bmp" }),
                (new byte[] { 0x52, 0x49, 0x46, 0x46 }, new[] { "webp" }),
                (new byte[] { 0x49, 0x44, 0x33 }, new[] { "mp3" }),
                (new byte[] { 0x52, 0x49, 0x46, 0x46 }, new[] { "wav" }),
                (new byte[] { 0x4F, 0x67, 0x67, 0x53 }, new[] { "ogg" }),
                (new byte[] { 0x66, 0x4C, 0x61, 0x43 }, new[] { "flac" }),
                (new byte[] { 0x66, 0x74, 0x79, 0x70 }, new[] { "mp4", "m4v", "mov" }),
                (new byte[] { 0x52, 0x49, 0x46, 0x46 }, new[] { "avi" }),
                (new byte[] { 0x1A, 0x45, 0xDF, 0xA3 }, new[] { "mkv", "webm" })
                };

                if (filed == null || filed.Length < ImageMinimumBytes)
                {
                    Console.WriteLine("FALSE1");
                    return false;
                }

                if (!string.IsNullOrEmpty(extension))
                {
                    var ext = extension.TrimStart('.').ToLowerInvariant();
                    return allowedextensions.Any(entry => entry.Item2.Any(e => string.Equals(e, ext, StringComparison.OrdinalIgnoreCase)));
                }

                Sniffer sniffer = new Sniffer();

                foreach (var (header, extensions) in allowedextensions)
                {
                    sniffer.Add(header, extensions);
                }

                var matches = sniffer.Match(filed);

                if (matches.Any())
                {
                    return true;
                }
            }
            catch (Exception E)
            {
                Console.WriteLine(E);
                Console.WriteLine("FALSE3");
                return false;
            }
            Console.WriteLine("FALSE2");
            return false;
        }

        private static string CalculateMd5(byte[] data)
        {
            using var md5 = MD5.Create();
            var hash = md5.ComputeHash(data);
            return Convert.ToBase64String(hash);
        }

        public async Task<string> UploadImageToCDN(MemoryStream image, string uid, string filename = "", string extension = "")
        {
            try
            {
                var dir = Path.Combine(C.ReadConfigValue("CDN:PFPUploadSaveLoc"), uid);
                Directory.CreateDirectory(dir);

                image.Position = 0;
                Image png = Image.FromStream(image);
                var md5 = CalculateMd5(image.ToArray());
                png.Save(C.ReadConfigValue("CDN:PFPUploadSaveLoc") + uid + @"\\" + filename + extension, ImageFormat.Jpeg);
                png.Dispose();
                return C.ReadConfigValue("Assets:PFPPICServerUrl") + uid + @"\\" + filename + extension;
            }
            catch (Exception E)
            {
                Console.WriteLine(E);
                return "";
            }
        }

        Configuration C = new Configuration();
        public async Task<string> UploadFileToCDN(MemoryStream file, string uid, string filename = "", string extension = "")
        {
            try
            {
                var md5 = CalculateMd5(file.ToArray());
                if (String.IsNullOrEmpty(filename))
                {
                    filename = CalculateMd5(file.ToArray());
                }
                try
                {
                    Directory.CreateDirectory(C.ReadConfigValue("CDN:PFPUploadSaveLoc") + uid);
                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                    return "";
                }
                var path = Path.Combine(C.ReadConfigValue("CDN:PFPUploadSaveLoc") + uid + @"\\" + filename + extension);
                try
                {
                    using var fileStream = File.Create(path);
                    fileStream.Write(file.ToArray());
                    return path;
                }
                catch (Exception E)
                {
                    Console.WriteLine(E);
                    return "";
                }
            }
            catch (Exception E)
            {
                Console.WriteLine(E);
                return "";
            }
        }
    }
}
