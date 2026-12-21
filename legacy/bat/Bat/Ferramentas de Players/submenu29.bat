@echo off
:submenu29 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Players
echo ============================
echo.
echo 1. AIMP 
echo 2. Audacity  
echo 3. Spotify 
echo 4. VLC Media Player
echo 5. VOLTAR PARA MENU SOFTWARES
echo 6. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando AIMP.....
    winget install --id=AIMP.AIMP  -e
    pause
    goto :submenu29
    )
if "%escolha%"=="2" (
    echo Instalando Audacity.....
    winget install --id=Audacity.Audacity  -e
    pause
    goto :submenu29
    )
if "%escolha%"=="3" (
    echo Instalando Spotify.....
    winget install --id=Spotify.Spotify  -e
    pause
    goto :submenu29
    )
if "%escolha%"=="4" (
    echo Instalando VLC.....
    winget install --id=VideoLAN.VLC  -e
    pause
    goto :submenu29
    )
if "%escolha%"=="5" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="6" (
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
goto :submenu29