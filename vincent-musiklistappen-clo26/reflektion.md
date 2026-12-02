# Reflektion — Musiklistappen

**Namn:** [Vincent]
**Datum:** [29 nov 2026]

---

## Vad var svårast?

[Det svåraste var att få databaskopplingen att fungera och se till att programmet använde rätt SQLite-databas. Jag hade också lite problem med sökvägar och att förstå hur DbHandler kommunicerar med Program.cs. Jag löste det genom att felsöka steg för steg och testa koden tills det fungerade.]

---

## Vad lärde du dig?

[Jag har lärt mig hur man kopplar en C#-applikation till en SQLite-databas och hur man använder SQL för att hämta, lägga till, söka efter och ta bort information.]

---

## Hur använde du ADO.NET i praktiken — vad kändes naturligt och vad var förvirrande?

Tänk på de fem stegen: öppna anslutning, skapa kommando, skriv SQL, skicka in värden, kör.

[Jag använde ADO.NET i DbHandler.cs för att kommunicera med SQLite-databasen. Jag följde de fem stegen som att öppna en anslutning, skapa ett kommando, skriva SQL-frågan, skicka in värden med parametrar och sedan köra kommandot. Det som kändes mest naturligt var att skriva SQL-frågorna, medan det var lite förvirrande i början att förstå hur anslutningar, kommandon och parametrar fungerade tillsammans. Efter att ha använt samma struktur i flera metoder blev det lättare att förstå.]

---

## Varför ska man använda parameteriserade queries?

Vad kan hända om man klistrar ihop SQL med strängar i stället? (Tänk på Bobby Tables.)

[Man ska använda parameteriserade queries för att skydda databasen mot SQL-injection och för att hantera värden på ett säkert sätt. Om man klistrar ihop SQL-frågor med strängar kan någon skriva in skadlig SQL-kod som ändrar eller tar bort information i databasen. Ett exempel är Bobby Tables, där en person använder en inmatning för att manipulera en SQL-fråga. I mitt projekt använder jag parametrar som @id och @title för att undvika detta.]

---

## Om du hade mer tid — vad hade du lagt till eller gjort annorlunda?

[Vet ej vad jag ska svara riktigt, då jag har gjort den försent.]

---

