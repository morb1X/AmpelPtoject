# Block 1 – Theorie: Vom Ablauf zum Zustand

## 1. Zustandswörter aus den Anforderungen (A1–A8)

Im Projektauftrag der Gemeinde Hohenwald beschreiben folgende Wörter einen Zustand eines Objekts:

| Anforderung | Zustandswörter im Text | Zugehöriges Objekt |
| --- | --- | --- |
| **A1** | **Rot**, **Rot-Gelb**, **Grün**, **Gelb** | Ampel (Bahnhofstraße, Schulweg) |
| **A2** | **Grün**, **Gelb** | Ampel (querende Richtungen) |
| **A3** | **grün** *(sowie „warten“ und „bei Rot“ im Einleitungstext)* | Fußgängerampel / Fußgänger |
| **A4** | **halten** *(wartet)*, **Rot**, **Gelb**, **fahren** *(fährt)* | Fahrzeug, Ampel |
| **A5** | *(keine neuen Zustände – beschreibt Eigenschaften wie Größe und Geschwindigkeit)* | Fahrzeug |
| **A6** | *(keine neuen Zustände – misst die Zeit im Zustand „wartet“)* | Auswertung / Fahrzeug |
| **A7** | **Nachts** *(Nachtmodus)*, **blinken gelb** *(Gelb-Blinken)* | Steuerung / Ampel |
| **A8** | **Grünphasen** *(Grün)* | Steuerung |

---

## 2. Unterschied zwischen Aktivitätsdiagramm und Zustandsdiagramm

1. Beide Diagramme zeigen, wie sich etwas im Programm verändert, und nutzen dafür Kästchen, Pfeile, einen Startpunkt und Bedingungen.
2. Ein Aktivitätsdiagramm beschreibt einen Ablauf Schritt für Schritt (Verben wie „Taster drücken“ oder „gehen“), während ein Zustandsdiagramm zeigt, in welchem Zustand ein einzelnes Objekt gerade ist (z. B. „Grün“, „Rot“ oder „Wartet“).
3. Im Zustandsdiagramm löst ein Ereignis oder eine Bedingung (Wächter in eckigen Klammern) den Wechsel in den nächsten Zustand aus, sodass Sprünge und dauerhafte Schleifen viel übersichtlicher sind als im Aktivitätsdiagramm.

---

## 3. Aktivitätsdiagramm: „Fußgänger quert die Bahnhofstraße“

```mermaid
flowchart TD
    Start((Start)) --> A["Taster drücken"]
    A --> B["An der Ampel warten"]
    B --> C{"Ist die Fußgängerampel grün?"}
    C -- "Nein" --> B
    C -- "Ja" --> D["Über die Bahnhofstraße gehen"]
    D --> Ende(((Ende)))
```

---

## 4. Zustandsdiagramm: Ampel Bahnhofstraße (Block 1)

Die Ampel startet im Zustand `Gruen` und schaltet zeitgesteuert in Takten weiter. Nach jedem Wechsel beginnt der Zähler `takte` wieder bei `0`. Weil die Ampel immer weiterläuft, hat das Diagramm keinen Endzustand.

```mermaid
stateDiagram-v2
    [*] --> Gruen : takte = 0
    Gruen --> Gelb : [takte >= 80] / takte = 0
    Gelb --> Rot : [takte >= 30] / takte = 0
    Rot --> RotGelb : [takte >= 100] / takte = 0
    RotGelb --> Gruen : [takte >= 20] / takte = 0
```
