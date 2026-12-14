namespace UniversiteDomain.Entities;

public class Parcours
{
    public long Id { get; set; }
    public string NomParcours { get; set; } = string.Empty;
    public int AnneeFormation { get; set; } = 1;
    public List<Etudiant> Inscrits { get; set; } = [];
    public List<Ue> UesEnseignees { get; set; } = [];

    public override string ToString() => $"ID {Id} : {NomParcours} - Master {AnneeFormation}";
}
