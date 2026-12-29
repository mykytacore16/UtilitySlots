# For the author: builds the mod and puts the file into this folder. .git\hooks\pre-commit runs it when the code has changed.
# The build runs in a neutral folder, because the path of the sources is written into the file.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot; $work = "$env:PUBLIC\UtilityBuild-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
try {
    New-Item -ItemType Directory "$work\UtilitySlots", "$work\save\Mods" | Out-Null
    Copy-Item -LiteralPath "$root\..\tModLoader.targets" $work
    Get-ChildItem -LiteralPath $root -Force | Where-Object { $_.Name -notin '.git', '.vs', 'bin', 'obj', 'docs', 'ready', 'AccessoryReview' } | Copy-Item -Destination "$work\UtilitySlots" -Recurse
    $log = & dotnet build "$work\UtilitySlots\UtilitySlots.csproj" -c Release "-p:ExtraBuildModFlags=-tmlsavedirectory $($work -replace '\\', '/')/save"
    $built = "$work\save\Mods\UtilitySlots.tmod"
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path $built)) { $log | Select-Object -Last 15; 'ready: the build failed, nothing packed'; exit 1 }
    Copy-Item $built "$PSScriptRoot\UtilitySlots.tmod" -Force
    # install.ps1 compares this: is the update already installed, was the download complete
    $hash = (Get-FileHash -LiteralPath $built -Algorithm SHA256).Hash.ToLower()
    [IO.File]::WriteAllText("$PSScriptRoot\version.txt", "$hash`n$((Get-Date).ToString('yyyy-MM-dd HH:mm'))`n")
    'ready: UtilitySlots.tmod is up to date'
    # the same file for the author: in multiplayer both players need identical files
    $mine = "$([Environment]::GetFolderPath('MyDocuments'))\My Games\Terraria\tModLoader\Mods\UtilitySlots.tmod"
    try { Copy-Item $built $mine -Force; 'ready: installed here too' } catch { 'ready: the game is open, install it here later with ready\install.ps1' }
} finally { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
