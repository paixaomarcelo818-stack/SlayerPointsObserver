[CmdletBinding()]
param([string]$GamePath = $env:IDLESLAYER_PATH)

$ErrorActionPreference = "Stop"
if ([string]::IsNullOrWhiteSpace($GamePath)) {
    throw "Defina IDLESLAYER_PATH ou informe -GamePath com a pasta do Idle Slayer."
}

$GamePath = (Resolve-Path -LiteralPath $GamePath).Path
$requiredAssemblies = @(
    "MelonLoader/net6/MelonLoader.dll",
    "MelonLoader/net6/0Harmony.dll",
    "MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll",
    "MelonLoader/Il2CppAssemblies/UnityEngine.IMGUIModule.dll"
)

$missing = @()
foreach ($relativePath in $requiredAssemblies) {
    $relativePath = $relativePath.Replace("/", [IO.Path]::DirectorySeparatorChar)
    $fullPath = Join-Path $GamePath $relativePath
    if (-not (Test-Path -LiteralPath $fullPath -PathType Leaf)) {
        $missing += $relativePath
    }
}

if ($missing.Count -gt 0) {
    Write-Host "Assemblies obrigatorias nao encontradas:" -ForegroundColor Red
    $missing | ForEach-Object { Write-Host " - $_" }
    throw "Build interrompido. Confira se MelonLoader foi iniciado ao menos uma vez e se os assemblies acima existem."
}

$env:IDLESLAYER_PATH = $GamePath
Write-Host "Instalacao: $GamePath"
Write-Host "Compilando o Hub em Release..."
dotnet build "projects/IdleSlayerModMenuHub/IdleSlayerModMenu.csproj" --configuration Release "-p:IdleSlayerPath=$GamePath"
if ($LASTEXITCODE -ne 0) { throw "A compilacao do Hub falhou. Veja os erros acima." }
Write-Host "Build concluido. Isso confirma compilacao, nao teste dentro do jogo." -ForegroundColor Green
