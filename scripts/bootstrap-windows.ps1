<#
.SYNOPSIS
  Sets up a Windows laptop to build Robot Rescue and export it to an Android phone.

.DESCRIPTION
  Installs, or skips when already present:
    - Git, the .NET 10 SDK and OpenJDK 17 (Temurin), with winget
    - Godot 4.8 (.NET edition) and its export templates
    - The Android SDK: command-line tools, platform-tools, build-tools 36.1.0,
      platform 36, CMake 3.22.1 and NDK 29.0.14206865, as Godot 4.8 asks for
    - A debug keystore for Android debug builds
  Then sets user environment variables (JAVA_HOME, ANDROID_HOME, GODOT and the
  Godot debug keystore variables), puts a `godot` command on the user PATH, and
  checks every tool. Safe to run again.

.PARAMETER ToolsDir
  Where Godot and the Android SDK go. Default: %LOCALAPPDATA%\RobotRescue\tools.

.PARAMETER SkipWinget
  Do not install Git, .NET or Java; only check that they are there.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File scripts\bootstrap-windows.ps1
#>
[CmdletBinding()]
param(
    [string]$ToolsDir = (Join-Path $env:LOCALAPPDATA 'RobotRescue\tools'),
    [switch]$SkipWinget
)

$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'   # Invoke-WebRequest is much faster without the progress bar

# Versions in one place. Godot 4.8's Android export asks for these SDK parts
# (godot-docs, branch 4.8, tutorials/export/exporting_for_android.rst).
$GodotVersion      = '4.8'
$GodotTag          = "$GodotVersion-stable"
$CmdlineToolsBuild = '14742923'
$AndroidPackages   = @(
    'platform-tools',
    'build-tools;36.1.0',
    'platforms;android-36',
    'cmdline-tools;latest',
    'cmake;3.22.1',
    'ndk;29.0.14206865'
)

function Write-Step([string]$Text) { Write-Host "`n==> $Text" -ForegroundColor Cyan }
function Write-Ok([string]$Text)   { Write-Host "    ok: $Text" -ForegroundColor Green }

function Update-SessionPath {
    $env:Path = [Environment]::GetEnvironmentVariable('Path', 'Machine') + ';' +
                [Environment]::GetEnvironmentVariable('Path', 'User')
}

function Set-UserEnv([string]$Name, [string]$Value) {
    [Environment]::SetEnvironmentVariable($Name, $Value, 'User')
    Set-Item -Path "Env:$Name" -Value $Value
    Write-Ok "$Name = $Value"
}

function Add-UserPath([string]$Dir) {
    $userPath = [Environment]::GetEnvironmentVariable('Path', 'User')
    $parts = @()
    if ($userPath) { $parts = $userPath -split ';' | Where-Object { $_ } }
    if ($parts -notcontains $Dir) {
        [Environment]::SetEnvironmentVariable('Path', (($parts + $Dir) -join ';'), 'User')
        Write-Ok "added to user PATH: $Dir"
    }
    if (($env:Path -split ';') -notcontains $Dir) { $env:Path = "$env:Path;$Dir" }
}

function Get-File([string]$Url, [string]$OutFile) {
    if (Test-Path $OutFile) { return }
    Write-Host "    downloading $Url"
    Invoke-WebRequest -Uri $Url -OutFile "$OutFile.part" -UseBasicParsing
    Move-Item "$OutFile.part" $OutFile
}

function Install-WithWinget([string]$Id, [string]$Check) {
    if (Get-Command $Check -ErrorAction SilentlyContinue) { Write-Ok "$Id already installed"; return }
    if ($SkipWinget) { throw "$Check not found and -SkipWinget was given. Install $Id first." }
    if (-not (Get-Command winget -ErrorAction SilentlyContinue)) {
        throw 'winget is missing. Install "App Installer" from the Microsoft Store, then run this script again.'
    }
    winget install --id $Id --exact --silent --accept-source-agreements --accept-package-agreements
    if ($LASTEXITCODE -ne 0) { throw "winget could not install $Id (exit $LASTEXITCODE)." }
    Update-SessionPath
}

New-Item -ItemType Directory -Force -Path $ToolsDir | Out-Null
$downloads = Join-Path $ToolsDir 'downloads'
New-Item -ItemType Directory -Force -Path $downloads | Out-Null

# 1. Git, .NET 10 SDK, OpenJDK 17 -----------------------------------------------
Write-Step 'Git, .NET 10 SDK and OpenJDK 17'
Install-WithWinget 'Git.Git' 'git'

