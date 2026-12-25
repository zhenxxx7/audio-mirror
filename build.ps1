$ErrorActionPreference = 'Stop'
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$csPath = Join-Path $dir 'AudioMirror.cs'
$exePath = Join-Path $dir 'AudioMirror.exe'

if (Test-Path $exePath) {
    Remove-Item -Path $exePath -Force
}

$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.OutputAssembly = $exePath
$cp.GenerateExecutable = $true
$cp.CompilerOptions = '/target:winexe /platform:x64 /optimize+'
$cp.ReferencedAssemblies.Add('System.dll') | Out-Null
$cp.ReferencedAssemblies.Add('System.Core.dll') | Out-Null
$cp.ReferencedAssemblies.Add('System.Drawing.dll') | Out-Null
$cp.ReferencedAssemblies.Add('System.Windows.Forms.dll') | Out-Null

Add-Type -Path $csPath -CompilerParameters $cp
if (-not (Test-Path $exePath)) {
    throw "Build failed: $exePath was not created."
}
Write-Host "Built GUI $exePath successfully."
