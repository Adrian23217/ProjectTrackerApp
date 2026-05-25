@echo off
chcp 65001 >nul
cd /d "%~dp0src\ProjectTracker.Api"
echo.
echo ========================================
echo  Трекер учебных проектов - запуск API
echo ========================================
echo.
echo После запуска откройте в браузере:
echo   Сайт:    http://localhost:5178
echo   Swagger: http://localhost:5178/swagger
echo.
echo Чтобы остановить сервер - закройте это окно или Ctrl+C
echo.
dotnet run --launch-profile http
pause
