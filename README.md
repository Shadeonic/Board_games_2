# Cirka un šaha galda spēle

# Cirks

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

**Piemērs:** uzvara 6 minūtēs (360 s) ar 3 neveiksmīgiem laukumiem → 2000 + 1000 − 180 − 150 = **2670 punkti**.

### Beigu ekrāns

Kad kāds sasniedz finišu, beigu ekrānā redzams:
- **YOU WIN!** vai **YOU LOSE** (ar uzvarējušā bota vārdu)
- tavs laiks, neveiksmīgo laukumu skaits un punkti
- pogas: **Izvēlne** un **Spēlēt vēlreiz** (tas pats tēls un spēlētāju skaits, jauns nejaušs laukums)

![Beigu ekrāns](https://github.com/user-attachments/assets/1f5a7faf-af44-46eb-a198-3a287bdf7fc4)

---

# Šahs

Klasisks šahs 2.5D vidē. Tavs izvēlētais tēls ir **baltais karalis**, kas pa galdiņu staigā un reaģē uz šahu, bet pretinieks ir **Stockfish** šaha dzinējs ar 5 grūtības līmeņiem vai otrs spēlētājs pie tā paša datora.

![Šaha pārskats](https://github.com/user-attachments/assets/075d89f4-b924-4b5e-ac08-b11f864d724c)

## Kā spēlēt

1. **Galvenajā izvēlnē** izvēlies tēlu un ievadi vārdu, tad spēles izvēlnē izvēlies **Šahs**.
2. Spēlētāju izvēlne pārvēršas par režīma izvēli:
   - **Player vs Bot**: tu spēlē ar baltajiem pret botu, un parādās **grūtības** izvēle;
   - **2 Players**: divi spēlētāji pie viena datora, pārmaiņus ar baltajiem un melnajiem.
3. Noklikšķini uz savas figūras: tās lauks iekrāsojas dzeltens, iespējamie gājieni **zaļi**, sitieni **sarkani**.
4. Noklikšķini uz iezīmētā lauka, un figūra pārvietojas. Zirdziņš pārlec lokā, karalis (tavs tēls) iet ar iešanas animāciju.
5. Spēle beidzas ar **matu**, **patu** vai **neizšķirtu** pēc kāda no neizšķirta noteikumiem.

**Vadība**

| Darbība | Rezultāts |
|---|---|
| Kreisais klikšķis uz figūras vai lauka | Izvēlēties figūru / izdarīt gājienu |
| Izvēlēts karalis + klikšķis uz sava torņa | Rokāde |
| Labais klikšķis uz lauka | Atzīmēt lauku (vēlreiz = noņemt) |
| Labā poga, velkot no lauka uz lauku | Bulta plānošanai (vēlreiz = noņemt) |
| Kreisais klikšķis vai jebkurš gājiens | Notīra atzīmes un bultas |
| `1`, `2`, `3`, `4` | Pārslēgt kameras skatu |
| `Tab` | Nākamais kameras skats |
| `Esc` | Pauze / turpināt |

![Bultas un atzīmes](https://github.com/user-attachments/assets/a4de953a-1d30-4926-bca3-feb67b164266)

---

## Noteikumi

Spēlē ir realizēti **visi** šaha noteikumi:

- **Figūru gājieni**: tornis, laidnis un dāma iet pa līnijām līdz malai vai figūrai, zirdziņš un karalis pa fiksētiem soļiem, bandinieks uz priekšu (no sākuma rindas 2 lauki) un sit pa diagonāli.
- **Šahs**: nav atļauts gājiens, pēc kura tavs karalis ir uzbrukumā. Tas ietver arī **piesietas** figūras un karaļa iešanu uzbrukumā. Kad karalim ir šahs, zem tā parādās sarkans lauks un tēls atskaņo sāpju animāciju.
- **Mats**: šahs un nav neviena atļauta gājiena, uzvar pretinieks.
- **Pats**: nav šaha, bet nav arī neviena atļauta gājiena, neizšķirts.
- **Rokāde** (īsā un garā): tikai ja ne karalis, ne tornis vēl nav gājuši, starp tiem nav figūru, karalim nav šaha un tas neiet caur uzbrukumā esošu lauku. Karalis aiziet 2 laukus, tornis pārlec pāri.
- **Garāmņemšana** (en passant): ja pretinieka bandinieks no sākuma rindas aiziet 2 laukus un nostājas blakus tavam bandiniekam, tu vari to nosist, ejot uz lauku aiz tā, **tikai uzreiz nākamajā gājienā**.
- **Bandinieka pārvēršana**: bandinieks, kas sasniedz pēdējo rindu (**īpašais lauks**), pārvēršas par dāmu, torni, laidni vai zirdziņu. Parādās panelis ar 4 izvēlēm tavā krāsā.

### Neizšķirts

| Noteikums | Kad iestājas |
|---|---|
| **Pats** | spēlētājam nav atļautu gājienu, bet nav šaha |
| **Trīskārtēja atkārtošanās** | tā pati pozīcija (figūras, gājiena kārta, rokādes un garāmņemšanas iespējas) parādījusies 3 reizes, ne obligāti pēc kārtas |
| **50 gājienu noteikums** | 50 gājienus pēc kārtas (katram spēlētājam) nav bijis neviena sitiena un neviena bandinieka gājiena |
| **Nepietiekams materiāls** | uz galdiņa nav iespējams pieteikt matu: tikai karaļi, karalis + 1 zirdziņš, vai laidņi, kas visi stāv uz vienas krāsas laukiem |

Ja gājiens vienlaikus ir mats un sasniedz 50 gājienu vai atkārtošanās robežu, **mats uzvar**, jo tas tiek pārbaudīts pirmais.

![Bandinieka pārvēršana](https://github.com/user-attachments/assets/0562360b-83b6-45cb-b06b-cfae71b1e3ca)

---

## Bots (Stockfish)

Pretinieks ir **Stockfish**, viens no stiprākajiem šaha dzinējiem pasaulē. Tas darbojas kā atsevišķa programma fonā, bez interneta un bez administratora tiesībām.

- Spēle nosūta pozīciju Stockfish teksta formā (**FEN**) pa **UCI** protokolu, Stockfish atbild ar labāko gājienu (piem., `e7e5`), un spēle to pārvērš savā gājienā. Ja atbilde nav atļauts gājiens, tā netiek izmantota.
- Ja Stockfish nevar palaist (piem., to bloķē antivīruss), bots spēlē **nejaušus atļautus gājienus**, un spēle neapstājas.
- Stockfish izmanto **1 procesora kodolu** un **16 MB** atmiņas, un domā ne ilgāk par 1 sekundi gājienā, tāpēc tas ir droši arī vājākiem datoriem.

| Grūtība | Skill Level (0–20) | Dziļums | Laiks | Aptuveni |
|---|---|---|---|---|
| Easy | 2 | 3 | 1000 ms | iesācējs |
| Normal | 5 | 5 | 1000 ms | ~1000 reitinga spēlētājs |
| Hard | 9 | 8 | 1000 ms | stiprs amatieris |
| Expert | 15 | 15 | 1000 ms | meistara līmenis |
| Deadly | 20 | 20 | 1000 ms | pilns spēks, praktiski neuzvarams |

Bots pirms gājiena vienmēr "domā" vismaz 1 sekundi, lai gājieni neparādītos uzreiz.

**Licence:** Stockfish ir izplatīts ar **GNU GPLv3** licenci. Programma `stockfish.exe` un tās licences teksts (`Copying.txt`) atrodas mapē `Assets/StreamingAssets/`. Avots: [stockfishchess.org](https://stockfishchess.org).

---

## Punkti un sasniegumu tabula

Tiek saglabātas spēles **pret botu**, gan uzvarētas, gan zaudētas, gan neizšķirtas. Spēles 2 spēlētāju režīmā netiek saglabātas.

### Punktu aprēķins

```
pamats:    uzvara 1000, neizšķirts 400, zaudējums 100
× grūtība: Easy ×1, Normal ×1.5, Hard ×2, Expert ×3, Deadly ×5
uzvarai:   −5 punkti par katru tavu gājienu (ātrāka uzvara = vairāk punktu)
(ne mazāk par 10)
```

**Piemērs:** uzvara pret Hard botu 30 gājienos → 1000 × 2 − 30 × 5 = **1850 punkti**.

### Beigu ekrāns

Spēles beigās redzams:
- **YOU WIN!**, **YOU LOSE** vai **DRAW** (2 spēlētāju režīmā **WHITE WINS!** / **BLACK WINS!**)
- neizšķirta iemesls (pats, atkārtošanās, 50 gājieni, nepietiekams materiāls)
- grūtība, gājienu skaits, laiks un punkti
- pogas: **Izvēlne** un **Spēlēt vēlreiz** (tas pats tēls, režīms un grūtība, jauna spēle)

![Šaha beigu ekrāns](https://github.com/user-attachments/assets/0f56f79a-fafc-4130-9cbb-2879a68eb0cc)

### Sasniegumu tabula

- Parāda visas saglabātās izspēles: **Vieta, Vārds, Punkti, Laiks**, sakārtotas pēc punktiem (lielākie vispirms).
- **Meklēšana** pēc vārda (lielie un mazie burti netiek šķiroti) ar pogu Find vai taustiņu Enter. Meklēšanas rezultātos vieta paliek spēlētāja īstā kopējā vieta.
- Poga **Reset** pēc apstiprinājuma dzēš **tikai izvēlētās spēles** rezultātus, otras spēles rezultāti paliek.

![Sasniegumu tabula](https://github.com/user-attachments/assets/18b06a07-271d-4ec1-be8f-ba91df315c44)

**Iestatījumi un sasniegumi virs spēles:** no pauzes izvēlnes šīs ainas tiek ielādētas **virs** spēles (additive ielāde), tāpēc spēles stāvoklis saglabājas. Atpakaļ bulta ar pāreju aizver tikai virsējo ainu. Atverot no galvenās izvēlnes, tās darbojas kā parastas ainas.

![Iestatījumi](https://github.com/user-attachments/assets/56530a7d-2a78-4a00-84f7-f0105b41014f)
---

## Izstrādātāja panelis

Testēšanai ir paslēpts panelis, ar kuru spēles laikā var mainīt bota stiprumu (Skill Level, dziļumu, domāšanas laiku) un ātri pārbaudīt matu, beigu ekrānu un sasniegumu saglabāšanu. Tas ir aizsargāts ar paroli: spēle glabā tikai paroles **SHA-256 jaucējvērtību** (hash), nevis pašu paroli, tāpēc to nevar nolasīt ne no koda, ne no būvējuma. Parasts spēlētājs paneli neredz.
