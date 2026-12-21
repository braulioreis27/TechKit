@echo off
:submenu22_03 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Autenticações
echo ============================
echo.
echo 1. Authy Desktop 
echo 2. Bitwarden Desktop
echo 3. VOLTAR PARA MENU ANTERIOR
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Authy Desktop......
    winget install --id=Twilio.Authy  -e
    pause
    goto :submenu22_03
    )
if "%escolha%"=="2" (
    echo Instalando Bitwarden Desktop......
    winget install --id=Bitwarden.Bitwarden  -e
    pause
    goto :submenu22_03
    )
if "%escolha%"=="3" (
    @echo off
    call submenu22.bat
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
goto :submenu22_03