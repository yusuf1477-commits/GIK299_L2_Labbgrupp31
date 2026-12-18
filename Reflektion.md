# Reflektion – Labb 2

**Labbgrupp 31:** Yusuf Omar, Abdullahi Shire, Abdirahman Ahmed

## Arbetsfördelning
- Yusuf: klassen, menyn och US 1–4
- Abdullahi: US 5 och 6
- Abdirahman: US 7, 8 och 9

## Reflektion
En array har en fast storlek. Vår array har 31 platser och kan inte bli större.
Om Disa vill lägga till fler dagar måste man göra en ny, större array och kopiera
över allt, vilket är krångligt.

Om Disa vill analysera flera månader blir det också problem, eftersom månaderna har
olika många dagar. Vår kod är dessutom låst till maj: 31 och "maj" står direkt i koden.

En List hade varit bättre, eftersom den kan växa med Add(). Men för bara maj, som
alltid har 31 dagar, fungerade en array bra.