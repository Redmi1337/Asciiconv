using System.Drawing;
using Asciidraw;
namespace Asciiconv
{
    class Program
    {
        static void Main(string[] args)
        {
            //Checks if user needs help by throwing -h or --help flag
            if (args.Length > 0 && args[0] == "-h" || args.Length > 0 && args[0] == "--help")
            {
                Get.Help();
            }
            //Console.Clear();

            //Creates a bitmap
            var bitmap = new Bitmap(Get.FilePath(args));
            //Converts it to grayscale using (R+G+B)/3
            bitmap.Grayscale();

            //Default resolution
            int res = 350;
            for (int i = 1; i < args.Length; i++)
            {
                if (int.TryParse(args[i], out _))
                {
                    res = int.Parse(args[i]);
                }
            }

            string tableType = "a";
            for (int i = 1; i < args.Length; i++)
            {
                if (args[i].Contains('a') || args[i].Contains('u'))
                    tableType = args[i];
            }
            //resized the bitmap
            bitmap = Render.ResizeBitmap(bitmap, res);

            BitmapToAscii converter = new BitmapToAscii(bitmap);

            //Converts bitmap to a tabletype that is set previously
            char[][] buffer = converter.Convert(tableType);

            //Checks if user wants to save to file and copies buffer to a file
            for (int i = 1; i < args.Length; i++)
            {
                if (args[i] == "s" || args[i] == "save")
                    Get.Saved(buffer);
            }

            //Draws the image
            Render.Draw(buffer);

            Console.SetCursorPosition(0, 0);
            Console.ReadLine();
            Console.Clear();
        }
    }
}
