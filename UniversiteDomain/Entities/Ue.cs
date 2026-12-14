namespace UniversiteDomain.Entities;

public class Ue
{
    public long Id { get; set; }
    public string NumeroUe { get; set; } = string.Empty;
    public string Intitule { get; set; } = string.Empty;
    public List<Parcours> EnseigneeDans { get; set; } = [];
    public List<Note> Notes { get; set; } = [];

    public override string ToString() => $"ID {Id} : {NumeroUe} - {Intitule}";
}
