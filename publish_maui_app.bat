@echo off
setlocal

REM Define variables
set PROJECT_PATH=./CognitiveLoadMeasurer.Presentation/CognitiveLoadMeasurer.Presentation.csproj
set OUTPUT_PATH=./publish
set ZIP_PATH=./CognitiveLoadMeasurer-win-x64.zip

REM Clean the solution
echo Cleaning the solution...
dotnet clean

REM Delete bin and obj folders
echo Removing bin and obj folders...
for /d %%i in (bin obj) do (
    for /r %%j in (.) do (
        if exist "%%j\\%%i" rd /s /q "%%j\\%%i"
    )
)

REM Clear the publish folder
echo Clearing the publish folder...
if exist %OUTPUT_PATH% (
    rd /s /q %OUTPUT_PATH%
)
mkdir %OUTPUT_PATH%

REM Restore dependencies
echo Restoring dependencies...
dotnet restore

REM Build the project
echo Building the project...
dotnet build %PROJECT_PATH% -f net9.0-windows10.0.19041.0

REM Publish the project
echo Publishing the project...
dotnet publish %PROJECT_PATH% -c Release -f net9.0-windows10.0.19041.0 -r win-x64 --self-contained true -o %OUTPUT_PATH%

REM Remove existing zip file if it exists
if exist %ZIP_PATH% (
    echo Removing existing zip file...
    del %ZIP_PATH%
)

:: Zip the published output
:: echo Zipping the published output...
:: powershell -Command "Compress-Archive -Path %OUTPUT_PATH%\\* -DestinationPath %ZIP_PATH%"

echo Publish and zip completed successfully.
endlocal
