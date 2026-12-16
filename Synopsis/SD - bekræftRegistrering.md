# SD: bekræftRegistrering

Sekvensdiagrammet viser, hvordan systemoperationen `bekræftRegistrering()` fra SSD'et for use case 2 *Registrer cykel* bliver udført af objekterne i koden. SSD'et viser systemet som en sort boks. Her åbnes boksen, så man kan se, hvilke objekter der samarbejder om at opfylde kontrakten SOC1 (Larman kap. 15 og 18).

Diagrammet er tegnet i PlantUML: `SD - bekræftRegistrering.puml`. Notationen følger UML 2.5.1. Teksten i diagrammet er på engelsk ligesom koden, så rammen hedder `sd confirmRegistration`.

Der er kun ét SD, fordi `bekræftRegistrering` er den eneste systemoperation med en kontrakt. Se `SOC - Registrer cykel.md`.

## Sporbarhed

| Element i SD'et | SSD / SOC1 | Use case | Kode |
|---|---|---|---|
| Rammen `sd confirmRegistration` | Systemoperationen `bekræftRegistrering()` i SSD'et | Trin 8 | `saveBtn` bundet til `SaveBicycleCommand` i `AddBicycleWindow.xaml` |
| Found message `Execute(vm)` | | Trin 8 | WPF kalder `SaveBicycleCommand.Execute`, når der klikkes på "Gem cykel" |
| Note: `CanExecute(vm)` = `vm.CanSave` | Præbetingelserne | Trin 3 og 7 | `SaveBicycleCommand.CanExecute` og `EditBicycleViewModel.Validate()` |
| `Save()` | | Trin 9 | `SaveBicycleCommand.Execute` kalder `EditBicycleViewModel.Save()` |
| `SelectedCustomer` → `Customer` | Den valgte kunde *k* | Trin 7 | `CustomerList.SelectedCustomer.Customer` |
| `create(Make, Model, owner)` | *c* blev oprettet, mærke og model blev sat, *c* blev knyttet til *k* | Trin 9 | `new Bicycle(Make, Model, owner)` |
| `CreateBicycle(c)` | *c* kan genfindes (success guarantee) | Trin 9 | `BicycleRepository.CreateBicycle` |
| `Saved()` til rammens kant | Output i SOC1 og retur i SSD'et | Trin 9 | `Saved`-eventet i `EditBicycleViewModel.Save()`. `AddBicycleWindow.OnSaved()` abonnerer på det og viser "Cyklen er gemt!" |

Alle tre postbetingelser i SOC1 opfyldes af én besked: konstruktøren til `Bicycle` sætter både `Make`, `Model` og `Owner`.

## Valg og afgrænsning

