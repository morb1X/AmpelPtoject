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
        protected int x;
        protected int y;
        protected int speed;
        protected int laenge;
        protected int breite;
        protected int wartetakte;
        protected FahrzeugZustand zustand;
        protected Richtung richtung;
        protected Color farbe;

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

        public virtual void Draw(Bitmap _bitmap)
        {
            using (Graphics g = Graphics.FromImage(_bitmap))
            using (SolidBrush koerperBrush = new SolidBrush(farbe))
            using (SolidBrush scheibeBrush = new SolidBrush(Color.LightSkyBlue))
            using (SolidBrush bremslichtBrush = new SolidBrush(Color.Red))
            using (Pen rahmenPen = new Pen(Color.Black, 1))
            {
                if (richtung == Richtung.Ost)
                {
                    g.FillRectangle(koerperBrush, x, y, laenge, breite);
                    g.DrawRectangle(rahmenPen, x, y, laenge, breite);

                    // Windschutzscheibe vorne (rechts)
                    g.FillRectangle(scheibeBrush, x + laenge - 12, y + 3, 7, breite - 6);

                    // Bremslichter hinten (links), wenn das Fahrzeug wartet
                    if (zustand == FahrzeugZustand.Wartet)
                    {
                        g.FillRectangle(bremslichtBrush, x, y + 2, 3, 5);
                        g.FillRectangle(bremslichtBrush, x, y + breite - 7, 3, 5);
                    }
                }
                else
                {
                    g.FillRectangle(koerperBrush, x, y, breite, laenge);
                    g.DrawRectangle(rahmenPen, x, y, breite, laenge);

                    // Windschutzscheibe vorne (unten)
                    g.FillRectangle(scheibeBrush, x + 3, y + laenge - 12, breite - 6, 7);

                    // Bremslichter hinten (oben), wenn das Fahrzeug wartet
                    if (zustand == FahrzeugZustand.Wartet)
                    {
                        g.FillRectangle(bremslichtBrush, x + 2, y, 5, 3);
                        g.FillRectangle(bremslichtBrush, x + breite - 7, y, 5, 3);
                    }
                }
            }
        }
    }
}
