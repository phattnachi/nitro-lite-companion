$fw = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$csc = Join-Path $fw "csc.exe"
$wpf = Join-Path $fw "WPF"
$dir = $PSScriptRoot

& $csc `
    /nologo `
    /target:winexe `
    /optimize+ `
    /platform:x64 `
    /win32manifest:"$dir\app.manifest" `
    /out:"$dir\NitroLiteCompanion.exe" `
    /r:"$wpf\PresentationFramework.dll" `
    /r:"$wpf\PresentationCore.dll" `
    /r:"$wpf\WindowsBase.dll" `
    /r:"$fw\System.Xaml.dll" `
    /r:"$fw\System.Management.dll" `
    /r:"$fw\System.Windows.Forms.dll" `
    /r:"$fw\System.Drawing.dll" `
    /r:"$fw\System.Runtime.Serialization.dll" `
    "$dir\Localization.cs" `
    "$dir\HardwareBackend.cs" `
    "$dir\MainWindow.cs" `
    "$dir\Program.cs"

if ($LASTEXITCODE -eq 0) {
    Write-Host "BUILD SUCCESS: $dir\NitroLiteCompanion.exe" -ForegroundColor Green
} else {
    Write-Host "BUILD FAILED (exit code $LASTEXITCODE)" -ForegroundColor Red
    exit $LASTEXITCODE
}