$hasNet10 = $false
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $hasNet10 = [bool](dotnet --list-sdks | Select-String -Pattern '^10\.')
}
if ($hasNet10) { Write-Ok '.NET 10 SDK already installed' }
elseif ($SkipWinget) { throw '.NET 10 SDK not found and -SkipWinget was given.' }
else {
    winget install --id Microsoft.DotNet.SDK.10 --exact --silent --accept-source-agreements --accept-package-agreements
    if ($LASTEXITCODE -ne 0) { throw "winget could not install Microsoft.DotNet.SDK.10 (exit $LASTEXITCODE)." }
    Update-SessionPath
}

$jdk = Get-ChildItem 'C:\Program Files\Eclipse Adoptium' -Directory -Filter 'jdk-17*' -ErrorAction SilentlyContinue |
       Sort-Object Name -Descending | Select-Object -First 1
if (-not $jdk) {
    if ($SkipWinget) { throw 'OpenJDK 17 not found and -SkipWinget was given.' }
    winget install --id EclipseAdoptium.Temurin.17.JDK --exact --silent --accept-source-agreements --accept-package-agreements
    if ($LASTEXITCODE -ne 0) { throw "winget could not install EclipseAdoptium.Temurin.17.JDK (exit $LASTEXITCODE)." }
    $jdk = Get-ChildItem 'C:\Program Files\Eclipse Adoptium' -Directory -Filter 'jdk-17*' |
           Sort-Object Name -Descending | Select-Object -First 1
}
if (-not $jdk) { throw 'OpenJDK 17 is still missing after installing it.' }
Set-UserEnv 'JAVA_HOME' $jdk.FullName
Add-UserPath (Join-Path $jdk.FullName 'bin')

# 2. Godot 4.8 (.NET) and export templates --------------------------------------
Write-Step "Godot $GodotVersion (.NET) and its export templates"
$godotDir = Join-Path $ToolsDir "Godot_v$($GodotTag)_mono_win64"
$godotExe = Join-Path $godotDir "Godot_v$($GodotTag)_mono_win64.exe"
$godotConsole = Join-Path $godotDir "Godot_v$($GodotTag)_mono_win64_console.exe"
if (-not (Test-Path $godotExe)) {
    $zip = Join-Path $downloads "Godot_v$($GodotTag)_mono_win64.zip"
    Get-File "https://github.com/godotengine/godot/releases/download/$GodotTag/Godot_v$($GodotTag)_mono_win64.zip" $zip
    Expand-Archive -Path $zip -DestinationPath $ToolsDir -Force
}
if (-not (Test-Path $godotExe)) { throw "Godot not found at $godotExe after unpacking." }
Write-Ok $godotExe

$templatesDir = Join-Path $env:APPDATA "Godot\export_templates\$GodotVersion.stable.mono"
if (-not (Test-Path (Join-Path $templatesDir 'version.txt'))) {
    $tpz = Join-Path $downloads "Godot_v$($GodotTag)_mono_export_templates.tpz"
    Get-File "https://github.com/godotengine/godot/releases/download/$GodotTag/Godot_v$($GodotTag)_mono_export_templates.tpz" $tpz
    $unpack = Join-Path $downloads 'templates-unpack'
    if (Test-Path $unpack) { Remove-Item $unpack -Recurse -Force }
    $tpzZip = "$tpz.zip"
    Copy-Item $tpz $tpzZip -Force                       # Expand-Archive only accepts .zip
    Expand-Archive -Path $tpzZip -DestinationPath $unpack -Force
    Remove-Item $tpzZip
    New-Item -ItemType Directory -Force -Path $templatesDir | Out-Null
    Copy-Item -Path (Join-Path $unpack 'templates\*') -Destination $templatesDir -Recurse -Force
    Remove-Item $unpack -Recurse -Force
}
Write-Ok "export templates in $templatesDir"

