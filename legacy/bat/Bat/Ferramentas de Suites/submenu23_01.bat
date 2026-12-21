@echo off
:submenu23_01 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  OpenSource Offices
echo ============================
echo.
echo 1. OnlyOffice Desktop
echo 2. LibreOffice
echo 3. VOLTAR PARA MENU ANTERIOR
echo 4. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Inslatando OnlyOffice Desktop......
    winget install --id=ONLYOFFICE.DesktopEditors  -e 
    pause
    goto :submenu23_01
    )
if "%escolha%"=="2" (
    echo Inslatando LibreOffice....
    winget install --id=TheDocumentFoundation.LibreOffice  -e
    pause
    goto :submenu23_01
)
if "%escolha%"=="3" (
    @echo off
    call submenu23.bat
)
if "%escolha%"=="4" (
    @echo off
    cd .. 
    call tela_principal.bat
)
if "%escolha%"=="0" (
    echo Saindo do Menu de Ferramentas de Codec
    exit
)

echo Escolha inválida. Tente novamente.
pause
goto :submenu23_01