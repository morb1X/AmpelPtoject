using System.Drawing;

namespace Ampelkreuzung
{
    public enum FahrzeugZustand
    {
        Faehrt,
        Wartet
    }

    public class Fahrzeug
    {
        protected int x;
        protected int y;
        protected bool horizontal;
        protected int speed;
        protected int laenge;
        protected int breite;
        protected int wartetakte;
        protected FahrzeugZustand zustand;
        protected Color farbe;

        private const int MindestAbstand = 10;

        public Fahrzeug(int _x, int _y, bool _horizontal, int _speed, int _laenge, Color _farbe)
        {
            x = _x;
            y = _y;
            horizontal = _horizontal;
            speed = _speed;
            laenge = _laenge;
            breite = 24;
            wartetakte = 0;
            zustand = FahrzeugZustand.Faehrt;
            farbe = _farbe;
        }

        public int Vorne()
        {
            if (horizontal)
            {
                return x + laenge;
            }
            return y + laenge;
        }

        public int Hinten()
        {
            if (horizontal)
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
            if (horizontal)
            {
                return x > _breite;
            }
            return y > _hoehe;
        }

        public void Turn(Ampel _ampel, int _haltelinie, Fahrzeug? _vordermann)
        {
            bool mussHalten = false;
            int vorne = Vorne();

            if (vorne <= _haltelinie && vorne + speed > _haltelinie && !_ampel.IstGruen())
            {
                mussHalten = true;
            }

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
                if (horizontal)
                {
                    x += speed;
                }
                else
                {
                    y += speed;
                }
            }
        }

        public virtual void Draw(Bitmap _bitmap)
        {
            using (Graphics g = Graphics.FromImage(_bitmap))
            using (SolidBrush brush = new SolidBrush(farbe))
            {
                if (horizontal)
                {
                    g.FillRectangle(brush, x, y, laenge, breite);
                }
                else
                {
                    g.FillRectangle(brush, x, y, breite, laenge);
                }
            }
        }
    }
}
