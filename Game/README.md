# Point & Click Házi Feladat – Godot C#

## Felépítés
- **Room1** – Osztályterem: tábla, asztal, kulcs, zárolt ajtó
- **Room2** – Folyosó: szekrény, növény, kijárat, visszaajtó

## Kritériumok teljesítése
| Kritérium | ✅ |
|---|---|
| Min. 2 szoba | Room1 + Room2 |
| Szobánként 3+ interaktív tárgy | Room1: 4db, Room2: 4db |
| Inventory system | GameManager.Inventory lista |
| Feltételes interakció | Ajtó csak kulccsal nyílik |

## Setup – Godot Editorban

### 1. CollisionShape2D-k beállítása
Minden Area2D node-nál a `Shape` gyereket be kell állítani:
- Jobb klikk a Shape node-ra → Inspector → `shape` property → `New RectangleShape2D`
- Méret beállítása: kb. `Vector2(80, 80)` a legtöbb tárgynál

### 2. Autoload ellenőrzése
**Project → Project Settings → Autoload:**
- `GameManager` → `res://Scripts/GameManager.cs` ✓
- `InventoryUI` → a Main.tscn-ből kell kiszedni és külön kezelni (ld. lent)

### 3. InventoryUI path javítás
Ha a `GetNode<InventoryUI>("/root/InventoryUI")` nem találja:
- Nyisd meg a Main.tscn-t
- Az InventoryUI CanvasLayer-t húzd ki önálló jelenetbe (`InventoryUI.tscn`)
- Autoload-ként add hozzá a project settingsben

### 4. Futtatás
F5 → Main.tscn-t válaszd főjelenetnek

## Játékmenet
1. Kattints a **[KULCS]**-ra → inventory-ba kerül
2. Kattints az **[AJTÓ]**-ra → átvált Room2-be (csak kulccsal!)
3. Room2-ben vizsgáld meg a tárgyakat
4. **[KIJÁRAT]** → győzelem üzenet
5. **[← VISSZA]** → visszamész Room1-be
