namespace UniversiteDomain.JeuxDeDonnees;

public abstract class BdBuilder
{
    public async Task BuildUniversiteBdAsync()
    {
        await BuildParcoursAsync();
        await BuildEtudiantsAsync();
        await BuildUesAsync();
        await BuildMaquetteAsync();
        await InscrireEtudiantsAsync();
        await NoterAsync();
    }

    protected abstract Task BuildParcoursAsync();
    protected abstract Task BuildEtudiantsAsync();
    protected abstract Task BuildUesAsync();
    protected abstract Task BuildMaquetteAsync();
    protected abstract Task InscrireEtudiantsAsync();
    protected abstract Task NoterAsync();
}
