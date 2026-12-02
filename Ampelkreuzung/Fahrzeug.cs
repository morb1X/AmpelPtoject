using System.Drawing;

namespace Ampelkreuzung
{
    public enum FahrzeugZustand
    {
        Faehrt,
        Wartet
    }

    public enum Richtung
    {
        Ost,
        Sued
    }

    public class Fahrzeug
    {
        private int x;
        private int y;
        private int speed;
        private int laenge;
        private int breite;
        private int wartetakte;
        private FahrzeugZustand zustand;
        private Richtung richtung;
        private Color farbe;

        private const int MindestAbstand = 10;

        public Fahrzeug(int _x, int _y, int _speed, int _laenge, Richtung _richtung, Color _farbe)
        {
            x = _x;
            y = _y;
            speed = _speed;
            laenge = _laenge;
            breite = 24;
            wartetakte = 0;
            zustand = FahrzeugZustand.Faehrt;
            richtung = _richtung;
            farbe = _farbe;
        }

        public int Vorne()
        {
            if (richtung == Richtung.Ost)
            {
                return x + laenge;
            }
            return y + laenge;
        }

        public int Hinten()
        {
            if (richtung == Richtung.Ost)
            {
                return x;
            }
            return y;
        }

        public int GetWartetakte()
        {
            return wartetakte;
        }

        public FahrzeugZustand GetZustand()
        {
            return zustand;
        }

        public bool IstAusserhalb(int _breite, int _hoehe)
        {
            if (richtung == Richtung.Ost)
            {
                return x > _breite;
            }
            return y > _hoehe;
        }

        public void Turn(Ampel _ampel, int _haltelinie, Fahrzeug? _vordermann)
        {
            bool mussHalten = false;
            int vorne = Vorne();

            // 1. Vor der Haltelinie halten, wenn der naechste Schritt drueber geht und die Ampel nicht Gruen ist
            if (vorne <= _haltelinie && vorne + speed > _haltelinie && !_ampel.IstGruen())
            {
                mussHalten = true;
            }

            // 2. Mindestens 10 Pixel Abstand zum Vordermann einhalten
            if (_vordermann != null && _vordermann.Hinten() - (vorne + speed) < MindestAbstand)
            {
                mussHalten = true;
            }

            if (mussHalten)
            {
                zustand = FahrzeugZustand.Wartet;
                wartetakte++;
            }
            else
            {
                zustand = FahrzeugZustand.Faehrt;
                if (richtung == Richtung.Ost)
                {
                    x += speed;
                }
                else
                {
                    y += speed;
                }
            }
        }

        public void Draw(Bitmap _bitmap)
        {
            using (Graphics g = Graphics.FromImage(_bitmap))
            using (SolidBrush brush = new SolidBrush(farbe))
            using (Pen pen = new Pen(Color.Black, 1))
            {
                if (richtung == Richtung.Ost)
                {
                    g.FillRectangle(brush, x, y, laenge, breite);
                    g.DrawRectangle(pen, x, y, laenge, breite);
                }
                else
                {
                    g.FillRectangle(brush, x, y, breite, laenge);
                    g.DrawRectangle(pen, x, y, breite, laenge);
                }
            }
        }
    }
}
