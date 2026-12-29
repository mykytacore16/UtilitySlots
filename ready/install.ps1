# Puts the ready mod into the Mods folder of tModLoader. Runs when "УСТАНОВИТЬ МОД.bat" is opened and after every "Pull origin".
param([switch]$FromPull, [switch]$Hidden, [switch]$Quiet, [string]$Mods = "$([Environment]::GetFolderPath('MyDocuments'))\My Games\Terraria\tModLoader\Mods")
$ErrorActionPreference = 'Stop'
if ($env:UTILITYSLOTS_TEST_MODS) { $Mods = $env:UTILITYSLOTS_TEST_MODS; $Quiet = $true } # for tests: another folder, no windows
$title = 'Нишевые слоты (Utility Slots)'
if ($FromPull) {
    # GitHub Desktop waits for the end of this script, so the work is done by a second, hidden one
    Start-Process powershell.exe -WindowStyle Hidden -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Hidden -Mods `"$Mods`""
    exit 0
}
function Say([string]$text, [int]$buttons = 0, [int]$icon = 64) {
    if ($Quiet) { [Console]::OutputEncoding = [Text.Encoding]::UTF8; Write-Host $text; return 2 }
    return (New-Object -ComObject WScript.Shell).Popup($text, 0, $title, $buttons + $icon + 0x40000)
}
function Hash([string]$path) { return (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLower() }
try {
    # from now on every pull installs the update
    $hooks = Join-Path (Split-Path $PSScriptRoot) '.git\hooks'
    $canPull = Test-Path -LiteralPath (Split-Path $hooks)
    if ($canPull) {
        New-Item -ItemType Directory -Force $hooks | Out-Null
        $hook = Join-Path $hooks 'post-merge'
        $text = "#!/bin/sh`n# installs the mod after every pull`n`"`$SYSTEMROOT/System32/WindowsPowerShell/v1.0/powershell.exe`" -NoProfile -ExecutionPolicy Bypass -File ready/install.ps1 -FromPull`nexit 0`n"
        if (-not (Test-Path -LiteralPath $hook) -or (Get-Content -LiteralPath $hook -Raw) -match 'ready/install\.ps1') { [IO.File]::WriteAllText($hook, $text) }
    }
    if (-not (Test-Path -LiteralPath (Split-Path $Mods))) { [void](Say 'Папка tModLoader не найдена. Запусти игру через tModLoader один раз, закрой её и повтори установку.' 0 48); exit 1 }
    New-Item -ItemType Directory -Force $Mods | Out-Null
    $info = @(Get-Content -LiteralPath "$PSScriptRoot\version.txt"); $want = $info[0].Trim(); $target = Join-Path $Mods 'UtilitySlots.tmod'
    $first = -not (Test-Path -LiteralPath $target)
    if (-not $first -and (Hash $target) -eq $want) {
        if (-not $Hidden) { [void](Say "Уже стоит последняя версия (сборка $($info[1])).") }
        exit 0
    }
    $new = "$target.new"
    Copy-Item -LiteralPath "$PSScriptRoot\UtilitySlots.tmod" -Destination $new -Force
    if ((Hash $new) -ne $want) { Remove-Item -LiteralPath $new; throw 'Файл мода скачался не полностью или прямо сейчас обновляется. Повтори установку через несколько минут.' }
    while ($true) {
        try { Move-Item -LiteralPath $new -Destination $target -Force; break }
        catch { if ((Say 'Пришло обновление мода, но tModLoader сейчас открыт. Закрой игру и нажми «Повторить».' 5 48) -ne 4) { Remove-Item -LiteralPath $new; exit 1 } }
    }
    $note = "Мод установлен (сборка $($info[1])). Можно запускать tModLoader."
    # the first time the mod is also switched on; later the player's own choice is kept
    $list = Join-Path $Mods 'enabled.json'
    $on = if (Test-Path -LiteralPath $list) { Get-Content -LiteralPath $list -Raw -Encoding UTF8 } else { '[]' }
    if ($first -and $on -notmatch '"UtilitySlots"' -and $on -match '^\s*\[[\s\S]*\]\s*$') {
        $names = @(ConvertFrom-Json $on | ForEach-Object { $_ }) + 'UtilitySlots'
        [IO.File]::WriteAllText($list, (ConvertTo-Json -InputObject $names))
        $on = '"UtilitySlots"'
        $note += "`n`nМод уже включён. Если игра была открыта, перезапусти её."
    }
    if ($on -notmatch '"UtilitySlots"') { $note += "`n`nВключи мод в игре: «Мастерская» → «Управление модами»." }
    if ($canPull -and -not $Hidden) { $note += "`n`nДальше обновления ставятся сами: в GitHub Desktop нажми «Fetch origin», потом «Pull origin»." }
    [void](Say $note)
} catch { [void](Say "Не получилось установить мод.`n`n$($_.Exception.Message)" 0 16); exit 1 }
