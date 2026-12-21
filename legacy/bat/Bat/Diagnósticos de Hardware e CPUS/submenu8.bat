@echo off
:submenu8 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Diagnósticos de Hardware e CPUS
echo ============================
echo.
echo 1. AIDA64 Extreme
echo 2. CPU-Z 
echo 3. CrystalDiskInfo
echo 4. CrystalDiskMark 
echo 5. Geekbench 
echo 6. HWiNFO
echo 7. Speccy
echo 8. ThrottleStop
echo 9. VOLTAR PARA MENU SOFTWARES
echo 10. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando AIDA64 Extreme ....
    winget install --id=FinalWire.AIDA64.Extreme  -e
    pause
    goto :submenu8
)

if "%escolha%"=="2" (
    echo Instalando CPU-Z....
    winget install --id=CPUID.CPU-Z  -e
    pause
    goto :submenu7
)

if "%escolha%"=="3" (
    echo Instalando CrystalDiskInfo....
    winget install --id=CrystalDewWorld.CrystalDiskInfo  -e
    pause
    goto :submenu8
)
if "%escolha%"=="4" (
    echo Instalando CrystalDiskMark....
    winget install --id=CrystalDewWorld.CrystalDiskMark  -e
    pause
    goto :submenu8
)
if "%escolha%"=="5" (
    echo Instalando Geekbench....
    winget install --id=PrimateLabs.Geekbench.5  -e
    pause
    goto :submenu8
)
if "%escolha%"=="6" (
    echo Instalando HWiNFO....
    winget install --id=REALiX.HWiNFO  -e
    pause
    goto :submenu8
)
if "%escolha%"=="7" (
    echo Instalando Speccy....
    winget install --id=Piriform.Speccy  -e
    pause
    goto :submenu8
)
if "%escolha%"=="8" (
    echo Abrindo o site Oficial....
    start https://www.techpowerup.com/download/techpowerup-throttlestop/
    pause
    goto :submenu8
)
if "%escolha%"=="9" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="10" (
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
goto :submenu8