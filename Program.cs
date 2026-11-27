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

            int res = 350;
            for (int i = 1; i < args.Length; i++)
            {
                _ = int.TryParse(args[i], out res);
            }

            string tableType = string.Empty;
            for (int i = 1; i < args.Length; i++)
            {
                if (!int.TryParse(args[i], out _))
                    tableType = args[i];
            }

            bitmap = Render.ResizeBitmap(bitmap, res);



            Render.Draw(converter.Convert(tableType));

            Console.SetCursorPosition(0, 0);
            Console.ReadLine();
        }
    }
}
