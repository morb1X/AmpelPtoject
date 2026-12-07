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
        private const int StartPosition = -70;
        private const int FahrzeugLaenge = 45;
        private const int FahrzeugSpeed = 5;
        private const int MinAbstand = 10;

        private readonly Color[] fahrzeugFarben =
        {
            Color.Blue,
            Color.Red,
            Color.Yellow,
            Color.Green
        };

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
            VersucheNeuesFahrzeug(bahnhofstrasse, Richtung.Ost);
            VersucheNeuesFahrzeug(schulweg, Richtung.Sued);

            // 3. Alle Fahrzeuge beider Spuren bewegen
            BewegeSpur(bahnhofstrasse, steuerung.HauptAmpel, HaltelinieOst);
            BewegeSpur(schulweg, steuerung.NebenAmpel, HaltelinieSued);

            // 4. Fahrzeuge ausserhalb des Bildes rueckwaerts entfernen
            EntferneAusserhalb(bahnhofstrasse);
            EntferneAusserhalb(schulweg);
        }

        private void VersucheNeuesFahrzeug(List<Fahrzeug> _liste, Richtung _richtung)
        {
            if (zufall.Next(100) < 2)
            {
                bool platzFrei = (_liste.Count == 0) ||
                    (_liste[_liste.Count - 1].Hinten() >= StartPosition + FahrzeugLaenge + MinAbstand);

                if (platzFrei)
                {
                    Color farbe = fahrzeugFarben[zufall.Next(fahrzeugFarben.Length)];
                    if (_richtung == Richtung.Ost)
                    {
                        _liste.Add(new Fahrzeug(StartPosition, SpurOstY, FahrzeugSpeed, FahrzeugLaenge, Richtung.Ost, farbe));
                    }
                    else
                    {
                        _liste.Add(new Fahrzeug(SpurSuedX, StartPosition, FahrzeugSpeed, FahrzeugLaenge, Richtung.Sued, farbe));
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
                // Hintergrund
                g.Clear(Color.White);

                // Strassen
                g.FillRectangle(Brushes.Gray, 0, StrasseOstY, BildBreite, StrasseBreite);
                g.FillRectangle(Brushes.Gray, StrasseSuedX, 0, StrasseBreite, BildHoehe);

                // Zebrastreifen
                for (int sy = StrasseOstY + 5; sy < StrasseOstY + StrasseBreite - 5; sy += 12)
                {
                    g.FillRectangle(Brushes.White, 305, sy, 40, 5);
                }

                // Haltelinien
                using (Pen halteliniePen = new Pen(Color.White, 3))
                {
                    g.DrawLine(halteliniePen, HaltelinieOst, StrasseOstY, HaltelinieOst, StrasseOstY + StrasseBreite);
                    g.DrawLine(halteliniePen, StrasseSuedX, HaltelinieSued, StrasseSuedX + StrasseBreite, HaltelinieSued);
                }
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