# A `godot` command for terminals and scripts (the console build prints to the terminal).
$binDir = Join-Path $ToolsDir 'bin'
New-Item -ItemType Directory -Force -Path $binDir | Out-Null
Set-Content -Path (Join-Path $binDir 'godot.cmd') -Encoding ASCII -Value "@`"$godotConsole`" %*"
Add-UserPath $binDir
Set-UserEnv 'GODOT' $godotExe

# 3. Android SDK ----------------------------------------------------------------
Write-Step 'Android SDK'
$sdk = Join-Path $ToolsDir 'android-sdk'
$sdkManager = Join-Path $sdk 'cmdline-tools\latest\bin\sdkmanager.bat'
if (-not (Test-Path $sdkManager)) {
    $zip = Join-Path $downloads "commandlinetools-win-$($CmdlineToolsBuild)_latest.zip"
    Get-File "https://dl.google.com/android/repository/commandlinetools-win-$($CmdlineToolsBuild)_latest.zip" $zip
    $unpack = Join-Path $downloads 'cmdline-unpack'
    if (Test-Path $unpack) { Remove-Item $unpack -Recurse -Force }
    Expand-Archive -Path $zip -DestinationPath $unpack -Force
    $target = Join-Path $sdk 'cmdline-tools\latest'
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    Copy-Item -Path (Join-Path $unpack 'cmdline-tools\*') -Destination $target -Recurse -Force
    Remove-Item $unpack -Recurse -Force
}
Set-UserEnv 'ANDROID_HOME' $sdk
Set-UserEnv 'ANDROID_SDK_ROOT' $sdk
Add-UserPath (Join-Path $sdk 'platform-tools')

Write-Host '    accepting Android SDK licences'
$yes = ('y' + [Environment]::NewLine) * 30
$yes | & $sdkManager --sdk_root=$sdk --licenses | Out-Null
Write-Host '    installing Android SDK packages (this can take a while)'
& $sdkManager --sdk_root=$sdk @AndroidPackages
if ($LASTEXITCODE -ne 0) { throw "sdkmanager failed (exit $LASTEXITCODE)." }
Write-Ok "Android SDK in $sdk"

# 4. Debug keystore -------------------------------------------------------------
Write-Step 'Debug keystore'
$keystoreDir = Join-Path $env:USERPROFILE '.android'
$keystore = Join-Path $keystoreDir 'debug.keystore'
if (-not (Test-Path $keystore)) {
    New-Item -ItemType Directory -Force -Path $keystoreDir | Out-Null
    & (Join-Path $env:JAVA_HOME 'bin\keytool.exe') -genkeypair -v -keystore $keystore `
        -storepass android -keypass android -alias androiddebugkey `
        -keyalg RSA -keysize 2048 -validity 10000 `
        -dname 'CN=Android Debug,O=Android,C=US'
    if ($LASTEXITCODE -ne 0) { throw "keytool failed (exit $LASTEXITCODE)." }
}
Set-UserEnv 'GODOT_ANDROID_KEYSTORE_DEBUG_PATH' $keystore
Set-UserEnv 'GODOT_ANDROID_KEYSTORE_DEBUG_USER' 'androiddebugkey'
Set-UserEnv 'GODOT_ANDROID_KEYSTORE_DEBUG_PASSWORD' 'android'

# 5. Check ----------------------------------------------------------------------
Write-Step 'Check'
$failed = @()
function Test-Tool([string]$Name, [scriptblock]$Probe) {
    # Native tools such as java print their version on stderr; with 'Stop',
    # Windows PowerShell 5.1 would turn that into an error.
    $ErrorActionPreference = 'Continue'
    $global:LASTEXITCODE = 0
    try {
        $out = (& $Probe 2>&1 | Out-String).Trim()
        if ($LASTEXITCODE -and $LASTEXITCODE -ne 0) { throw $out }
        Write-Ok "$Name : $(($out -split "`n")[0])"
    } catch {
        Write-Host "    FAILED: $Name ($($_.Exception.Message))" -ForegroundColor Red
        $script:failed += $Name
    }
}
Test-Tool 'git'    { git --version }
Test-Tool '.NET 10' { if (-not (dotnet --list-sdks | Select-String '^10\.')) { throw 'no 10.x SDK' }; 'SDK 10 present' }
Test-Tool 'java'   { & (Join-Path $env:JAVA_HOME 'bin\java.exe') -version }
Test-Tool 'godot'  { & $godotConsole --headless --version }
Test-Tool 'adb'    { & (Join-Path $sdk 'platform-tools\adb.exe') version }

$devices = & (Join-Path $sdk 'platform-tools\adb.exe') devices | Select-Object -Skip 1 | Where-Object { $_ -match '\tdevice$' }
if ($devices) { Write-Ok "Android phone connected: $($devices -join ', ')" }
else {
    Write-Host '    no Android phone found. Turn on USB debugging (Settings > About phone > tap Build number 7 times,' -ForegroundColor Yellow
    Write-Host '    then Developer options > USB debugging), plug it in, accept the prompt, and run: adb devices' -ForegroundColor Yellow
}

Write-Host ''
if ($failed.Count -gt 0) {
    Write-Host "Done with problems: $($failed -join ', '). Fix them and run this script again." -ForegroundColor Red
    exit 1
}
Write-Host 'Done. Open a NEW terminal so the environment variables and PATH apply.' -ForegroundColor Green
Write-Host 'In Godot, check Editor > Editor Settings > Export > Android: the Java SDK and Android SDK paths should be filled in.'
