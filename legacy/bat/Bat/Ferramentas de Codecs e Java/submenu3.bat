@echo off
:submenu3 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Codecs e Java
echo ============================
echo.
echo 1. Visual C++
echo 2. Dotnet
echo 3. K-Lite Codec Pack Full
echo 4. Java Run Time Environment
echo 5. VOLTAR PARA MENU SOFTWARES
echo 6. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Visual c++ ....
    winget install --id=Microsoft.VCRedist.2015+.x64 -e  && winget install --id=Microsoft.VCRedist.2015+.x86 -e 
    pause
    goto :submenu3
)

if "%escolha%"=="2" (
    echo Instalando Dotnet....
    winget install --id=Microsoft.dotnet  -e
    pause
    goto :submenu3
)

if "%escolha%"=="3" (
    echo Instalando K-Lite Codec Pack Full....
    winget install --id=CodecGuide.K-LiteCodecPack.Full  -e
    pause
    goto :submenu3
)
if "%escolha%"=="4" (
    echo Instalando Java ....
    winget install --id=Oracle.JavaRuntimeEnvironment  -e
    pause
    goto :submenu3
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
goto :submenu3