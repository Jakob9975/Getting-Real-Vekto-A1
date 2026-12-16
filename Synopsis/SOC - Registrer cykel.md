# SOC: Registrer cykel

Systemoperationskontrakten beskriver, hvad der er ændret i domænet, efter at en systemoperation fra SSD'et for use case 2 *Registrer cykel* er udført. Den beskriver *hvad* der er sket med objekter, attributter og links, og ikke *hvordan* softwaren gør det (Larman s. 181 og 186). Postbetingelserne er skrevet i datid, fordi de er observationer af tilstanden bagefter (Larman s. 185-186).

Der er kun en kontrakt, fordi `bekræftRegistrering` er den eneste operation i SSD'et, der ændrer noget i domænet. Se valget i `SSD - Registrer cykel.md`.

## Kontrakt SOC1: bekræftRegistrering

**Operation:** `bekræftRegistrering()`

**Henvisning:** UC2 Registrer cykel, hovedscenariet trin 8-9.

**Præbetingelser:**
- Mærke og model er indtastet med `indtastCykeloplysninger` og er udfyldt.
- En eksisterende kunde er valgt med `vælgKunde`.

**Postbetingelser:**
- Et Cykel-objekt *c* blev oprettet. *(instans oprettet)*
- *c*.mærke og *c*.model blev sat til det mærke og den model, der blev indtastet. *(attributter ændret)*
- *c* blev knyttet til det Kunde-objekt *k*, der blev valgt. *(link dannet)*

**Output:** Bekræftelse på, at cyklen er registreret.

## Sporbarhed

| Postbetingelse | Use case | Domænemodel | Kode |
|---|---|---|---|
| *c* blev oprettet | Trin 9 | Klassen **Cykel** | `new Bicycle(...)` og `_bicycleRepo.CreateBicycle(...)` i `EditBicycleViewModel.Save()` |
| mærke og model blev sat | Trin 3 og 9 | Attributterne mærke og model | Argumenterne `Make` og `Model` til `Bicycle`-konstruktøren |
| *c* blev knyttet til *k* | Trin 7 og 9 | Associationen **ejer** | Argumentet `owner` sætter `Bicycle.Owner` |

Præbetingelserne svarer til `CanSave` i `EditBicycleViewModel`, som `SaveBicycleCommand.CanExecute` bruger. Knappen kan ikke bruges, før mærke og model er udfyldt, og en kunde er valgt.

## Valg og afgrænsning

- **Kun en kontrakt.** `indtastCykeloplysninger` og `vælgKunde` husker kun medarbejderens indtastning og valg i ViewModel'en, indtil registreringen bekræftes. `angivKunde` er en søgning. Ingen af dem ændrer domænet, så en kontrakt ville ikke gøre noget klarere (Larman s. 188).
- **Udfyldt mærke og model er en præbetingelse.** Normalt skal det, en operation selv kontrollerer, ikke være en præbetingelse (SU22). Her er det kontrolleret, før `bekræftRegistrering` kan kaldes, fordi Gem-knappen først kan bruges, når `CanSave` er sand. Extension 4a hører derfor til `indtastCykeloplysninger` og ikke til denne kontrakt.
- **Multipliciteten holder.** *c* bliver oprettet og knyttet til *k* i samme operation. Der findes derfor ikke på noget tidspunkt en registreret cykel uden ejer, som multipliciteten `1` ved Kunde kræver.
- **Ingen persistens.** At cyklen gemmes i en fil, er design og hører til SD'et og Model-laget, ikke til kontrakten.

## Kvalitetssikring

| Kriterium | Det har vi tjekket |
|---|---|
| Konsistens med SSD | Navnet er det samme som i SSD'et |
| Reelle præbetingelser | Præbetingelserne er sikret af de tidligere operationer og af `CanSave`, før operationen kan kaldes |
| Rigtig slags postbetingelser | Kun instans, attributter og link, skrevet i datid. Bekræftelsen står under *Output* |
| Konsistens med domænemodellen | Cykel, mærke, model og *ejer* findes i domænemodellen |
| Komplethed | Linket, som er den mest almindelige glemte postbetingelse (Larman s. 189), er med |
| Sporbarhed til kode | Hver postbetingelse kan peges ud i `EditBicycleViewModel.Save()` |
| Kontrol med objektmodeller | Hver postbetingelse skal kunne ses som en forskel mellem objektmodellen før og efter operationen |
