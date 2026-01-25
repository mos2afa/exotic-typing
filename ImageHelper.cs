using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Typing_Test
{
    public class ImageHelper
    {
        public static Bitmap TintImage(Image source, Color color)
        {
            source = ToWhite(source);

            Bitmap bmp = new Bitmap(source.Width, source.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                float r = color.R / 255f;
                float gC = color.G / 255f;
                float b = color.B / 255f;

                ColorMatrix cm = new ColorMatrix(new float[][]
                {
                    new float[] { r, 0, 0, 0, 0 },
                    new float[] { 0, gC, 0, 0, 0 },
                    new float[] { 0, 0, b, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new float[] { 0, 0, 0, 0, 1 }
                });

                ImageAttributes ia = new ImageAttributes();
                ia.SetColorMatrix(cm);

                g.DrawImage(
                    source,
                    new Rectangle(0, 0, source.Width, source.Height),
                    0, 0, source.Width, source.Height,
                    GraphicsUnit.Pixel,
                    ia);
            }

            return bmp;
        }


        public static Bitmap ToWhite(Image source)
        {
            Bitmap bmp = new Bitmap(source.Width, source.Height);
        
            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color p = ((Bitmap)source).GetPixel(x, y);
        
                    if (p.A > 0)
                    {
                        bmp.SetPixel(x, y, Color.FromArgb(p.A, 255, 255, 255));
                    }
                }
            }
        
            return bmp;
        }

    }
}
