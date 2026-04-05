using Patterns.Builder;
using Patterns.Prototype;

var director = new ReportDirector();
var builder = new PdfReportBuilder();

Console.WriteLine("[System] Director is orchestrating the PDF building process...");
director.CreateFullReport(builder);

Report fullReport = builder.GetReport();
fullReport.Print();

director.CreateSimpleReport(builder);
Report simpleReport = builder.GetReport();
simpleReport.Print();

SpawnerService spawner = new SpawnerService();

Console.WriteLine("[System] Registering 'EliteOrc' prototype in the Spawner Service");
spawner.AddPrototype("EliteOrc", new Orc
{
    Name = "Elite Orc",
    Health = 200,
    RageLevel = 10,
    CurrentWeapon = new Weapon { Model = "Axe", Damage = 55 }
});

Console.WriteLine("[System] Spawning a new Orc based on the Elite prototype...");
var orc1 = (Orc)spawner.Spawn("EliteOrc");

orc1.Name = "Captured Orc";
orc1.Health = 150;
orc1.RageLevel = 25;

Console.WriteLine("\n--- Individual Orc 1 Statistics ---");
orc1.Stats();

var orc2 = (Orc)spawner.Spawn("EliteOrc");

Console.WriteLine("\n--- Individual Orc 2 Statistics ---");
orc2.Stats();