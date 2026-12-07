using System.Drawing;

namespace Ampelkreuzung
{
    public class Auto : Fahrzeug
    {
        public Auto(int _x, int _y, bool _horizontal)
            : base(_x, _y, _horizontal, 3, 34, Color.Blue)
        {
        }
    }
}
