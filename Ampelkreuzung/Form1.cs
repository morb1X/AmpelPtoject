using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ampelkreuzung
{
    public partial class Form1 : Form
    {
        private Bitmap theBitmap;
        private Kreuzung kreuzung;

        public Form1()
        {
            InitializeComponent();

            theBitmap = new Bitmap(800, 500);
            kreuzung = new Kreuzung();

            AktualisiereStatus();
            Draw();
        }

        private void tmr_game_Tick(object? sender, EventArgs e)
        {
            Turn();
            Draw();
        }

        private void Turn()
        {
            kreuzung.Turn();

            if (!kreuzung.Steuerung.IstSicher())
            {
                lbl_status.Text = "FEHLER";
                lbl_status.ForeColor = Color.Red;
                tmr_game.Stop();
                return;
            }

            AktualisiereStatus();
        }

        private void Draw()
        {
            kreuzung.Draw(theBitmap);
            pbx_malbereich.Invalidate();
        }

        private void AktualisiereStatus()
        {
            string tasterText = kreuzung.Steuerung.HatAnforderung() ? "Angefordert" : "Aus";
            lbl_status.ForeColor = SystemColors.ControlText;
            lbl_status.Text = "Phase: " + kreuzung.Steuerung.GetSchaltphase()
                + "  |  Taster: " + tasterText
                + "  |  Fahrzeuge: " + kreuzung.GetAnzahlFahrzeuge();
        }

        private void pbx_malbereich_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(theBitmap, 0, 0);
        }

        private void btn_taster_Click(object? sender, EventArgs e)
        {
            kreuzung.Steuerung.TasterDruecken();
        }
    }
}
