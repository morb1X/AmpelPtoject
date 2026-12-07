using System.Drawing;

namespace Ampelkreuzung
{
    public class Fahrrad : Fahrzeug
    {
        public Fahrrad(int _x, int _y, bool _horizontal)
            : base(_x, _y, _horizontal, 2, 24, Color.Green)
        {
            breite = 10;
        }

        public override void Draw(Bitmap _bitmap)
        {
            base.Draw(_bitmap);
            using (Graphics g = Graphics.FromImage(_bitmap))
            {
                if (horizontal)
                {
                    g.FillEllipse(Brushes.Black, x + 2, y + breite - 3, 5, 5);
                    g.FillEllipse(Brushes.Black, x + laenge - 7, y + breite - 3, 5, 5);
                }
                else
                {
                    g.FillEllipse(Brushes.Black, x + breite - 3, y + 2, 5, 5);
                    g.FillEllipse(Brushes.Black, x + breite - 3, y + laenge - 7, 5, 5);
                }
            }
        }
    }
}
