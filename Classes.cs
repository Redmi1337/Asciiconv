using System.Data;
using System.Drawing;
namespace Asciidraw
{
    static class Get
    {
        public static void Help(string[] args)
        {
            if(args.Length > 1 && args[0] == "-h" || args.Length > 1 && args[0] == "--help")
            {
                Console.Write(@"Asciiconv

This is an app that translates images to ascii or unicode.
To use it write dotnet run in the core directory of the app, path_to_your_image
(optional flags) terminal resolution(like 320, 128 etc) and you can write ascii(a) or unicode(u) (its ascii by default).
");
                Environment.Exit(0);
            }
        }
        public static string FilePath(string[] args)
        {
            if (args.Length == 0 || string.IsNullOrWhiteSpace(args[0]))
            {
                Console.WriteLine("Path was not set");
                Environment.Exit(1);
                return string.Empty;
            }

            var fullPath = Path.GetFullPath(args[0]);
            if (File.Exists(fullPath))
            {
                return fullPath;
            }

            string exeRelevantePath = Path.Combine(AppContext.BaseDirectory, args[0]);
            if (File.Exists(exeRelevantePath))
            {
                return exeRelevantePath;
            }

            Console.WriteLine($"Incorrect path \"{fullPath}\"");
            Environment.Exit(1);
            return string.Empty;
        }
    }
    static class Render
    {
        public static Bitmap ResizeBitmap(Bitmap bitmap, int maxWidth = 350)
        {
            const float WIDTH_OFFSET = 1.5f;
            int newHeight = (int)(bitmap.Height / WIDTH_OFFSET * maxWidth / bitmap.Width);
            if (bitmap.Width > maxWidth || bitmap.Height > newHeight) bitmap = new Bitmap(bitmap, new Size(maxWidth, (int)newHeight));
            return bitmap;
            /*if (bitmap.Width <= maxWidth)return bitmap;

            int newHeight = Math.Max(1, bitmap.Height * maxWidth / bitmap.Width);
            return new Bitmap(bitmap, new Size(maxWidth, newHeight));*/
        }
        public static void Grayscale(this Bitmap bitmap)
        {
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    var pixel = bitmap.GetPixel(x, y);
                    int avg = (pixel.R + pixel.G + pixel.B) / 3;
                    bitmap.SetPixel(x, y, Color.FromArgb(pixel.A, avg, avg, avg));
                }
            }
        }
        public static void Draw(char[][] chars)
        {
            foreach(char[] row in chars)
            {
                Console.WriteLine(row);
            }
        }
    }
    public class BitmapToAscii
    {
        private readonly Bitmap _bitmap;
        private readonly char[] _asciiTable = [
        //' ', '.', ':', '-', '=', '+', '*', '#', '%', '@'
        ' ', '.', '-', ',', ':', '~', '^', '!', '*', 'r', '+', '=', 'l', 'v', 'i',
        't', 'f', '{', 'n', 'y', 'F', 'o', 'k', '3', '5', 'S', 'P', 'U', 'K', '6',
        'O', 'D', '#', '8', '@', 'N', 'M'
        ];
        private readonly char[] _unicodeTable =
        [
        ' ', '´', '.', '-', ':', '~', '^', '!', '*', '+', '=', 'l', 'i', 't', '{',
        'y', 'F', 'k', '5', 'P', 'U', '6', 'D', '#', '@', 'M', 'Ø', '●',
        '▩', '▒', '▓', '█'
        ];
        public BitmapToAscii(Bitmap bitmap)
        {
            _bitmap = bitmap;
        }
        public char[][] Convert(string args)
        {
            char[][] result = new char[_bitmap.Height][];
            char[] _table = { };
            /*switch (args)
            {
                case "ascii":
                case "a":
                    _table = _asciiTable;
                    break;

                case "unicode":
                case "u":
                    _table = _unicodeTable;
                    break;
                default:
                    _table = _asciiTable;
                    break;
                    }*/

            if (args.Contains('u')) _table = _unicodeTable;
            else _table = _asciiTable;


            for (int y = 0; y < _bitmap.Height; y++)
            {
                result[y] = new char[_bitmap.Width];
                for (int x = 0; x < _bitmap.Width; x++)
                {
                    int tableIndex = (int)Map(_bitmap.GetPixel(x, y).R, 0, 255, 0, _table.Length - 1);
                    result[y][x] = _table[tableIndex];
                }
            }
            return result;
        }
        private static float Map(float valueToMap, float start1, float stop1, float start2, float stop2) => ((valueToMap - start1) / (stop1 - start1) * (stop2 - start2)) + start2;
    }
}
