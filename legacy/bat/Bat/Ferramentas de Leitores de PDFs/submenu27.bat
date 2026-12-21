@echo off
:submenu27 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Leitores de PDFs
echo ============================
echo.
echo 1. Adobe Acrobat Reader DC
echo 2. Foxit PDF Reader
echo 3. VOLTAR PARA MENU SOFTWARES
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Adobe Acrobat Reader DC.....
    winget install --id=Adobe.Acrobat.Reader.64-bit  -e
    pause
    goto :submenu27
    )
if "%escolha%"=="2" (
    echo Inslatando Foxit PDF Reader......
    winget install --id=Foxit.FoxitReader  -e
    pause
    goto :submenu27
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
goto :submenu27