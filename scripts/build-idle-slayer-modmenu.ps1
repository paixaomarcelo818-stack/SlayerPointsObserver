[CmdletBinding()]
param([string]$GamePath = $env:IDLESLAYER_PATH)

$ErrorActionPreference = "Stop"
if ([string]::IsNullOrWhiteSpace($GamePath)) { throw "Defina IDLESLAYER_PATH ou informe -GamePath com a pasta do Idle Slayer." }
$GamePath = (Resolve-Path -LiteralPath $GamePath).Path
$requiredAssemblies = @(
    "MelonLoader/net6/MelonLoader.dll",
    "MelonLoader/net6/Il2CppInterop.Runtime.dll",
    "MelonLoader/net6/Il2CppInterop.Common.dll",
    "MelonLoader/Il2CppAssemblies/Il2Cppmscorlib.dll",
    "MelonLoader/Il2CppAssemblies/Assembly-CSharp.dll",
    "MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll",
    "MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll"
)
$missing = @()
foreach ($relativePath in $requiredAssemblies) {
    $fullPath = Join-Path $GamePath ($relativePath -replace "/", [IO.Path]::DirectorySeparatorChar)
    if (-not (Test-Path -LiteralPath $fullPath -PathType Leaf)) { $missing += $relativePath }
}
if ($missing.Count -gt 0) {
    Write-Host "Assemblies obrigatorias nao encontradas:" -ForegroundColor Red
    $missing | ForEach-Object { Write-Host " - $_" }
    throw "Build interrompido. Confira a versao do MelonLoader e a estrutura da instalacao."
}
$env:IDLESLAYER_PATH = $GamePath
Write-Host "Instalacao: $GamePath"
Write-Host "Compilando o Hub em Release..."
dotnet build "projects/IdleSlayerModMenuHub/IdleSlayerModMenu.csproj" --configuration Release "-p:IdleSlayerPath=$GamePath"
if ($LASTEXITCODE -ne 0) { throw "A compilacao do Hub falhou. Veja os erros acima." }
Write-Host "Build concluido. Isso confirma compilacao, nao teste dentro do jogo." -ForegroundColor Green
