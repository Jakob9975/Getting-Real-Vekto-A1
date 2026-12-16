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

1. Værkstedsmedarbejderen vælger at registrere en ny cykel.
2. Systemet beder om cyklens mærke og model.
3. Værkstedsmedarbejderen indtaster mærke og model.
4. Systemet validerer oplysningerne og beder om den kunde, cyklen tilhører.
5. Værkstedsmedarbejderen angiver kundens telefonnummer eller navn.
6. Systemet viser de kunder, der matcher.
7. Værkstedsmedarbejderen vælger kunden fra listen.
8. Værkstedsmedarbejderen bekræfter registreringen.
9. Systemet gemmer cyklen tilknyttet kunden og bekræfter, at cyklen er registreret.

## Extensions

**\*a. Værkstedsmedarbejderen annullerer registreringen:**
1. Systemet afslutter registreringen uden at gemme cyklen.

**4a. Mærke eller model mangler:**
1. Systemet angiver, at mærke eller model mangler.
2. Værkstedsmedarbejderen udfylder de manglende oplysninger.
3. Forløbet fortsætter ved trin 4.

**6a. Der findes ingen kunde med det angivne telefonnummer eller navn:**
1. Systemet viser ingen kunder.
2. Værkstedsmedarbejderen angiver et andet telefonnummer eller navn, og forløbet fortsætter ved trin 6. Hvis kunden ikke er registreret, afbrydes forløbet, og kunden oprettes først via *Use Case 1: Registrer kunde*.


## Special requirements

- Registreringen skal kunne klares på under ét minut, mens kunden står ved disken.
- Data skal være bevaret efter genstart af systemet.

## Technology and data variations

- Kunden kan findes via telefonnummer eller navn.

## Frequency of occurrence

Flere gange dagligt, hver gang en ny cykel kommer ind på værkstedet.

## Open issues

- Skal stelnummer registreres for entydig identifikation?
- Skal en cykel kunne skifte ejer?
