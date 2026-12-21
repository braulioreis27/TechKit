@echo off
:submenu19_02 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Limpadores e Otimizadores 
echo ============================
echo.
echo 1. CCleaner
echo 2. Optimizer 
echo 3. Dism++ 
echo 4. Glary Utilities
echo 5. Windows Sysinternals 
echo 6. Outros Otimizadores
echo 7. VOLTAR PARA O MENU ANTERIOR
echo 8. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando CCleaner....
    winget install --id=Piriform.CCleaner  -e
    pause
    goto :submenu19_02
)
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://github.com/hellzerg/optimizer/releases
    pause
    goto :submenu19_02
)
if "%escolha%"=="3" (
    echo Abrindo o site Oficial....
    start https://github.com/Chuyu-Team/Dism-Multi-language
    pause
    goto :submenu19_02
)
if "%escolha%"=="4" (
    echo Instalando Glary Utilities....
    winget install --id=Glarysoft.GlaryUtilities  -e
    pause
    goto :submenu19_02
)
if "%escolha%"=="5" (
    echo Abrindo o site Terabox....
    start https://learn.microsoft.com/pt-br/sysinternals/downloads/
    pause
    goto :submenu19_02
)
if "%escolha%"=="6" (
    echo Abrindo o site Terabox....
    start https://terabox.com/s/1h-IW2qmmktgoNLLN7tb_rQ
    pause
    goto :submenu19_02
)
if "%escolha%"=="7" (
    @echo off
    call submenu19.bat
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
goto :submenu19_02