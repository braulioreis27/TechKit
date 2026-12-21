@echo off
:submenu16 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de FTP
echo ============================
echo.
echo 1. FileZilla
echo 2. PuTTY
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial....
    start https://filezilla-project.org/
    pause
    goto :submenu16
)
if "%escolha%"=="2" (
    echo Instalado PuTTY....
    winget install --id=PuTTY.PuTTY  -e
    pause
    goto :submenu16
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
goto :submenu16