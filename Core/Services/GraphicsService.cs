using System.Drawing;
using System.Drawing.Drawing2D;

namespace Typing_Test.Core.Services
{
    public static class GraphicsService
    {
        public static GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            Rectangle arc = new Rectangle(rect.Location, new Size(diameter, diameter));

            // top-left
            path.AddArc(arc, 180, 90);

            // top-right
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom-right
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom-left
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
