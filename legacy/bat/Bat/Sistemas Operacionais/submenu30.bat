@echo off
:submenu30 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Sistemas Operacionais
echo ============================
echo.
echo 1. Windows (Desktops e Servidores)
echo 2. Linux (Desktops e Servidores)
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo Windows.....
    start https://terabox.com/s/1K85PGAMFFwUU-1PW0ljQQQ
    pause
    goto :submenu30
    )
if "%escolha%"=="2" (
    echo Abrindo Linux.....
    start https://terabox.com/s/1d6Mdtglw38cA3KxroNjKwg
    pause
    goto :submenu230
    )
if "%escolha%"=="3" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="4" (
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
goto :submenu30