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
            BitmapToAscii converter = new BitmapToAscii(bitmap);
            bitmap = Render.ResizeBitmap(bitmap, int.Parse(args[1]));
            Render.Draw(converter.Convert(args[2]));

            Console.SetCursorPosition(0, 0);
            Console.ReadLine();
        }
    }
}
