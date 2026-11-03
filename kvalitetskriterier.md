## Fælles kriterier
- **Komplethed:** Er alle relevante elementer med, og er alle felter udfyldt?
- **Konsistens:** Er navne, typer og relationer ens på tværs af artefakter i samme fase?
- **Korrekthed:** Er indholdet fagligt rigtigt, og følger det notationens regler?
- **Sporbarhed:** Kan elementet spores tilbage til et krav/use case og frem til det, der realiserer det?
- **Interaktion:** Passer artefakten sammen med dem, den er koblet til (fx SSD ↔ SOC, DCD ↔ SD)?
## Analyse
Sprog: Dansk
### Use case
- _Komplethed:_ Alle aktører og mål er dækket. Hver use case har hovedforløb, alternativer, undtagelser, prækonditioner og postkonditioner.
- _Konsistens:_ Navne i diagrammet svarer til beskrivelserne. `include`/`extend` modsiger ikke hinanden.
- _Korrekthed:_ Use cases beskriver aktørens mål, ikke implementering. Granulariteten er ensartet.
- _Sporbarhed:_ Hver use case har en kilde (interessent/krav) og er linket til SSD.
- _Interaktion:_ Use cases stemmer overens med SSD'ernes systemhændelser.
### Domænemodel
- _Komplethed:_ Alle begreber fra use cases findes. Attributter og relationer har multipliciteter.
- _Konsistens:_ Navngivningen er ens med en begrebsordbog. Multipliciteter modsiger ikke hinanden.
- _Korrekthed:_ Begreberne tilhører domænet og ikke softwarelaget. Relationerne er faktisk rigtige i virkeligheden.
- _Sporbarhed:_ Hvert begreb kan føres tilbage til en use case eller et krav.
- _Interaktion:_ Begreberne bruges korrekt i SOC'ernes pre- og postkonditioner.
### Objektmodel
- _Komplethed:_ Alle systemrelevante klasser fra domænemodellen er med, og de har nødvendige attributter og tilstande.
- _Konsistens:_ Relationer og multipliciteter er de samme som i domænemodellen, medmindre der er begrundet afvigelse.
- _Korrekthed:_ Attributter, tilstande og ansvar giver mening for systemet.
- _Sporbarhed:_ Hver klasse er mappet til en domæneklasse.
- _Interaktion:_ Objektmodellen understøtter de operationer, der optræder i SSD'erne og SOC'erne.
### Systemsekvensdiagram (SSD)
- _Komplethed:_ Alle systemhændelser fra use casens hovedforløb er med.
- _Konsistens:_ Hændelsesnavne og parametre svarer til SOC'erne og bruger use casens terminologi.
- _Korrekthed:_ Systemet er en sort boks. Der er ingen interne objekter, og hændelserne er aktørhandlinger.
- _Sporbarhed:_ Diagrammet refererer til den use case eller det scenarie, det beskriver.
- _Interaktion:_ Hver systemhændelse har en tilsvarende SOC.
### Systemoperationskontrakt (SOC)
- _Komplethed:_ Alle operationer fra SSD'et har en kontrakt. Felterne Operation, Use case, Prækonditioner og Postkonditioner er udfyldt.
- _Konsistens:_ Postkonditionerne bruger domænemodellens navne. Kontrakterne modsiger ikke hinanden.
- _Korrekthed:_ Postkonditionerne beskriver den tilstand, der opnås efter operationen, ikke en algoritme. Prækonditionerne er realistiske.
- _Sporbarhed:_ Kontrakten er koblet til SSD-hændelsen og use casen.
- _Interaktion:_ Postkonditionerne kan realiseres af designet (SD).

## Design
Sprog: Engelsk
### Pakkediagram (PD)
- _Komplethed:_ Alle klasser fra DCD'et er placeret i en pakke.
- _Konsistens:_ Afhængighederne er acykliske, og lagreglerne overholdes.
- _Korrekthed:_ Pakkernes ansvar er sammenhængende (høj kohæsion) og afhængighederne er få (lav kobling).
- _Sporbarhed:_ Hver pakke kan knyttes til et analyseområde eller en gruppe af use cases.
- _Interaktion:_ Pakkeafhængigheder svarer til de kald, der ses i sekvensdiagrammerne.
### Designklassediagram (DCD)
- _Komplethed:_ Alle klasser fra analysen er med, og tekniske klasser (fx GUI og DAO) er tilføjet hvor det er relevant. Attributter og metoder har typer og synlighed.
- _Konsistens:_ Multipliciteter og navigérbarhed passer med domænemodellen og SD'erne.
- _Korrekthed:_ Arv og komposition er brugt rigtigt. Typer og synlighed er korrekte.
- _Sporbarhed:_ Hver designklasse er mappet til en analyseklasse. Hver metode kan knyttes til en besked i et SD.
- _Interaktion:_ Hver besked i SD'erne findes som operation i DCD'et, og omvendt.
### Sekvensdiagram (SD)
- _Komplethed:_ Alle postkonditioner fra SOC'erne er realiseret. Returværdier og fejlhåndtering (`alt`/`opt`) er med.
- _Konsistens:_ Operationsnavne og parametre passer med DCD'et. Aktiveringsbjælker er korrekte.
- _Korrekthed:_ Rækkefølgen er logisk. Der sendes ikke beskeder til metoder, der ikke findes, og synlighed respekteres.
- _Sporbarhed:_ Diagrammet refererer til SOC'en og use casen.
- _Interaktion:_ Kald matcher DCD'et og pakkeafhængighederne.

## Kode
Sprog: Engelsk
- _Komplethed:_ Alle klasser, operationer og attributter fra DCD'et er implementeret.
- _Konsistens:_ Navne og signaturer er identiske med modellen.
- _Korrekthed:_ Koden kan kompileres/køres, og tests dækker SOC'ernes postkonditioner.
- _Sporbarhed:_ Klasser og metoder har kommentarer eller docstrings med reference til modelelementet.
- _Interaktion:_ Kodens kald følger sekvensdiagrammerne.

Navngivning på UCL

| Casing style     | Used for                                                                   |
| ---------------- | -------------------------------------------------------------------------- |
| PascalCase       | Classes, **public** methods, properties, enums, namespaces                 |
| camelCase        | **private** methods, non-backing fields, method arguments, local variables |
| _camelCase       | private backing fields                                                     |
| UPPER_SNAKE_CASE | const fields and static readonly constants                                 |
