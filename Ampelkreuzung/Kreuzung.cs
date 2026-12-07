using System;
using System.Collections.Generic;
using System.Drawing;

namespace Ampelkreuzung
{
    public class Kreuzung
    {
        private Steuerung steuerung;
        private List<Fahrzeug> bahnhofstrasse;
        private List<Fahrzeug> schulweg;
        private Random zufall;

        // Geometrie der Kreuzung (800 x 500)
        private const int BildBreite = 800;
        private const int BildHoehe = 500;

        // Bahnhofstrasse (nach rechts): Strasse y = 200..260, Spur y = 218, Haltelinie x = 290
        private const int StrasseOstY = 200;
        private const int StrasseBreite = 60;
        private const int SpurOstY = 218;
        private const int HaltelinieOst = 290;

        // Schulweg (nach unten): Strasse x = 360..420, Spur x = 378, Haltelinie y = 190
        private const int StrasseSuedX = 360;
        private const int SpurSuedX = 378;
        private const int HaltelinieSued = 190;

        // Fahrzeug-Standardwerte
        private const int StartPosition = -75;
        private const int MaxFahrzeugLaenge = 65;
        private const int MinAbstand = 10;

        public Kreuzung()
        {
            Ampel ampelHaupt = new Ampel(258, 268, Phase.Gruen, false);
            Ampel ampelNeben = new Ampel(428, 114, Phase.Rot, false);
            Ampel ampelFussgaenger = new Ampel(312, 268, Phase.Rot, true);

            steuerung = new Steuerung(ampelHaupt, ampelNeben, ampelFussgaenger);
            bahnhofstrasse = new List<Fahrzeug>();
            schulweg = new List<Fahrzeug>();
            zufall = new Random();
        }

        public Steuerung Steuerung => steuerung;

        public int GetAnzahlFahrzeuge()
        {
            return bahnhofstrasse.Count + schulweg.Count;
        }

        public IReadOnlyList<Fahrzeug> GetBahnhofstrasseFahrzeuge()
        {
            return bahnhofstrasse;
        }

        public IReadOnlyList<Fahrzeug> GetSchulwegFahrzeuge()
        {
            return schulweg;
        }

        public void Turn()
        {
            // 1. Ampelsteuerung weiterschalten
            steuerung.Turn();

            // 2. Zufaellig neue Fahrzeuge erzeugen (2 % Wahrscheinlichkeit je Takt und Spur)
            VersucheNeuesFahrzeug(bahnhofstrasse, true);
            VersucheNeuesFahrzeug(schulweg, false);

            // 3. Alle Fahrzeuge beider Spuren bewegen
            BewegeSpur(bahnhofstrasse, steuerung.HauptAmpel, HaltelinieOst);
            BewegeSpur(schulweg, steuerung.NebenAmpel, HaltelinieSued);

            // 4. Fahrzeuge ausserhalb des Bildes rueckwaerts entfernen
            EntferneAusserhalb(bahnhofstrasse);
            EntferneAusserhalb(schulweg);
        }

        private void VersucheNeuesFahrzeug(List<Fahrzeug> _liste, bool _horizontal)
        {
            if (zufall.Next(100) < 2)
            {
                bool platzFrei = (_liste.Count == 0) ||
                    (_liste[_liste.Count - 1].Hinten() >= StartPosition + MaxFahrzeugLaenge + MinAbstand);

                if (platzFrei)
                {
                    int x = _horizontal ? StartPosition : SpurSuedX;
                    int y = _horizontal ? SpurOstY : StartPosition;

                    int typ = zufall.Next(10);
                    if (typ < 6)
                    {
                        _liste.Add(new Auto(x, y, _horizontal));
                    }
                    else if (typ < 8)
                    {
                        _liste.Add(new Bus(x, y, _horizontal));
                    }
                    else
                    {
                        _liste.Add(new Fahrrad(x, y, _horizontal));
                    }
                }
            }
        }

        private void BewegeSpur(List<Fahrzeug> _liste, Ampel _ampel, int _haltelinie)
        {
            for (int i = 0; i < _liste.Count; i++)
            {
                Fahrzeug? vordermann = null;
                if (i > 0)
                {
                    vordermann = _liste[i - 1];
                }
                _liste[i].Turn(_ampel, _haltelinie, vordermann);
            }
        }

        private void EntferneAusserhalb(List<Fahrzeug> _liste)
        {
            for (int i = _liste.Count - 1; i >= 0; i--)
            {
                if (_liste[i].IstAusserhalb(BildBreite, BildHoehe))
                {
                    _liste.RemoveAt(i);
                }
            }
        }

        public void Draw(Bitmap _bitmap)
        {
            using (Graphics g = Graphics.FromImage(_bitmap))
            {
                g.Clear(Color.LightGray);

                g.FillRectangle(Brushes.DimGray, 0, StrasseOstY, BildBreite, StrasseBreite);
                g.FillRectangle(Brushes.DimGray, StrasseSuedX, 0, StrasseBreite, BildHoehe);

                for (int sy = StrasseOstY + 6; sy < StrasseOstY + StrasseBreite - 6; sy += 12)
                {
                    g.FillRectangle(Brushes.White, 305, sy, 38, 4);
                }

                g.FillRectangle(Brushes.White, HaltelinieOst - 2, StrasseOstY, 3, StrasseBreite);
                g.FillRectangle(Brushes.White, StrasseSuedX, HaltelinieSued - 2, StrasseBreite, 3);
            }

            // Fahrzeuge zeichnen
            for (int i = 0; i < bahnhofstrasse.Count; i++)
            {
                bahnhofstrasse[i].Draw(_bitmap);
            }
            for (int i = 0; i < schulweg.Count; i++)
            {
                schulweg[i].Draw(_bitmap);
            }

            // Alle drei Ampeln zeichnen
            steuerung.HauptAmpel.Draw(_bitmap);
            steuerung.NebenAmpel.Draw(_bitmap);
            steuerung.FussgaengerAmpel.Draw(_bitmap);
        }
    }
}
