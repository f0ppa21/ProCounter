---
name: pr-description
description: Skriver beskrivningar till pull requests. Använd när en PR skapas, när en PR skrivs, när en befintlig PR-beskrivning ska uppdateras, eller när användaren ber om en sammanfattning av ändringar till en pull request.
---

När du skriver en PR-beskrivning:

1. Ta fram alla ändringar som PR:en gäller:
   - **Ny PR från den aktuella grenen:** kör `git diff main...HEAD`.
   - **PR som redan finns, även om den är mergad eller grenen är borttagen:** kör `gh pr diff <nummer>`. Den visar PR:ens egen diff, också efter merge. Kör inte `git diff main...HEAD` i det här fallet, eftersom den blir tom eller visar fel ändringar när du står på `main` efter en merge.
2. Skriv en beskrivning i det här formatet:

## Vad

En mening som förklarar vad PR:en gör.

## Varför

Kort bakgrund till varför ändringen behövs.

## Ändringar

- Punkter med de konkreta ändringarna
- Gruppera ändringar som hör ihop
- Nämn filer som tagits bort eller bytt namn
