# Block 3 – Verkehr kommt

## 1. Algorithmus „Haltelinie und 10 Pixel Abstand halten“ (Pseudocode)

Jedes Fahrzeug kennt seine Front (`Vorne()`) und sein Heck (`Hinten()`). In der Liste ist der Vordermann von `liste[i]` immer das Element `liste[i - 1]`.

```text
Methode Turn(ampel, haltelinie, vordermann)
    mussHalten = falsch
    vorne = Vorne()

    // 1. Prüfung: Haltelinie bei Rot, Gelb oder Rot-Gelb
    falls vorne <= haltelinie und (vorne + speed) > haltelinie und ampel ist nicht Gruen
        mussHalten = wahr

    // 2. Prüfung: Mindestens 10 Pixel Abstand zum Vordermann
    falls vordermann != null und (vordermann.Hinten() - (vorne + speed)) < 10
        mussHalten = wahr

    // Zustand und Position aktualisieren
    falls mussHalten
        zustand = Wartet
        wartetakte = wartetakte + 1
    sonst
        zustand = Faehrt
        bewege Fahrzeug um speed nach vorne
```

---

## 2. Warum das Entfernen aus der Liste rückwärts läuft

Beim Entfernen von Fahrzeugen, die das Bild verlassen haben, läuft die Schleife von hinten nach vorne (`for (int i = liste.Count - 1; i >= 0; i--)`).

Wenn man stattdessen vorwärts von `0` bis `Count - 1` laufen würde und ein Element an der Stelle `i` löscht, rutschen alle folgenden Elemente um eine Position nach links. Im nächsten Schritt erhöht sich `i` um 1, sodass das nachgerutschte Fahrzeug übersprungen und nicht geprüft wird. Durch die Rückwärtsschleife verschieben sich nur Elemente, die schon geprüft wurden – kein Fahrzeug wird ausgelassen.

---

## 3. Zustandsdiagramm eines Fahrzeugs

```mermaid
stateDiagram-v2
    [*] --> Faehrt : neues Fahrzeug am Spuranfang

    Faehrt --> Wartet : [vor Haltelinie und Ampel nicht Gruen]
    Faehrt --> Wartet : [Abstand zum Vordermann < 10 px]
    Wartet --> Faehrt : [Ampel Gruen / frei und Abstand >= 10 px]
    Faehrt --> [*] : [ausserhalb des Bildes]
```

> Hinweis: Der Zähler `wartetakte` wird nur im Zustand `Wartet` bei jedem Takt um 1 erhöht.

---

## 4. Klassendiagramm v2 (mit `Kreuzung` und `Fahrzeug`)

```mermaid
classDiagram
    class Kreuzung {
        -Steuerung steuerung
        -List~Fahrzeug~ bahnhofstrasse
        -List~Fahrzeug~ schulweg
        -Random zufall
        +Kreuzung()
        +Turn() void
        +Draw(_bitmap: Bitmap) void
        +GetAnzahlFahrzeuge() int
    }

    class Steuerung {
        -Ampel haupt
        -Ampel neben
        -Ampel fussgaenger
        -Schaltphase schaltphase
        -int takte
        -bool anforderung
        +Turn() void
        +Wechsel(_neu: Schaltphase) void
        +IstSicher() bool
        +TasterDruecken() void
    }

    class Ampel {
        -int x
        -int y
        -Phase phase
        -bool istFussgaenger
        +SetPhase(_phase: Phase) void
        +GetPhase() Phase
        +IstGruen() bool
        +Draw(_bitmap: Bitmap) void
    }

    class Fahrzeug {
        #int x
        #int y
        #int speed
        #int laenge
        #int breite
        #int wartetakte
        #FahrzeugZustand zustand
        #Richtung richtung
        +Vorne() int
        +Hinten() int
        +Turn(_ampel, _haltelinie, _vordermann) void
        +IstAusserhalb(_breite, _hoehe) bool
        +Draw(_bitmap: Bitmap) void
    }

    Kreuzung "1" --> "1" Steuerung : besitzt
    Steuerung "1" --> "3" Ampel : schaltet
    Kreuzung "1" --> "0..*" Fahrzeug : verwaltet Spuren
```
