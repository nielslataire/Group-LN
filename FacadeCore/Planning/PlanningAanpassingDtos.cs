namespace FacadeCore;

/// <summary>Wijzigingen aan een planningssjabloon voor één gebouw (uit een beschrijving). Het sjabloon zelf blijft ongewijzigd; enkel wat aanstaat wordt toegepast.</summary>
public sealed class PlanningAanpassingen
{
    public List<PlanningTaakAanpassing> Taken { get; set; } = new();
    public List<PlanningVolgordeAanpassing> Volgorde { get; set; } = new();
    public List<PlanningNieuweTaak> Nieuw { get; set; } = new();
}

public sealed class PlanningTaakAanpassing
{
    public string Code { get; set; } = "";
    /// <summary>Naam van de taak, voor het scherm.</summary>
    public string Naam { get; set; } = "";
    public bool Weglaten { get; set; }
    /// <summary>Hoeveel van het normale werk deze taak hier omvat, in procent (100 = ongewijzigd).</summary>
    public int Omvang { get; set; } = 100;
    /// <summary>Een eigen duur in werkdagen, enkel voor een taak zonder norm; leeg = niet wijzigen.</summary>
    public int? Duur { get; set; }
    public string Reden { get; set; } = "";
    public bool Aan { get; set; } = true;
}

public sealed class PlanningVoorgangerKeuze
{
    public string Code { get; set; } = "";
    /// <summary>"FS", "SS" of "FF".</summary>
    public string Type { get; set; } = "FS";
    public int Wacht { get; set; }
}

/// <summary>De volledige nieuwe lijst voorgangers van een taak.</summary>
public sealed class PlanningVolgordeAanpassing
{
    public string Code { get; set; } = "";
    public string Naam { get; set; } = "";
    public List<PlanningVoorgangerKeuze> Voorgangers { get; set; } = new();
    /// <summary>De nieuwe voorgangers in gewone woorden.</summary>
    public string Na { get; set; } = "";
    public string Reden { get; set; } = "";
    public bool Aan { get; set; } = true;
}

/// <summary>Een taak die in de beschrijving staat maar niet in het sjabloon. Staat standaard uit: de gebruiker kiest ze zelf.</summary>
public sealed class PlanningNieuweTaak
{
    public string Naam { get; set; } = "";
    /// <summary>Code van het blok (fase) waarin ze komt.</summary>
    public string Blok { get; set; } = "";
    public string BlokNaam { get; set; } = "";
    public int Duur { get; set; } = 1;
    public List<PlanningVoorgangerKeuze> Voorgangers { get; set; } = new();
    /// <summary>Codes van taken die op deze taak moeten wachten.</summary>
    public List<string> Voor { get; set; } = new();
    public string Reden { get; set; } = "";
    public bool Aan { get; set; }
}

/// <summary>Wat de AI mag zien om het planningssjabloon aan te passen: anoniem (oppervlaktes, aantallen, taken).</summary>
public sealed class PlanningAanpassingContext
{
    public bool Ok { get; set; }
    public string? Fout { get; set; }
    /// <summary>Bruto vloeroppervlakte per bouwlaag, eerst het gelijkvloers.</summary>
    public List<double> Oppervlaktes { get; set; } = new();
    /// <summary>De oppervlaktes van de appartementen of woningen in m², zonder naam.</summary>
    public List<double> Eenheden { get; set; } = new();
    public int AantalBijgebouwen { get; set; }
    public int? MaxWerkdagen { get; set; }
    public ProjectSjabloonAntwoorden Antwoorden { get; set; } = new();
    public List<PlanningAanpassingTaak> Taken { get; set; } = new();
    /// <summary>Code en naam van de blokken (fases) van het sjabloon.</summary>
    public Dictionary<string, string> Blokken { get; set; } = new();
}

public sealed class PlanningAanpassingTaak
{
    public string Code { get; set; } = "";
    public string Naam { get; set; } = "";
    public string Fase { get; set; } = "";
    /// <summary>Duur per keer dat de taak voorkomt (bij een taak per bouwlaag: de duren, bv. "20, 20, 14").</summary>
    public string Duur { get; set; } = "";
    public bool HeeftNorm { get; set; }
    public string Voorgangers { get; set; } = "";
}

public sealed class PlanningAanpassingVoorstel
{
    public bool Ok { get; set; }
    public string? Fout { get; set; }
    public PlanningAanpassingen Aanpassingen { get; set; } = new();
    public List<string> Aannames { get; set; } = new();
    public List<string> Vragen { get; set; } = new();
}

/// <summary>Het voorstel doorgerekend door de planning (niet door de AI).</summary>
public sealed class PlanningAanpassingBerekening
{
    /// <summary>De verdiepingen die samen de bovenste gekozen bouwlaag vormen; leeg als er niets samengevoegd is.</summary>
    public List<PlanningLaagDeel> SamengevoegdeLagen { get; set; } = new();
    public bool Ok { get; set; }
    public string? Fout { get; set; }
    public int WerkdagenSjabloon { get; set; }
    public int Werkdagen { get; set; }
    public int? MaxWerkdagen { get; set; }
    public List<PlanningAanpassingRij> Rijen { get; set; } = new();
    /// <summary>De bruto vloeroppervlaktes waarmee gerekend is (gelijkvloers eerst).</summary>
    public List<double> Oppervlaktes { get; set; } = new();
    /// <summary>Wijzigingen die niet konden (bv. een kring) en daarom overgeslagen zijn.</summary>
    public List<string> Geweigerd { get; set; } = new();
}

public sealed class PlanningAanpassingRij
{
    public string Fase { get; set; } = "";
    public string Naam { get; set; } = "";
    /// <summary>Leeg = nieuwe taak.</summary>
    public int? Oud { get; set; }
    /// <summary>Leeg = weggelaten.</summary>
    public int? Nieuw { get; set; }
}

public sealed class PlanningLaagDeel
{
    public int Verdieping { get; set; }
    public double M2 { get; set; }
}
