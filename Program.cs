using Skoldatabas3.Models;

using var db = new SkolDatabasContext();

while (true)
{
    Console.Clear();
    Console.WriteLine("===> SOMMARHEMSSKOLAN 7-9 <===");
    Console.WriteLine("1. Hämta alla elever");
    Console.WriteLine("2. Hämta alla elever i en viss klass");
    Console.WriteLine("3. Lägg till ny personal");
    Console.WriteLine("4. Visa antal lärare per avdelning");
    Console.WriteLine("5. Visa alla aktiva kurser");
    Console.WriteLine("0. Avsluta");
    Console.Write("\nVälj: ");
    string val = Console.ReadLine();

    if (val == "1")
    {
        Console.Write("Sortera på 1: Förnamn eller 2: Efternamn: ");
        string fält = Console.ReadLine();

        Console.Write("Ordning (1) Stigande A-Ö eller (2) Fallande Ö-A: ");
        string ordning = Console.ReadLine();

        var elever = db.Students.ToList();

        if (fält == "1" && ordning == "1") elever = elever.OrderBy(e => e.FirstName).ToList();
        if (fält == "1" && ordning == "2") elever = elever.OrderByDescending(e => e.FirstName).ToList();
        if (fält == "2" && ordning == "1") elever = elever.OrderBy(e => e.LastName).ToList();
        if (fält == "2" && ordning == "2") elever = elever.OrderByDescending(e => e.LastName).ToList();

        Console.WriteLine();
        foreach (var e in elever)
        {
            Console.WriteLine($"{e.FirstName} {e.LastName}");
        }
        Console.ReadKey();
    }
    else if (val == "2")
    {
        // 1. Visa alla klasser som finns i databasen
        Console.WriteLine("\n--- KLASSER ---");
        foreach (var k in db.Classes)
        {
            Console.WriteLine($"{k.ClassId}: {k.ClassName}");
        }

        // 2. Låt användaren välja en klass via deras ID
        Console.Write("\nVälj klassens ID: ");
        int klassId = int.Parse(Console.ReadLine());

        // 3. Hämta bara de elever som tillhör den valda klassen
        var eleverIKlass = db.Students.Where(e => e.ClassId == klassId).ToList();

        Console.WriteLine("\n--- ELEVER I KLASSEN ---");
        foreach (var e in eleverIKlass)
        {
            Console.WriteLine($"{e.FirstName} {e.LastName}");
        }
        Console.ReadKey();
    }
    else if (val == "3")
    {
        Console.WriteLine("\n--- LÄGG TILL NY PERSONAL ---");
        Console.Write("Förnamn: ");
        string fNamn = Console.ReadLine();

        Console.Write("Efternamn: ");
        string eNamn = Console.ReadLine();

        Console.Write("Befattning (t.ex. Lärare, Rektor, Vaktmästare): ");
        string roll = Console.ReadLine();

        Console.Write("Månadslön: ");
        decimal lon = decimal.Parse(Console.ReadLine());

        Console.WriteLine("\n--- AVDELNINGAR ---");
        foreach (var avd in db.Departments)
        {
            Console.WriteLine($"{avd.DepartmentId}: {avd.DepartmentName}");
        }
        Console.Write("Välj avdelningens ID: ");
        int avdId = int.Parse(Console.ReadLine());

        // 1. Skapa ett nytt objekt av tabellklassen Personal
        var nyPersonal = new Personal
        {
            FirstName = fNamn,
            LastName = eNamn,
            Position = roll,
            HireDate = DateOnly.FromDateTime(DateTime.Now),
            Salary = lon,
            DepartmentId = avdId
        };

        // 2. Lägg till i Entity Framework och spara ner till SQL-databasen
        db.Personals.Add(nyPersonal);
        db.SaveChanges();

        Console.WriteLine($"\n{fNamn} {eNamn} ({roll}) har sparats i databasen!");
        Console.ReadKey();
    }
    else if (val == "4")
    {
        Console.WriteLine("\n--- ANTAL LÄRARE PER AVDELNING ---");

        var lararePerAvdelning = db.Departments
            .Select(d => new
            {
                Avdelning = d.DepartmentName,
                AntalLarare = d.Personals.Count(p => p.Position == "Lärare")
            })
            .ToList();

        foreach (var item in lararePerAvdelning)
        {
            Console.WriteLine($"{item.Avdelning}: {item.AntalLarare} st lärare");
        }
        Console.ReadKey();
    }
    else if (val == "5")
    {
        Console.WriteLine("\n--- AKTIVA KURSER ---");

        var aktivaKurser = db.Subjects
            .Where(s => s.IsActive == true)
            .OrderBy(s => s.SubjectName)
            .ToList();

        foreach (var kurs in aktivaKurser)
        {
            Console.WriteLine($"{kurs.SubjectId}: {kurs.SubjectName}");
        }
        Console.ReadKey();
    }
    else if (val == "0")
    {
        break;
    }
}