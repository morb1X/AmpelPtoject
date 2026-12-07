using System.Drawing;

namespace Ampelkreuzung
{
    public class Bus : Fahrzeug
    {
        public Bus(int _x, int _y, bool _horizontal)
            : base(_x, _y, _horizontal, 2, 65, Color.Orange)
        {
        }
    }
}
