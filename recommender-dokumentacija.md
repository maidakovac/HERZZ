# Sistem preporuke – HERZZ

## Pristup

Sistem koristi **rule-based** algoritam. Za svaku uslugu računa zbir pet signala, a klijentu prikazuje pet usluga s najvećim zbirom i objašnjenje zašto su preporučene.

Preporučuju se samo aktivne usluge koje pruža bar jedna aktivna radnica. Izostavljaju se usluge za koje klijent već ima budući termin.

## Signali i težine

Svaki signal ima vrijednost od 0 do 1 i množi se svojom težinom.

| Signal | Kako se računa | Težina |
|---|---|---|
| Omiljena vrsta usluge | udio završenih termina klijenta u toj vrsti usluge | 0,4 |
| Pregledi | broj pregleda usluge u zadnjih 30 dana / najveći broj pregleda jedne usluge tog klijenta | 0,2 |
| Popularnost | broj završenih termina usluge / najveći broj u salonu | 0,2 |
| Prihod | prihod od usluge / najveći prihod jedne usluge u salonu | 0,1 |
| Ocjena | prosječna ocjena usluge / 5 | 0,1 |

`ocjena preporuke = Σ (signal × težina)`

## Objašnjenje

Klijentu se prikazuje tekst signala koji je najviše doprinio zbiru, npr. „Preporučeno jer često birate usluge iz grupe Frizure.“

Nov klijent nema historiju ni preglede, pa za njega odlučuju popularnost, prihod i ocjena.

## Primjer

Klijent ima 10 završenih termina, od toga 8 iz grupe Frizure. Feniranje je pogledao jednom, a najgledaniju uslugu dva puta. Feniranje ima 20 od najviše 25 završenih termina, 300 od najviše 1500 KM prihoda i prosječnu ocjenu 4,5.

| Signal | Vrijednost | Težina | Doprinos |
|---|---|---|---|
| Omiljena vrsta usluge | 0,8 | 0,4 | 0,32 |
| Pregledi | 0,5 | 0,2 | 0,10 |
| Popularnost | 0,8 | 0,2 | 0,16 |
| Prihod | 0,2 | 0,1 | 0,02 |
| Ocjena | 0,9 | 0,1 | 0,09 |
| **Ukupno** | | | **0,69** |

Najveći doprinos ima omiljena vrsta usluge, pa se prikazuje njeno objašnjenje.

## Podaci

- `Appointments`: završeni termini klijenta i salona
- `ServiceViews`: upisuje se svaki put kad klijent otvori detalje usluge
- `Reviews`: ocjene završenih termina
- `Recommendations`: čuva posljednji skup preporuka po klijentu za svaki dan

Podaci na nivou salona keširaju se 10 minuta.

## Izvorni kod

- `src/Herzz.Services/Recommendations/RecommendationService.cs`
- `src/Herzz.API/Controllers/RecommendationsController.cs`

| Metoda | Ruta | Opis |
|---|---|---|
| GET | `/recommendations` | preporuke za prijavljenog klijenta |
| POST | `/recommendations/views/{serviceId}` | evidentira pregled usluge |
