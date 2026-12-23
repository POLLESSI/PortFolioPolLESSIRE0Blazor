#requires -Version 5.1
[CmdletBinding()]
param([switch]$Test, [switch]$Signer, [string]$Empreinte)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $PSScriptRoot 'PortfolioSignature'
$data = Join-Path $root 'PortFolioPolLESSIRE0Blazor/wwwroot/data'
$proof = Join-Path $root 'security/portfolio.mldsa.json'
function Invoke-PortfolioDotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "Échec de la commande .NET ($LASTEXITCODE)." }
}
if ($Test -and $Signer) { throw 'Choisir soit -Test soit -Signer.' }
Invoke-PortfolioDotnet restore $project --locked-mode
Invoke-PortfolioDotnet build $project -c Release --no-restore
Invoke-PortfolioDotnet run --project $project -c Release --no-build -- test
if ($Test) { return }
Invoke-PortfolioDotnet run --project (Join-Path $PSScriptRoot 'CheckPortfolio') -c Release -- $data
if ($Signer) {
    Invoke-PortfolioDotnet run --project $project -c Release --no-build -- sign $data $proof
    Write-Host "Preuve publique à inclure dans Git — $proof"
    Write-Host 'Ne placer dans la variable Actions que les 96 caractères après le signe égal.'
    return
}
$previous = $env:PORTFOLIO_MLDSA_SHA384
try {
    if ($Empreinte) { $env:PORTFOLIO_MLDSA_SHA384 = $Empreinte }
    Invoke-PortfolioDotnet run --project $project -c Release --no-build -- check $data $proof
}
finally { $env:PORTFOLIO_MLDSA_SHA384 = $previous }
