# SqlCommandBuilder Demo (C# + SQL Server)

## Waa maxay SqlCommandBuilder?
`SqlCommandBuilder` waa class ka tirsan **ADO.NET**. Wuxuu si otomaatig ah u sameeyaa amarrada **INSERT**, **UPDATE** iyo **DELETE**, isagoo ka duulaya amarka **SELECT** ee ku jira `SqlDataAdapter`.

Sidaas darteed qofka barnaamijka qoraya uma baahna inuu saddexdaas amar gacanta ku qoro.

## Sidee u shaqeeyaa?
1. `SqlDataAdapter` waxaa la siiyaa amar `SELECT` ah.
2. `SqlCommandBuilder` waxaa lagu xiraa adapter-kaas.
3. `Fill()` wuxuu xogta ka keenaa database-ka oo geliyaa `DataTable`.
4. User-ku wuxuu xogta ku beddelaa TextBoxes iyo badhannada. `DataTable` wuxuu xasuustaa saf kasta xaaladdiisa: **Added**, **Modified** ama **Deleted**.
5. `Update()` markaa la waco, saf kasta wuxuu helaa amarka ku habboon xaaladdiisa.

```csharp
adapter = new SqlDataAdapter("SELECT StudentID, Name, Department, Age, Phone FROM Students", connection);
builder = new SqlCommandBuilder(adapter);
adapter.Fill(table);     // akhri
adapter.Update(table);   // keydi
```

## Shuruudaha
- `SELECT`-ku waa inuu ka yimaadaa **hal table** (JOIN lama isticmaali karo).
- Table-ku waa inuu leeyahay **Primary Key** ama column **Unique** ah, oo lagu daro `SELECT`-ka.

## Faa'iidooyin iyo xaddidaad
| Faa'iido | Xaddidaad |
|---|---|
| Code yar | Hal table kaliya |
| Khaladaadka qorista SQL oo yaraada | Ma isticmaalo stored procedures aad adigu qortay |
| Wuxuu isticmaalaa parameters, taasoo ka hortagta SQL Injection ee amarrada uu sameeyo | Wax yar ayuu ka gaabiyaa, maadaama uu marka hore soo akhriyo qaab-dhismeedka table-ka |
| Ku habboon barasho iyo app yar | Haddii qof kale isla safka beddelo, `Update` wuxuu keenaa `DBConcurrencyException` |

## Database-ka
Database: `SchoolDB`, table: `Students`

| Column | Nooca | Sharaxaad |
|---|---|---|
| StudentID | INT IDENTITY(1,1) | Primary Key, SQL Server ayaa bixiya |
| Name | VARCHAR(50) | Magaca |
| Department | VARCHAR(50) | Qaybta |
| Age | INT | Da'da |
| Phone | VARCHAR(20) | Telefoonka |

## Sida loo shaqeysiiyo
1. SSMS ku furo `database.sql` oo riix **Execute**.
2. Visual Studio ku fur project-ka (file-ka `.sln`).
3. Hubi `connectionString`, kadib riix **F5**.

## Tijaabada
- **Load**: xogta soo bandhig.
- **Insert**: buuxi TextBoxes-ka, kadib **Add**.
- **Update**: riix saf, wax ka beddel, kadib **Update**.
- **Delete**: riix saf, kadib **Delete**.
- **Show Commands**: arag SQL-ka la sameeyay.

## Screenshots
### 1. Database-ka
![Database](screenshots/1-database.png)
### 2. Load
![Load](screenshots/2-load.png)
### 3. Insert
![Insert](screenshots/3-insert.png)
### 4. Update
![Update](screenshots/4-update.png)
### 5. Delete
![Delete](screenshots/5-delete.png)
### 6. Show Commands
![Commands](screenshots/6-commands.png)