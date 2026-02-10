using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace Typing_Test
{
    public class ImageHelper
    {
        public static Bitmap TintImage(Image source, Color color)
        {
            using (Bitmap white = ToWhite(source))
            {
                Bitmap result = new Bitmap(white.Width, white.Height, PixelFormat.Format32bppArgb);

                using (Graphics g = Graphics.FromImage(result))
                using (ImageAttributes ia = new ImageAttributes())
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

                    ia.SetColorMatrix(cm);

                    g.DrawImage(
                        white,
                        new Rectangle(0, 0, white.Width, white.Height),
                        0, 0, white.Width, white.Height,
                        GraphicsUnit.Pixel,
                        ia);
                }

                return result;
            }
        }

        public static Bitmap ToWhite(Image source)
        {
            Bitmap src = source as Bitmap ?? new Bitmap(source);
            Bitmap bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);

            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);

            BitmapData srcData = src.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData dstData = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            int bytes = srcData.Stride * src.Height;
            byte[] buffer = new byte[bytes];

            System.Runtime.InteropServices.Marshal.Copy(srcData.Scan0, buffer, 0, bytes);

            for (int i = 0; i < bytes; i += 4)
            {
                buffer[i + 0] = 255;              // B
                buffer[i + 1] = 255;              // G
                buffer[i + 2] = 255;              // R
                                                  // buffer[i + 3] = Alpha stays
            }

            System.Runtime.InteropServices.Marshal.Copy(buffer, 0, dstData.Scan0, bytes);

            src.UnlockBits(srcData);
            bmp.UnlockBits(dstData);

            return bmp;
        }


    }
}
