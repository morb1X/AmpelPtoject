using System.Drawing;

namespace Ampelkreuzung
{
    public enum Phase
    {
        Rot,
        RotGelb,
        Gruen,
        Gelb
    }

    public class Ampel
    {
        private int x;
        private int y;
        private Phase phase;
        private bool istFussgaenger;

        public Ampel(int _x, int _y, Phase _startPhase, bool _istFussgaenger = false)
        {
            x = _x;
            y = _y;
            phase = _startPhase;
            istFussgaenger = _istFussgaenger;
        }

        public void SetPhase(Phase _phase)
        {
            phase = _phase;
        }

        public Phase GetPhase()
        {
            return phase;
        }

        public bool IstGruen()
        {
            return phase == Phase.Gruen;
        }

        public void Draw(Bitmap _bitmap)
        {
            using (Graphics g = Graphics.FromImage(_bitmap))
            {
                int breite = 26;
                int lampeGroesse = 16;
                int abstand = 5;
                int hoehe = istFussgaenger ? 48 : 70;

                // Gehaeuse der Ampel
                using (SolidBrush gehaeuseBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                using (Pen rahmenPen = new Pen(Color.Black, 2))
                {
                    g.FillRectangle(gehaeuseBrush, x, y, breite, hoehe);
                    g.DrawRectangle(rahmenPen, x, y, breite, hoehe);
                }

                // Farben fuer aktive und inaktive Lampen
                Color rotFarbe = (phase == Phase.Rot || phase == Phase.RotGelb)
                    ? Color.Red
                    : Color.FromArgb(70, 20, 20);

                Color gelbFarbe = (phase == Phase.Gelb || phase == Phase.RotGelb)
                    ? Color.Gold
                    : Color.FromArgb(75, 65, 20);

                Color gruenFarbe = (phase == Phase.Gruen)
                    ? Color.LimeGreen
                    : Color.FromArgb(20, 65, 20);

                int lampeX = x + (breite - lampeGroesse) / 2;

                if (istFussgaenger)
                {
                    // Fussgaengerampel: nur Rot und Gruen
                    ZeichneLampe(g, lampeX, y + abstand, lampeGroesse, rotFarbe);
                    ZeichneLampe(g, lampeX, y + abstand + lampeGroesse + abstand, lampeGroesse, gruenFarbe);
                }
                else
                {
                    // Fahrzeugampel: Rot, Gelb und Gruen
                    ZeichneLampe(g, lampeX, y + abstand, lampeGroesse, rotFarbe);
                    ZeichneLampe(g, lampeX, y + abstand + lampeGroesse + abstand, lampeGroesse, gelbFarbe);
                    ZeichneLampe(g, lampeX, y + abstand + 2 * (lampeGroesse + abstand), lampeGroesse, gruenFarbe);
                }
            }
        }

        private void ZeichneLampe(Graphics _g, int _lx, int _ly, int _groesse, Color _farbe)
        {
            using (SolidBrush brush = new SolidBrush(_farbe))
            {
                _g.FillEllipse(brush, _lx, _ly, _groesse, _groesse);
            }
        }
    }
}
