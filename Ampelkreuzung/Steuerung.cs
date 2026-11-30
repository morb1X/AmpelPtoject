namespace Ampelkreuzung
{
    public enum Schaltphase
    {
        HauptGruen,
        HauptGelb,
        AlleRot1,
        NebenRotGelb,
        NebenGruen,
        NebenGelb,
        AlleRot2,
        HauptRotGelb
    }

    public class Steuerung
    {
        private Ampel haupt;
        private Ampel neben;
        private Ampel fussgaenger;

        private Schaltphase schaltphase;
        private int takte;
        private bool anforderung;

        // Dauern in Takten (1 Takt = 30 ms)
        private const int HauptGruenDauer = 200;
        private const int NebenGruenDauer = 100;
        private const int GelbDauer = 15;
        private const int AlleRotDauer = 15;
        private const int RotGelbDauer = 10;
        private const int MindestGruenDauer = 20;

        public Steuerung(Ampel _haupt, Ampel _neben, Ampel _fussgaenger)
        {
            haupt = _haupt;
            neben = _neben;
            fussgaenger = _fussgaenger;
            anforderung = false;

            Wechsel(Schaltphase.HauptGruen);
        }

        public Ampel HauptAmpel => haupt;
        public Ampel NebenAmpel => neben;
        public Ampel FussgaengerAmpel => fussgaenger;

        public Schaltphase GetSchaltphase()
        {
            return schaltphase;
        }

        public int GetTakte()
        {
            return takte;
        }

        public bool HatAnforderung()
        {
            return anforderung;
        }

        public void TasterDruecken()
        {
            if (schaltphase != Schaltphase.NebenGruen)
            {
                anforderung = true;
            }
        }

        public void Turn()
        {
            takte++;

            switch (schaltphase)
            {
                case Schaltphase.HauptGruen:
                    if (takte >= HauptGruenDauer || (anforderung && takte >= MindestGruenDauer))
                    {
                        Wechsel(Schaltphase.HauptGelb);
                    }
                    break;

                case Schaltphase.HauptGelb:
                    if (takte >= GelbDauer)
                    {
                        Wechsel(Schaltphase.AlleRot1);
                    }
                    break;

                case Schaltphase.AlleRot1:
                    if (takte >= AlleRotDauer)
                    {
                        Wechsel(Schaltphase.NebenRotGelb);
                    }
                    break;

                case Schaltphase.NebenRotGelb:
                    if (takte >= RotGelbDauer)
                    {
                        Wechsel(Schaltphase.NebenGruen);
                    }
                    break;

                case Schaltphase.NebenGruen:
                    if (takte >= NebenGruenDauer)
                    {
                        Wechsel(Schaltphase.NebenGelb);
                    }
                    break;

                case Schaltphase.NebenGelb:
                    if (takte >= GelbDauer)
                    {
                        Wechsel(Schaltphase.AlleRot2);
                    }
                    break;

                case Schaltphase.AlleRot2:
                    if (takte >= AlleRotDauer)
                    {
                        Wechsel(Schaltphase.HauptRotGelb);
                    }
                    break;

                case Schaltphase.HauptRotGelb:
                    if (takte >= RotGelbDauer)
                    {
                        Wechsel(Schaltphase.HauptGruen);
                    }
                    break;
            }
        }

        public void Wechsel(Schaltphase _neu)
        {
            schaltphase = _neu;
            takte = 0;

            Phase h = Phase.Rot;
            Phase n = Phase.Rot;
            Phase f = Phase.Rot;

            switch (schaltphase)
            {
                case Schaltphase.HauptGruen:
                    h = Phase.Gruen;
                    break;

                case Schaltphase.HauptGelb:
                    h = Phase.Gelb;
                    break;

                case Schaltphase.AlleRot1:
                case Schaltphase.AlleRot2:
                    // Alle drei Ampeln bleiben Rot
                    break;

                case Schaltphase.NebenRotGelb:
                    n = Phase.RotGelb;
                    break;

                case Schaltphase.NebenGruen:
                    n = Phase.Gruen;
                    f = Phase.Gruen;
                    anforderung = false;
                    break;

                case Schaltphase.NebenGelb:
                    n = Phase.Gelb;
                    break;

                case Schaltphase.HauptRotGelb:
                    h = Phase.RotGelb;
                    break;
            }

            haupt.SetPhase(h);
            neben.SetPhase(n);
            fussgaenger.SetPhase(f);
        }

        public bool IstSicher()
        {
            bool hauptAktiv = (haupt.GetPhase() == Phase.Gruen || haupt.GetPhase() == Phase.Gelb);
            bool nebenAktiv = (neben.GetPhase() == Phase.Gruen || neben.GetPhase() == Phase.Gelb);
            return !(hauptAktiv && nebenAktiv);
        }
    }
}
