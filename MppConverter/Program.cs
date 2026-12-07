// MppConverter — zet een MS Project-bestand (.mpp, of een ander formaat dat MPXJ leest) om naar MS Project-XML (MSPDI).
// CPMCore start dit programma per import en wacht op het einde; zo blijft de grote MPXJ-bibliotheek nooit in het geheugen van de webapp.
//
//   MppConverter <invoer.mpp> <uitvoer.xml>
//
// Exitcodes: 0 = gelukt, 1 = verkeerde argumenten, 2 = het bestand kon niet gelezen worden, 3 = het schrijven mislukte.
// Bij een fout staat de reden op stderr (één regel, voor de log van CPMCore).
using MPXJ.Net;

if (args.Length != 2)
{
    Console.Error.WriteLine("Gebruik: MppConverter <invoer.mpp> <uitvoer.xml>");
    return 1;
}

ProjectFile project;
try
{
    project = new UniversalProjectReader().Read(args[0]);
    if (project == null)
    {
        Console.Error.WriteLine("Onbekend of niet ondersteund bestandsformaat.");
        return 2;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine("Lezen mislukt: " + ex.Message.ReplaceLineEndings(" "));
    return 2;
}

try
{
    new UniversalProjectWriter(FileFormat.MSPDI).Write(project, args[1]);
}
catch (Exception ex)
{
    Console.Error.WriteLine("Schrijven mislukt: " + ex.Message.ReplaceLineEndings(" "));
    return 3;
}
return 0;
