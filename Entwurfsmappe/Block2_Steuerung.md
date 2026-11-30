# Block 2 – Eine Steuerung für die ganze Kreuzung

## 1. Warum zwei unabhängige Ampeln die Anforderung A2 verletzen

Wenn zwei Ampeln jeweils selbst ihre Takte zählen, wissen sie nichts voneinander und können ihre Phasen nicht aufeinander abstimmen. Sobald die Zeiten nicht genau zusammenpassen oder eine Ampel früher schaltet (z. B. durch einen Taster), laufen beide Ampeln auseinander und zeigen irgendwann gleichzeitig Grün oder Gelb – das verletzt die Sicherheitsregel A2.

---

## 2. Phasenzuordnung in `Steuerung.Wechsel(Schaltphase _neu)`

Alle drei Ampeln werden an genau einer Stelle in der Methode `Wechsel(...)` gesetzt:

| Zustand der Steuerung | Dauer (Takte) | Bahnhofstraße | Schulweg | Fußgänger |
| --- | --- | --- | --- | --- |
| `HauptGruen` | 200 *(oder ≥ 20 bei Taster)* | Grün | Rot | Rot |
| `HauptGelb` | 15 | Gelb | Rot | Rot |
| `AlleRot1` | 15 | Rot | Rot | Rot |
| `NebenRotGelb` | 10 | Rot | Rot-Gelb | Rot |
| `NebenGruen` | 100 | Rot | Grün | Grün |
| `NebenGelb` | 15 | Rot | Gelb | Rot |
| `AlleRot2` | 15 | Rot | Rot | Rot |
| `HauptRotGelb` | 10 | Rot-Gelb | Rot | Rot |

---

## 3. Berechnung der längsten Wartezeit am Fußgängertaster

- **Ungünstigster Moment zum Drücken:** Genau am Anfang des Zustands `NebenGelb` (`takte = 0`), also direkt nachdem die Fußgängerampel gerade von Grün auf Rot umgeschaltet hat.
- Der Merker `anforderung` wird auf `true` gesetzt. Die Steuerung muss nun erst den Rest des Zyklus bis `HauptGruen` durchlaufen, dort die Mindestgrünzeit von 20 Takten einhalten und dann wieder auf `NebenGruen` umschalten:

| Phase bis zum nächsten Fußgänger-Grün | Dauer |
| --- | --- |
| `NebenGelb` | 15 Takte |
| `AlleRot2` | 15 Takte |
| `HauptRotGelb` | 10 Takte |
| `HauptGruen` (Mindestgrün bei `anforderung == true`) | 20 Takte |
| `HauptGelb` | 15 Takte |
| `AlleRot1` | 15 Takte |
| `NebenRotGelb` | 10 Takte |
| **Gesamte maximale Wartezeit** | **100 Takte** |

**Ergebnis:** Bei 30 ms pro Takt sind 100 Takte genau **3,0 Sekunden**. Damit wird die Anforderung **A3** (*„spätestens nach 100 Takten grün“*) in jedem Fall erfüllt.

---

## 4. Zustandsdiagramm der Klasse `Steuerung` (8 Zustände)

```mermaid
stateDiagram-v2
    [*] --> HauptGruen : anforderung = false, takte = 0

    HauptGruen --> HauptGelb : [takte >= 200 oder (anforderung und takte >= 20)] / takte = 0
    HauptGelb --> AlleRot1 : [takte >= 15] / takte = 0
    AlleRot1 --> NebenRotGelb : [takte >= 15] / takte = 0
    NebenRotGelb --> NebenGruen : [takte >= 10] / takte = 0, anforderung = false
    NebenGruen --> NebenGelb : [takte >= 100] / takte = 0
    NebenGelb --> AlleRot2 : [takte >= 15] / takte = 0
    AlleRot2 --> HauptRotGelb : [takte >= 15] / takte = 0
    HauptRotGelb --> HauptGruen : [takte >= 10] / takte = 0
```

> Hinweis: Das Ereignis `TasterDruecken()` setzt in jedem Zustand außer `NebenGruen` den Merker `anforderung = true`. Beim Wechsel nach `NebenGruen` wird `anforderung` wieder auf `false` zurückgesetzt.

---

## 5. Klassendiagramm v1 (`Steuerung` und `Ampel`)

Zu Beginn von Block 2 steuert `Steuerung` die zwei Fahrzeugampeln (`1 — 2 Ampel`) und wird im selben Block um die Fußgängerampel erweitert (`1 — 3 Ampel`).

```mermaid
classDiagram
    class Steuerung {
        -Ampel haupt
        -Ampel neben
        -Ampel fussgaenger
        -Schaltphase schaltphase
        -int takte
        -bool anforderung
        +Steuerung(_haupt, _neben, _fussgaenger)
        +Turn() void
        +Wechsel(_neu: Schaltphase) void
        +IstSicher() bool
        +TasterDruecken() void
        +GetSchaltphase() Schaltphase
        +HatAnforderung() bool
    }

    class Ampel {
        -int x
        -int y
        -Phase phase
        -bool istFussgaenger
        +Ampel(_x, _y, _startPhase, _istFussgaenger)
        +SetPhase(_phase: Phase) void
        +GetPhase() Phase
        +IstGruen() bool
        +Draw(_bitmap: Bitmap) void
    }

    class Schaltphase {
        <<enumeration>>
        HauptGruen
        HauptGelb
        AlleRot1
        NebenRotGelb
        NebenGruen
        NebenGelb
        AlleRot2
        HauptRotGelb
    }

    class Phase {
        <<enumeration>>
        Rot
        RotGelb
        Gruen
        Gelb
    }

    Steuerung "1" --> "3" Ampel : steuert
    Steuerung --> Schaltphase
    Ampel --> Phase
```
