@echo off
:submenu7 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Desfragmentadores de Discos
echo ============================
echo.
echo 1. Auslogics Disk Defrag 
echo 2. Defraggler 
echo 3. Disk SpeedUp 
echo 4. Hard Disk Sentinel 
echo 5. SSD Fresh Plus 2023 
echo 6. Raxco PerfectDisk Professional Business 
echo 7. SSD Booster .NET 
echo 8. VOLTAR PARA MENU SOFTWARES
echo 9. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Auslogics Disk Defrag ....
    winget install --id=Auslogics.DiskDefrag  -e 
    pause
    goto :submenu7
)

if "%escolha%"=="2" (
    echo Instalando Defraggler....
    winget install --id=Piriform.Defraggler  -e
    pause
    goto :submenu7
)

if "%escolha%"=="3" (
    echo Abrindo o site Oficial...
    start https://www.glarysoft.com/disk-speedup/
    pause
    goto :submenu7
)
if "%escolha%"=="4" (
    echo Abrindo o site Oficial...
    start https://terabox.com/s/1WioYEdA_1YXsH_NF2GKqvw
    pause
    goto :submenu7
)
if "%escolha%"=="5" (
    echo Abrindo o site Oficial...
    start https://terabox.com/s/1WioYEdA_1YXsH_NF2GKqvw
    pause
    goto :submenu7
)
if "%escolha%"=="6" (
    echo Abrindo o site Oficial...
    start https://terabox.com/s/1WioYEdA_1YXsH_NF2GKqvw
    pause
    goto :submenu7
)
if "%escolha%"=="7" (
    echo Abrindo o site Oficial...
    start https://terabox.com/s/1WioYEdA_1YXsH_NF2GKqvw
    pause
    goto :submenu7
)
if "%escolha%"=="8" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="9" (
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
goto :submenu7