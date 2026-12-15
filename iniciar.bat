@echo off
rem Isekai Desnecessario - modo uso diario: API + front compilado em http://localhost:5008
rem Uso: iniciar.bat          (compila o front so se ainda nao existir)
rem      iniciar.bat build    (forca recompilar o front, depois de mexer no codigo Angular)
cd /d "%~dp0"
set FRONT=frontend\isekai-desnecessario-app
if /i "%~1"=="build" goto compilar
if exist "%FRONT%\dist\isekai-desnecessario\browser\index.html" goto rodar
:compilar
echo Compilando o frontend...
pushd "%FRONT%"
if not exist node_modules call npm install || goto erro
call npm run build || goto erro
popd
:rodar
start "" cmd /c "timeout /t 8 >nul & start http://localhost:5008"
dotnet run --project backend\IsekaiDesnecessario.API
goto :eof
:erro
popd
echo Falha ao compilar o frontend.
pause
