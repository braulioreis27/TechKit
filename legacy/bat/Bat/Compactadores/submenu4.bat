@echo off
:submenu4 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Compactadores
echo ============================
echo.
echo 1. Winrar
echo 2. 7-Zip
echo 3. Ativador do Winrar
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Winrar....
    winget install --id=RARLab.WinRAR  -e
    pause
    goto :submenu4
)
if "%escolha%"=="2" (
    echo Instalando 7-Zip....
    winget install --id=7zip.7zip  -e
    pause
    goto :submenu4
)
if "%escolha%"=="3" (
    echo Abrindo a pasta do Ativador do Winrar....
    start https://terabox.com/s/1cckz8HEVIHh4MhwLqSp3VQ
    pause
    goto :submenu4
)
if "%escolha%"=="4" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="5" (
    @echo off
    cd ..
    cd ./Index
    call tela_principal.bat
)
if "%escolha%"=="0" (
    exit
)

echo Escolha inválida. Tente novamente.
pause
goto :submenu4