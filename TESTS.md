# Tests – Frosty Targets

## Testfälle

1) Punktewerte
Erwartet: Der Schneemann gibt 10 Punkte, das Geschenk 20 und der Eisblock zieht 10 ab.
Ergebnis: Die Punkte stimmen. Bestanden.

2) Zweimal auf dasselbe Ziel klicken
Erwartet: Das Ziel zählt nur einmal.
Ergebnis: Der zweite Klick gibt keine Punkte. Bestanden.

3) Spawn-Verteilung bei 2000 Zielen
Erwartet: Ungefähr 60 % Schneemänner, 30 % Eisblöcke und 10 % Geschenke.
Ergebnis: 59,1 % Schneemänner, 31,3 % Eisblöcke und 9,7 % Geschenke. Bestanden.

4) Zufallsposition bei 2000 Zielen
Erwartet: Alle Ziele erscheinen innerhalb des Spielfelds.
Ergebnis: Kein Ziel war außerhalb. Bestanden.

5) Countdown
Erwartet: Die Zeit läuft in Sekunden herunter.
Ergebnis: Nach ungefähr 16,5 Sekunden waren noch 43,5 Sekunden übrig. Bestanden.

6) Ende der Runde
Erwartet: Es erscheinen keine neuen Ziele und das Ergebnis wird angezeigt.
Ergebnis: Die Runde endet und der Highscore wird angezeigt. Bestanden.

7) Grenzfall: Treffer beim Zeitablauf
Erwartet: Nach dem Ende gibt es keine Punkte mehr.
Ergebnis: Der Klick auf ein übriges Ziel ändert nichts. Bestanden.

8) Neustart
Erwartet: Die Punkte stehen auf 0, die Zeit auf 60 und es erscheinen wieder Ziele.
Ergebnis: Alles wird richtig zurückgesetzt. Bestanden.

9) Grenzfall: Ziel knapp außerhalb vom Rand
Erwartet: Das Ziel fliegt zurück ins Spielfeld.
Ergebnis: Das Ziel blieb am Rand hängen. Fehler gefunden.

## Fehler und Behebung

Ein Ziel konnte am Rand hängen bleiben und zittern, weil sich die Richtung immer wieder umgedreht hat. Das habe ich in `Target.cs` mit `Mathf.Clamp` behoben, wodurch das Ziel nicht mehr aus dem Spielfeld kommt.

Danach habe ich Test 9 wiederholt, auch am unteren Rand. Die Ziele sind wieder zurück ins Spielfeld geflogen.
