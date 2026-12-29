@echo off
if exist "%~dp0ready\install.ps1" (
  powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0ready\install.ps1"
  exit /b
)
rem only this file was downloaded: get the rest from GitHub
echo Downloading Utility Slots...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; [Net.ServicePointManager]::SecurityProtocol='Tls12'; $ProgressPreference='SilentlyContinue'; $d=Join-Path $env:TEMP 'UtilitySlots-install'; New-Item -ItemType Directory -Force $d | Out-Null; foreach($f in 'install.ps1','version.txt','UtilitySlots.tmod'){ Invoke-WebRequest -UseBasicParsing ('https://raw.githubusercontent.com/mykytacore16/UtilitySlots/main/ready/'+$f) -OutFile (Join-Path $d $f) }; & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $d 'install.ps1')"
if errorlevel 1 pause
