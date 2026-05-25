@echo off
chcp 65001 >nul
cd /d "%~dp0src\ProjectTracker.ConsoleTest"
echo Это только для СКРИНШОТА 1 в отчете (тест модели).
echo Сайт запускается другим файлом: 2_Запуск_сайта_и_API.bat
echo.
echo Запуск теста ООП-модели...
dotnet run
pause
