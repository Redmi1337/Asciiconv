using System.Drawing;
using Asciidraw;
namespace Asciiconv
{
    class Program
    {
        static void Main(string[] args)
        {
            Get.Help(args);
            Console.Clear();
            var bitmap = new Bitmap(Get.FilePath(args));
            //var bitmap = new Bitmap("/home/redmi/Загрузки/images.jpeg");
            bitmap.Grayscale();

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
                if (!int.TryParse(args[i], out _))
                    tableType = args[i];
            }
            bitmap = Render.ResizeBitmap(bitmap, res);

            BitmapToAscii converter = new BitmapToAscii(bitmap);

            char[][] buffer = converter.Convert(tableType);
            Render.Draw(buffer);

            Console.SetCursorPosition(0, 0);
            Console.ReadLine();
            Console.Clear();
        }
    }
}