- **Rammen bærer systemoperationen.** `sd confirmRegistration` er `bekræftRegistrering()` fra SSD'et og SOC1, oversat til engelsk. Systemoperationen er ikke en besked i SD'et, fordi ingen klasse har en operation med det navn. En besked i et SD skal være et kald af en operation, som modtageren har.
- **Found message `Execute(vm)`.** Når der klikkes på "Gem cykel", er det WPF, der kalder `Execute` på kommandoen. Afsenderen er altså ikke en af vores klasser, og derfor er beskeden en found message med en udfyldt kugle i starten (Larman kap. 15). Medarbejderen er ikke tegnet, fordi SSD'et allerede viser, hvem der starter operationen.
- **CanExecute er en note og ikke en besked.** WPF kalder `CanExecute` løbende, når brugerfladen ændres, og ikke i det øjeblik, der klikkes. Derfor er den vist som en note, der peger tilbage til præbetingelserne i SOC1.
- **Ingen returbesked til medarbejderen.** En found message har ingen afsender, som der kan svares til. Bekræftelsen fra SSD'et vises i stedet som `Saved()`, der går ud til rammens kant.
- **Viewet er ikke tegnet.** `AddBicycleWindow` og `MessageBox` er udeladt, så diagrammet kun viser ViewModel og Model. `Saved()` går ud gennem en *gate* i rammens kant, som UML 2.5.1 tillader for beskeder, der forlader interaktionen. Det passer med koden: ViewModel'en ved ikke, hvem der modtager eventet, fordi viewet selv abonnerer på det. Det er ikke en *lost message*, for den ville betyde, at beskeden aldrig når frem.
- **Svarbeskeder efter UML 2.5.1.** En svarbesked skrives `mål = beskednavn : returværdi`. Derfor står der `selected = SelectedCustomer`, `owner = Customer` og `Save() : true`. Kald uden returværdi har ingen svarbesked.
- **Create-beskeden er stiplet med åben pilespids**, som UML 2.5.1 kræver for en besked, der opretter et objekt. Livslinjen for `c : Bicycle` starter i højde med beskeden.
- **Kald til objektet selv har en indlejret aktiveringssøjle**, fx `Validate()`.
- **Properties som beskeder.** `SelectedCustomer` og `Customer` er C#-properties. Strengt taget kalder en UML-besked en operation, men en C#-property er en get-metode. Navnene er beholdt, så de passer med koden og DCD'et. Larman ville skrive `getSelectedCustomer()`.
- **`BicycleList.Add(c)` er udeladt.** At repositoryet lægger cyklen i sin liste, er en detalje inde i `CreateBicycle`. Den ville kræve en ekstra livslinje uden at fortælle noget nyt.
- **Navne på livslinjer.** Et objekt får kun et navn, hvis diagrammet henviser til det: `vm` er argument i `Execute(vm)`, `selected` er målet for svaret fra `SelectedCustomer`, og `c` er argument i `CreateBicycle(c)`. De andre objekter er anonyme, fx `:CustomerListViewModel`.
- **Kun hovedscenariet.** `Save()` har en ekstra kontrol, der returnerer `false`, hvis der ikke kan gemmes. Den er ikke vist, fordi kommandoen ikke kan udføres, før `CanSave` er sand.
- **ViewModel'en er controller.** Kommandoen kalder bare videre. `EditBicycleViewModel` er det første objekt under brugerfladen, der tager imod systemoperationen og styrer resten (GRASP Controller, Larman kap. 17).
- **Creator.** `EditBicycleViewModel` opretter `Bicycle`, fordi den har de data, cyklen skal have: mærke, model og den valgte kunde (GRASP Creator). `BicycleRepository` får det færdige objekt og gemmer det i sin liste.
- **Persistens er ikke med.** Cyklen bliver ikke skrevet til fil i denne operation. Det sker, når programmet lukkes: `MainWindow.Closing` kalder `MainViewModel.SaveAll()`, som kalder `BicycleRepository.SaveToFile()`. Det opfylder det særlige krav om, at data er bevaret efter genstart, men er en separat sekvens.

## Kvalitetssikring

| Kriterium | Det har vi tjekket |
|---|---|
| Konsistens med SSD | Rammen hedder `confirmRegistration`, som er `bekræftRegistrering()` fra SSD'et, og bekræftelsen fra SSD'et er `Saved()` ud til rammens kant |
| Kontrakten er opfyldt | Hver postbetingelse i SOC1 kan peges ud på en besked i diagrammet |
| Konsistens med DCD | Alle klasser, metoder, properties og eventet `Saved` i SD'et findes i `DCD - Registrer cykel.puml` |
| Konsistens med koden | Beskederne har samme navne og samme rækkefølge som i `EditBicycleViewModel.Save()` |
| UML 2.5.1-notation | `sd`-ramme, found message med kugle, besked ud gennem en gate, svarbeskeder med `mål = navn : værdi`, stiplet create-besked og indlejrede aktiveringssøjler |
| Lagdeling (MVVM) | Diagrammet viser kun ViewModel → Model. Model-laget kalder aldrig op i lagene. `Saved()` går ud af rammen som et event, så ViewModel'en kender ikke viewet |
