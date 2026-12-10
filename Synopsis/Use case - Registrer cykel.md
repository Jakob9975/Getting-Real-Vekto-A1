# Use Case 2: Registrer cykel

**Formål:** At knytte en cykel entydigt til den rigtige kunde, så værkstedet kan genfinde cyklen ved reparation og udlevering. Det giver færre forvekslede og glemte cykler.

**Scope:** Vektos værkstedssystem

**Level:** User goal

**Primary Actor:** Værkstedsmedarbejder

## Stakeholders and interests

- **Værkstedsmedarbejder:** vil hurtigt og uden fejl kunne knytte en cykel til den rigtige kunde, så cyklen senere kan genfindes.
- **Kunde:** vil have sin cykel registreret korrekt på sig selv, så den ikke bliver forvekslet med andres og bliver udleveret til den rigtige.
- **Ejer:** vil have pålidelige oplysninger om cykler og deres ejere, så færre cykler bliver forvekslet eller efterladt uden at nogen ved, hvis de er.

## Preconditions

Kunden er registreret i systemet.

## Success guarantee

Cyklen er gemt med mærke og model og er tilknyttet kunden. Den kan genfindes via kunden.

## Main scenario

1. Medarbejderen vælger at registrere en ny cykel.
2. Systemet beder om cyklens mærke og model.
3. Medarbejderen indtaster mærke og model.
4. Systemet validerer oplysningerne og beder om den kunde, cyklen tilhører.
5. Medarbejderen angiver kundens telefonnummer.
6. Systemet finder kunden og viser kundens navn til kontrol.
7. Medarbejderen bekræfter registreringen.
8. Systemet gemmer cyklen tilknyttet kunden og bekræfter, at cyklen er registreret.

## Extensions

**\*a. Medarbejderen annullerer registreringen:**
1. Systemet afslutter registreringen uden at gemme cyklen.

**4a. Mærke eller model mangler:**
1. Systemet angiver, hvilke oplysninger der mangler.
2. Medarbejderen udfylder dem.
3. Forløbet fortsætter ved trin 4.

**6a. Der findes ingen kunde med telefonnummeret:**
1. Systemet meddeler, at kunden ikke blev fundet.
2. Medarbejderen angiver et andet telefonnummer, og forløbet fortsætter ved trin 6. Hvis kunden ikke er registreret, afbrydes forløbet, og kunden oprettes først via *Registrer kunde*.

**7a. Den viste kunde er forkert:**
1. Medarbejderen angiver et nyt telefonnummer.
2. Forløbet fortsætter ved trin 6.

**8a. Cyklen kan ikke gemmes:**
1. Systemet meddeler, at cyklen ikke blev gemt, og beholder de indtastede oplysninger.
2. Medarbejderen prøver igen fra trin 7.

## Special requirements

- Registreringen skal kunne klares på under ét minut, mens kunden står ved disken.
- Data skal være bevaret efter genstart af systemet.

## Technology and data variations

- Kunden kan findes via telefonnummer.

## Frequency of occurrence

Flere gange dagligt, hver gang en ny cykel kommer ind på værkstedet.

## Open issues

- Skal stelnummer registreres for entydig identifikation?
- Skal en cykel kunne skifte ejer?
