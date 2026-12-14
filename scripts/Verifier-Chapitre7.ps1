param([int]$Port = 5077, [string]$ArtifactsPath, [switch]$LaisserOuvert)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (!$ArtifactsPath) {
    $ArtifactsPath = Join-Path $env:TEMP 'universite-chapitre7-build'
    dotnet build (Join-Path $root 'UniversiteBackEnd.sln') --artifacts-path $ArtifactsPath --nologo
    if ($LASTEXITCODE) { throw 'Compilation échouée.' }
}
$api = Join-Path $ArtifactsPath 'bin/UniversiteRestApi/debug/UniversiteRestApi.dll'
if (!(Test-Path -LiteralPath $api)) { throw 'API compilée introuvable.' }
$testDir = Join-Path $env:TEMP ('universite-ch7-http-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($testDir)
$baseUri = "http://127.0.0.1:$Port"
$pw = 'Local!9a-' + [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(20))
$newPw = 'Nouveau!9a-' + [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(20))
$si = [Diagnostics.ProcessStartInfo]::new((Get-Command dotnet).Source)
$si.UseShellExecute = $false
$si.CreateNoWindow = $true
$si.WorkingDirectory = $testDir
$si.ArgumentList.Add($api)
$si.Environment['ASPNETCORE_URLS'] = $baseUri
$si.Environment['ASPNETCORE_ENVIRONMENT'] = 'Development'
$si.Environment['Database__Provider'] = 'Sqlite'
$si.Environment['Database__SeedDemoData'] = 'true'
$si.Environment['Demo__Password'] = $pw
$si.Environment['ConnectionStrings__SqliteConnection'] = 'Data Source=demo.sqlite'
$si.Environment['Logging__LogLevel__Default'] = 'Warning'
$si.Environment['Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command'] = 'Warning'
$si.Environment['Logging__LogLevel__Microsoft.Hosting.Lifetime'] = 'Warning'

function Requete([string]$Path, [string]$Method = 'GET', [hashtable]$Body, [string]$Token) {
    $opt = @{ Uri = $baseUri + $Path; Method = $Method; SkipHttpErrorCheck = $true; TimeoutSec = 10 }
    if ($Body) { $opt.ContentType = 'application/json'; $opt.Body = $Body | ConvertTo-Json -Compress }
    if ($Token) { $opt.Headers = @{ Authorization = "Bearer $Token" } }
    Invoke-WebRequest @opt
}
function Attendre($Reponse, [int]$Code, [string]$Libelle) {
    if ($Reponse.StatusCode -ne $Code) { throw "$Libelle : attendu $Code, obtenu $($Reponse.StatusCode)." }
    "$Libelle : HTTP $Code"
}
function Connexion([string]$Email, [string]$Password) {
    $ret = Requete '/api/Account/login' POST @{ email = $Email; password = $Password }
    if ($ret.StatusCode -ne 200) { throw "Connexion de démonstration refusée : HTTP $($ret.StatusCode)." }
    $jwt = ($ret.Content | ConvertFrom-Json).token
    if (!$jwt) { throw 'JWT absent de la réponse.' }
    $jwt
}

$proc = [Diagnostics.Process]::Start($si)
$succes = $false
try {
    $swagger = $null
    for ($i = 0; $i -lt 40 -and !$swagger; $i++) {
        if ($proc.HasExited) { throw "Le serveur s’est arrêtée (code $($proc.ExitCode))." }
        try { $swagger = Requete '/swagger/v1/swagger.json' } catch { Start-Sleep -Milliseconds 400 }
    }
    if (!$swagger) { throw 'Le serveur ne répond pas.' }
    Attendre $swagger 200 'Swagger'
    $openApi = $swagger.Content | ConvertFrom-Json
    if ($openApi.components.securitySchemes.Bearer.scheme -ne 'bearer') { throw 'Schéma Bearer absent de Swagger.' }
    Attendre (Requete '/api/Etudiant/1') 401 'Sans JWT'
    Attendre (Requete '/api/Account/login' POST @{email='etudiant01@example.test';password='Demo-refuse!009'}) 401 'Mauvais mot de passe'
    $student = Connexion 'etudiant01@example.test' $pw
    $scolarite = Connexion 'scolarite@example.test' $pw
    $responsable = Connexion 'responsable@example.test' $pw
    'Connexion réelle de trois rôles : JWT obtenu'
    $own = Requete '/api/Etudiant/complet/1' -Token $student
    Attendre $own 200 'Étudiant : ses propres notes'
    $data = $own.Content | ConvertFrom-Json
    if ($data.parcoursSuivi.nomParcours -ne 'DEMO-OSIE' -or
        $data.notesObtenues.Count -ne 1 -or $data.notesObtenues[0].valeur -ne 10 -or
        $data.notesObtenues[0].ueDto.numeroUe -ne 'DEMO-INFO18') { throw 'Les notes, le parcours ou les UE ne correspondent pas aux données attendues.' }
    'Données lues : DEMO-OSIE, DEMO-INFO18, 10/20'
    Attendre (Requete '/api/Etudiant/complet/2' -Token $student) 403 'Étudiant : notes autre étudiant'
    Attendre (Requete '/api/Etudiant/2' -Token $student) 403 'Étudiant : fiche autre étudiant'
    Attendre (Requete '/api/Etudiant/complet/2' -Token $scolarite) 200 'Scolarité : dossier complet'
    Attendre (Requete '/api/Etudiant/complet/2' -Token $responsable) 200 'Responsable : dossier complet'
    Attendre (Requete '/api/Etudiant/complet/99' -Token $responsable) 404 'Étudiant inexistant'
    $body = @{numEtud='DEMO-CH7-POST';nom='Vérification';prenom='Test';email='ch7-post@example.test';password=$newPw}
    Attendre (Requete '/api/Etudiant' POST $body $student) 403 'Étudiant : création interdite'
    $body.password = 'motdepasseincomplet'
    Attendre (Requete '/api/Etudiant' POST $body $scolarite) 400 'Scolarité : mot de passe non conforme'
    $body.password = $newPw
    $creation = Requete '/api/Etudiant' POST $body $scolarite
    Attendre $creation 201 'Scolarité : création de la fiche et du compte (rollback vérifié)'
    $id = ($creation.Content | ConvertFrom-Json).id
    $nouveau = Connexion $body.email $newPw
    Attendre (Requete "/api/Etudiant/$id" -Token $nouveau) 200 'Nouveau compte : accès à sa fiche'
    $succes = $true
    if ($LaisserOuvert) { "SWAGGER=$baseUri/swagger/index.html" }
}
finally {
    if ((!$LaisserOuvert -or !$succes) -and !$proc.HasExited) { $proc.Kill(); $proc.WaitForExit() }
    $proc.Dispose()
}
