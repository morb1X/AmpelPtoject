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
                int breite = 24;
                int lampeGroesse = 14;
                int abstand = 5;
                int hoehe = istFussgaenger ? 44 : 64;

                g.FillRectangle(Brushes.Black, x, y, breite, hoehe);

                Color rotFarbe = (phase == Phase.Rot || phase == Phase.RotGelb) ? Color.Red : Color.DarkGray;
                Color gelbFarbe = (phase == Phase.Gelb || phase == Phase.RotGelb) ? Color.Yellow : Color.DarkGray;
                Color gruenFarbe = (phase == Phase.Gruen) ? Color.Green : Color.DarkGray;

                int lampeX = x + 5;

                if (istFussgaenger)
                {
                    ZeichneLampe(g, lampeX, y + abstand, lampeGroesse, rotFarbe);
                    ZeichneLampe(g, lampeX, y + abstand + lampeGroesse + abstand, lampeGroesse, gruenFarbe);
                }
                else
                {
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
