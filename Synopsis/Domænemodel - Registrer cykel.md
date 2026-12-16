# Domænemodel: Registrer cykel

Domænemodellen viser de begreber fra virkeligheden, som use case 2 *Registrer cykel* arbejder med. Den er tegnet uden metoder, datatyper og id'er, fordi den beskriver Vektos værksted og ikke softwaren (Larman s. 134-136).

Diagrammet er tegnet i PlantUML: `Domænemodel - Registrer cykel.puml`.

*Læses: En kunde ejer nul eller flere cykler. En cykel ejes af præcis én kunde.*

## Sporbarhed til use casen

| Element i modellen | Kommer fra use casen |
|---|---|
| **Kunde** (navn, telefonnummer) | Trin 5-6: kunden findes via telefonnummer eller navn, og navnet vises til kontrol |
| **Cykel** (mærke, model) | Trin 2-3 og success guarantee: cyklen gemmes med mærke og model |
| **ejer**, multiplicitet `1` ved Kunde | Formål og trin 8: cyklen skal knyttes entydigt til den rigtige kunde |
| Multiplicitet `0..*` ved Cykel | Precondition: kunden er registreret, før cyklen bliver det, så en kunde kan have nul cykler |

## Valg og afgrænsning

- **Værkstedsmedarbejder er ikke med.** Medarbejderen er primær aktør, men use casen kræver ikke, at værkstedet husker, hvem der registrerede cyklen. Associationer tages kun med, hvis forbindelsen skal huskes (Larman s. 150-151).
- **Ingen id-attributter** som `kundeId` eller `cykelId`. De findes kun i softwaren og hører til designet (DCD).
- **Åbent spørgsmål:** Hvis kunden beslutter, at stelnummer skal registreres (use casens open issues), tilføjes `stelnummer` som attribut på Cykel.
