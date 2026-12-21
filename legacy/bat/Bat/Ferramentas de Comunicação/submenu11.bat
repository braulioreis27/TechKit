@echo off
:submenu11 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Comunicação
echo ============================
echo.
echo 1. Skype 
echo 2. Telegram 
echo 3. WhatsApp
echo 4. VOLTAR PARA MENU SOFTWARES
echo 5. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Skype....
    winget install --id=Microsoft.Skype  -e
    pause
    goto :submenu11
)

if "%escolha%"=="2" (
    echo Instalando Telegram....
    winget install --id=Telegram.TelegramDesktop  -e
    pause
    goto :submenu11
)
if "%escolha%"=="3" (
    echo Instalando WhatsApp....
    winget install --id=WhatsApp.WhatsApp  -e
    pause
    goto :submenu11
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
goto :submenu11