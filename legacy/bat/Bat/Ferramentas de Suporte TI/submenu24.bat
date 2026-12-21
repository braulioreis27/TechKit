@echo off
:submenu24 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Suporte TI
echo ============================
echo.
echo 1. Boot Repair Disk
echo 2. Clonezilla
echo 3. Hiren's BootCD
echo 4. Rescuezilla
echo 5. SystemRescue
echo 6. WimPE 11-10-8 Sergei Strelec
echo 7. VOLTAR PARA MENU SOFTWARES
echo 8. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://sourceforge.net/p/boot-repair-cd/home/pt/
    pause
    goto :submenu24
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial......
    start https://clonezilla.org/downloads.php
    pause
    goto :submenu24
    )
if "%escolha%"=="3" (
    echo Abrindo o site Oficial......
    start https://www.hirensbootcd.org/download/
    pause
    goto :submenu24
    )
if "%escolha%"=="4" (
    echo Abrindo o site Oficial......
    start https://rescuezilla.com/
    pause
    goto :submenu24
    )
if "%escolha%"=="5" (
    echo Abrindo o site Oficial......
    start https://www.system-rescue.org/Download/
    pause
    goto :submenu24
    )
if "%escolha%"=="6" (
    echo Abrindo o site Oficial......
    start https://sergeistrelec.name/winpe-10-8-sergei-strelec-english/
    pause
    goto :submenu24
    )
if "%escolha%"=="7" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="8" (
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
goto :submenu24