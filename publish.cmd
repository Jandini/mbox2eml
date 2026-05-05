@echo off
setlocal

set "PROJECT=src\mbox2eml\mbox2eml.csproj"
set "CONFIG=Release"
set "RID=win-x64"
set "OUTDIR=artifacts\publish\win-x64"

echo Publishing %PROJECT%...
dotnet publish "%PROJECT%" ^
  -c %CONFIG% ^
  -r %RID% ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:PublishTrimmed=true ^
  -p:TrimMode=partial ^
  -p:InvariantGlobalization=true ^
  -o "%OUTDIR%"

if errorlevel 1 (
  echo Publish failed.
  exit /b 1
)

echo Publish completed. Output: %OUTDIR%
exit /b 0
