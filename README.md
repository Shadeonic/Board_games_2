# Cirka galda spēle

3D galda spēle ar metamo kauliņu, kurā tu un vēl līdz 6 botiem sacenšaties pa spirālveida laukumu ceļu, kur laukumus savieno tilti pāri lavai. Krāsainie laukumi var palīdzēt vai traucēt, un uzvar tas, kurš pirmais sasniedz finišu.

![Spēles pārskats](https://github.com/user-attachments/assets/d12512b6-8435-4ffc-9b3f-42536e8e8cad)

## Kā spēlēt

1. **Galvenajā izvēlnē** izvēlies tēlu, ievadi savu vārdu (vismaz 3 simboli) un izvēlies spēlētāju skaitu (1–7).
2. Visi spēlētāji sāk uz lielā zaļā laukuma spēles laukuma **centrā**.
3. Sava gājiena laikā **noklikšķini uz kauliņa**. Tavs tēls pa vienam laukumam pāri tiltiem iet tik laukumus, cik uzmests.
4. Laukums, uz kura apstājies, var izraisīt efektu.
5. Boti savus gājienus izdara automātiski.
6. Uzvar spēlētājs, kurš pirmais sasniedz **finiša laukumu**. Precīzs metiens nav vajadzīgs: ja uzmests vairāk, tēls apstājas uz finiša.

**Vadība**

| Darbība | Rezultāts |
|---|---|
| Peles kreisais klikšķis uz kauliņa | Mest kauliņu (tikai savā gājienā) |
| `Esc` | Pauze / turpināt |

![Spēles gaita](https://github.com/user-attachments/assets/ac8b48d3-afd4-4916-a6fa-409733106b5f)

---

## Laukumi

Spēles laukumā ir **30 laukumi**: starts, 28 nejauši laukumi un finišs. Nejaušie laukumi katras spēles sākumā tiek sajaukti, tāpēc katru reizi izkārtojums ir citāds, bet laukumu skaits pa veidiem vienmēr ir vienāds.

| Laukums | Krāsa | Skaits | Efekts |
|---|---|---|---|
| **Starts** | Zaļš (liels) | 1 | Vienmēr centrā. No šejienes sāk visi. |
| **Drošs** | Zaļš | 6 | Nekas nenotiek. |
| **Nelabums** | Dzeltens | 5 | Uzreiz met vēlreiz un ej tik laukumus **atpakaļ**. |
| **Slidens** | Zils | 5 | Uzreiz met vēlreiz un slīdi tik laukumus **uz priekšu**. |
| **Bloķēts** | Sarkans | 5 | **Izlaid nākamo gājienu**. |
| **Noslēpums** | Ciāna | 5 | Vienmēr izskatās kā "?". Dod nejaušu efektu: Drošs, Nelabums, Slidens vai Bloķēts (nekad Nāve). |
| **Nāve** | Melns | 2 | Tu iekrīti melnajā caurumā un atgriezies **startā**. |
| **Finišs** | Īpašs | 1 | Vienmēr pēdējais laukums. To sasniedzot, spēle ir uzvarēta. |

---

## Efektu noteikumi un vairogs

- **Efekti neveido ķēdes.** Ja Nelabums vai Slidens tevi pārvieto, laukums, uz kura nonāc, savu efektu **neiedarbina**.
- Lai to parādītu, spēlētājs pārvietošanās laikā saņem **vairogu**:
  1. Parādās efekta ikona (reibonis Nelabumam, sniegs Slidenajam) un atskan negatīvā efekta skaņa.
  2. Tu met vēlreiz, parādās vairogs (ar skaņu), un tu pārvietojies.
  3. **Ja nonāc uz slikta laukuma**, uz brīdi parādās tā ikona, vairogs to bloķē, un vairogs, efekta ikona un bloķētā ikona **saplīst** (nomirgo un pazūd) ar saplīšanas skaņu.
  4. **Ja nonāc uz droša laukuma**, vairogs un efekta ikona saplīst kustības beigās.
- Efekti ilgst **tikai vienu gājienu**. Nākamajā gājienā nekas nepaliek, izņemot **Bloķēts**: tā ikona paliek, līdz izlaistais gājiens ir pagājis.
- Ejot atpakaļ, nevar nonākt tālāk par starta laukumu.

---

## Punkti un sasniegumu tabula

Tiek saglabāta katra **tava** izspēle, gan uzvarēta, gan zaudēta. Botu rezultāti netiek saglabāti.

- **Spēles laiks** tiek skaitīts tikai tad, kad spēle notiek. Pauzes izvēlnē pavadītais laiks netiek skaitīts.
- **Neveiksmīgie laukumi**: Nelabums, Bloķēts un Nāve (arī Noslēpuma laukums, kas pārvēršas par kādu no tiem). Vairoga bloķētie laukumi netiek skaitīti. Slidens nav neveiksmīgs laukums, jo tas pārvieto uz priekšu.

**Piemērs:** uzvara 6 minūtēs (360 s) ar 3 neveiksmīgiem laukumiem → 1000 + 500 − 360 − 150 = **990 punkti**.

### Beigu ekrāns

Kad kāds sasniedz finišu, beigu ekrānā redzams:
- **YOU WIN!** vai **YOU LOSE** (ar uzvarējušā bota vārdu)
- tavs laiks, neveiksmīgo laukumu skaits un punkti
- pogas: **Izvēlne** un **Spēlēt vēlreiz** (tas pats tēls un spēlētāju skaits, jauns nejaušs laukums)

![Beigu ekrāns](https://github.com/user-attachments/assets/1f5a7faf-af44-46eb-a198-3a287bdf7fc4)

### Sasniegumu tabula

- Parāda visas saglabātās izspēles: **Vieta, Vārds, Punkti, Laiks**, sakārtotas pēc punktiem (lielākie vispirms).
- **Meklēšana** pēc vārda (lielie un mazie burti netiek šķiroti) ar pogu Find vai taustiņu Enter. Meklēšanas rezultātos vieta paliek spēlētāja īstā kopējā vieta.

![Sasniegumu tabula](https://github.com/user-attachments/assets/248a3396-d45b-40f9-947f-b56b1d126f48)

**Iestatījumi un sasniegumi virs spēles:** no pauzes izvēlnes šīs ainas tiek ielādētas **virs** spēles (additive ielāde), tāpēc spēles stāvoklis saglabājas. Atpakaļ bulta ar pāreju aizver tikai virsējo ainu. Atverot no galvenās izvēlnes, tās darbojas kā parastas ainas.

![Iestatījumi](https://github.com/user-attachments/assets/56530a7d-2a78-4a00-84f7-f0105b41014f)

