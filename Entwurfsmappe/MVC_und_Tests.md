# MVC-Zuordnung und Testprotokoll (T1–T7)

## 1. Zuordnung aller Klassen und Methoden zu Model, View und Controller

Alle Model-Klassen (`Ampel`, `Steuerung`, `Fahrzeug`, `Kreuzung`) enthalten **kein** `using System.Windows.Forms` und greifen nie direkt auf Steuerelemente (`lbl_status`, `btn_taster`, `MessageBox`) zu.

| Klasse oder Methode | Schicht | Begründung |
| --- | --- | --- |
| `Ampel` (`SetPhase`, `GetPhase`, `IstGruen`) | Model | Speichert die aktuelle Phase der Ampel und stellt Abfragen bereit. |
| `Steuerung.Turn()` | Model | Zählt die Takte und entscheidet, wann in die nächste Schaltphase gewechselt wird. |
| `Steuerung.Wechsel()` | Model | Setzt den neuen Zustand, `takte = 0`, löscht `anforderung` bei `NebenGruen` und schaltet alle drei Ampeln. |
| `Steuerung.IstSicher()` | Model | Prüft in jedem Takt die Sicherheitsregel A2 (nie gleichzeitig Grün oder Gelb). |
| `Steuerung.TasterDruecken()` | Model | Merkt die Fußgängeranforderung (`anforderung = true`), außer bei `NebenGruen`. |
| `Fahrzeug` (`Vorne`, `Hinten`, `Turn`, `IstAusserhalb`) | Model | Berechnet Position, Haltelinie, 10-px-Abstand, Zustand (`Faehrt`/`Wartet`) und `wartetakte`. |
| `Kreuzung.Turn()` | Model | Steuert den gesamten Simulationstakt: Steuerung, 2-%-Spawning, Bewegung und Rückwärts-Entfernen. |
| `Ampel.Draw()`, `Fahrzeug.Draw()`, `Kreuzung.Draw()` | Model *(mit Zeichenaufgabe)* | Zeichnen die eigenen Daten auf `theBitmap` (Begründung siehe Abschnitt 2). |
| `Form1.tmr_game_Tick` | Controller | Nimmt den Timer-Takt (30 ms) an und ruft `Turn()` sowie `Draw()` auf. |
| `Form1.btn_taster_Click` | Controller | Nimmt den Klick auf den Taster an und ruft nur `kreuzung.Steuerung.TasterDruecken()` auf. |
| `Form1.Turn()` | Controller / View | Ruft `kreuzung.Turn()` auf, prüft `IstSicher()` (zeigt ggf. `"FEHLER"` und stoppt Timer) und aktualisiert die Statusanzeige. |
| `Form1.Draw()` | View | Lässt `theBitmap` neu zeichnen und stößt mit `pbx_malbereich.Invalidate()` das Neuzeichnen an. |
| `Form1.AktualisiereStatus()` | View | Holt Daten über Getter aus dem Model (`GetSchaltphase()`, `HatAnforderung()`, `GetAnzahlFahrzeuge()`) und zeigt sie in `lbl_status` an. |
| `Form1.pbx_malbereich_Paint` | View | Gibt das fertige `theBitmap` in der `PictureBox` (`pbx_malbereich`) auf dem Bildschirm aus. |

---

## 2. Entscheidung: Wo steht `Draw(Bitmap _bitmap)`?

**Unsere Entscheidung:** `Draw(Bitmap _bitmap)` bleibt in den Model-Klassen (`Ampel`, `Fahrzeug`, `Kreuzung`).

**Zwei Gründe für diese Entscheidung:**
1. **Einfachheit:** Jedes Objekt kennt seine eigene Position, Größe, Farbe und seinen Zustand und weiß selbst, wie es gezeichnet wird. Wir brauchen dafür keine vielen zusätzlichen Getter-Methoden für eine eigene View-Klasse.
2. **Vorbereitung auf Vererbung:** Wenn in den nächsten Blöcken verschiedene Fahrzeugtypen (Auto, Bus, Fahrrad) als Unterklassen von `Fahrzeug` dazukommen, können sie `Draw(Bitmap _bitmap)` direkt mit `override` anpassen.

Trotzdem bleibt die wichtigste MVC-Regel eingehalten: Keine Model-Klasse verwendet `System.Windows.Forms` oder kennt ein Steuerelement aus `Form1`.

---

## 3. Testprotokoll (Tests T1–T7)

Die Tests T1–T7 wurden automatisiert direkt gegen die Model-Klassen geprüft (ohne Fenster – ein Vorteil von MVC) und können zusätzlich jederzeit manuell in der gestarteten WinForms-Anwendung überprüft werden.

| Test | Anforderung / Prüffall | Erwartetes Ergebnis | Status | Beobachtung |
| --- | --- | --- | --- | --- |
| **T1** | Startzustand direkt nach Programmstart | Bahnhofstraße = Grün, Schulweg = Rot, Fußgänger = Rot | [x] Bestanden | `Steuerung` startet über `Wechsel(Schaltphase.HauptGruen)` genau in diesem Zustand. |
| **T2** | Schaltreihenfolge der Fahrzeugampeln | Reihenfolge: Grün → Gelb → Rot → Rot-Gelb → Grün | [x] Bestanden | Über einen kompletten Zyklus (380 Takte) für Bahnhofstraße und Schulweg geprüft. |
| **T3** | Dauerbetrieb 5 Minuten (≥ 10.000 Takte bei 30 ms) | Nie `"FEHLER"` in `lbl_status`; `IstSicher()` bleibt immer `true` | [x] Bestanden | 15.000 Takte (> 7,5 Minuten) inkl. zufälliger Tasterklicks ohne einzigen Fehler. |
| **T4** | Fußgängertaster im ungünstigsten Moment | Fußgängerampel wird spätestens nach 100 Takten grün | [x] Bestanden | Für jeden einzelnen der 380 Zyklus-Takte getestet: Maximum = exakt **100 Takte** (bei Klick zu Beginn von `NebenGelb`). |
| **T5** | Fünfmal schnell auf den Taster drücken | Nur genau eine Fußgänger-Grünphase | [x] Bestanden | `anforderung` ist ein `bool`, wird bei `NebenGruen` gelöscht und während `NebenGruen` nicht neu gesetzt. Nächstes `HauptGruen` dauert wieder volle 200 Takte. |
| **T6** | Verhalten an der Haltelinie | Bei Rot/Gelb/Rot-Gelb halten Fahrzeuge vor der Linie; bei Grün fahren sie weiter; wer drüber ist, fährt weiter | [x] Bestanden | Haltelinien `x = 290` und `y = 190` werden nie überfahren; `wartetakte` zählt nur im Zustand `Wartet`. |
| **T7** | Abstand zwischen Fahrzeugen | Kein Fahrzeug überlappt seinen Vordermann (Abstand immer ≥ 10 px) | [x] Bestanden | Über 10.000 Takte Verkehr auf beiden Spuren geprüft: kleinster gemessener Abstand = **10 px**, alle Fahrzeuge außerhalb des Bildes werden sauber entfernt. |
