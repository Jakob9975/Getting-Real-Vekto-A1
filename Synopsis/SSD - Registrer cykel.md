# SSD: Registrer cykel

Systemsekvensdiagrammet viser de hændelser, som værkstedsmedarbejderen sender til systemet i hovedscenariet af use case 2 *Registrer cykel*. Systemet er en sort boks (`:System`), så diagrammet viser, hvad systemet skal kunne, og ikke hvordan det gør det (Larman kap. 10).

Diagrammet er tegnet i PlantUML: `SSD - Registrer cykel.puml`.

## Sporbarhed til use casen

| Systemoperation | Use case-trin | Retur |
|---|---|---|
| `indtastCykeloplysninger(mærke, model)` | Trin 3-4: medarbejderen indtaster mærke og model, og systemet validerer | (ingen) |
| `angivKunde(telefonnummerEllerNavn)` | Trin 5-6: medarbejderen angiver kunden, og systemet viser de kunder, der matcher | matchende kunder |
| `vælgKunde(kunde)` | Trin 7: medarbejderen vælger kunden fra listen | (ingen) |
| `bekræftRegistrering()` | Trin 8-9: medarbejderen bekræfter, og systemet gemmer cyklen | bekræftelse på, at cyklen er registreret |

## Valg og afgrænsning

- **Kun hovedscenariet.** Extensions kommer ikke med. Skal en af dem vises, får den sit eget SSD.
- **Trin 1 er ingen systemoperation.** At vælge at registrere en ny cykel er kun navigation i brugerfladen. Der sendes ingen data, og der ændres ingen tilstand. Cyklen bliver først oprettet ved `bekræftRegistrering`.
- **Ingen retur efter `vælgKunde`.** Use casen har intet systemsvar mellem trin 7 og 8, så diagrammet viser heller ikke noget.
- **Gem kræver en valgt kunde.** At der først kan gemmes, når en kunde er valgt, er ikke en besked i SSD'et. Det står som precondition i kontrakten for `bekræftRegistrering` og bliver til `CanExecute` på kommandoen i ViewModel'en.
- **Navne efter hensigt.** Operationerne er navngivet efter, hvad medarbejderen vil (`angivKunde`), og ikke efter, hvordan brugerfladen virker (fx `klikSøg`). Så holder navnene, selvom brugerfladen ændres.
- **Kontrakt.** Der skrives kun en kontrakt (SOC) for `bekræftRegistrering`, fordi det er den eneste operation, der ændrer tilstanden i domænemodellen: en Cykel oprettes med mærke og model og knyttes til en Kunde. `indtastCykeloplysninger` og `vælgKunde` husker kun medarbejderens indtastning og valg, indtil registreringen bekræftes. `angivKunde` er kun en søgning.
- **Videre til design.** De fire operationer går igen med samme navne i sekvensdiagrammerne (SD) og som metoder/commands i ViewModel'en.
