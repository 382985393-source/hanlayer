[CmdletBinding()]
param([switch]$Test)
$ErrorActionPreference = 'Stop'
$fw = Join-Path ([Environment]::GetFolderPath('Windows')) 'Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fw 'csc.exe'
if (-not (Test-Path -LiteralPath $csc)) { throw 'Windows x64 with .NET Framework 4.8 required' }
$bin = Join-Path $PSScriptRoot 'bin'
[void][IO.Directory]::CreateDirectory($bin)
if ((Get-Item -Force -LiteralPath $bin).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Use a regular output directory' }
foreach ($name in @('Chinese.ico','MakeIcon.exe','HanLayer.exe','HomeTest.exe','LauncherCheck.exe')) {
    $file = Join-Path $bin $name
    if (Test-Path -LiteralPath $file) {
        $item = Get-Item -LiteralPath $file -Force
        if ($item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $item.LinkType) { throw 'Use a clean output directory' }
    }
}
$common = @('/noconfig','/nologo','/utf8output','/codepage:65001','/optimize+','/debug-','/platform:x64','/warnaserror+',"/r:$fw\System.dll","/r:$fw\System.Drawing.dll")
$refs = @('/resource:..\src\zh.txt,zh.txt',"/r:$fw\System.Windows.Forms.dll","/r:$fw\WPF\UIAutomationClient.dll","/r:$fw\WPF\UIAutomationTypes.dll","/r:$fw\WPF\WindowsBase.dll")
Push-Location -LiteralPath $bin
try {
    & $csc @common /out:MakeIcon.exe ..\src\Icon.cs
    if ($LASTEXITCODE) { throw 'Icon compiler failed' }
    & .\MakeIcon.exe
    if ($LASTEXITCODE) { throw 'Icon generation failed' }
    & $csc @common @refs /target:winexe /win32icon:Chinese.ico /out:HanLayer.exe ..\src\Labels.cs ..\src\Render.cs ..\src\Launcher.cs ..\src\Program.cs
    if ($LASTEXITCODE) { throw 'App compilation failed' }
    Copy-Item -LiteralPath '..\LICENSE','..\NOTICE.md' -Destination $bin -ErrorAction Stop
    if ($Test) {
        & $csc @common @refs /out:HomeTest.exe ..\src\Labels.cs ..\src\Render.cs ..\tests\HomeTest.cs
        if ($LASTEXITCODE) { throw 'Layout test compilation failed' }
        & .\HomeTest.exe
        if ($LASTEXITCODE) { throw 'Layout test failed' }
        & $csc @common @refs /out:LauncherCheck.exe ..\src\Labels.cs ..\src\Launcher.cs ..\tests\LauncherCheck.cs
        if ($LASTEXITCODE) { throw 'Routing test compilation failed' }
        & .\LauncherCheck.exe
        if ($LASTEXITCODE) { throw 'Routing test failed' }
    }
    Write-Output 'Built bin\HanLayer.exe'
} finally {
    Pop-Location
}
