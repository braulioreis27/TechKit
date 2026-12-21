@echo off
:submenu28 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Navegadores
echo ============================
echo.
echo 1. Brave 
echo 2. Google Chrome   
echo 3. Opera 
echo 4. Tor Browser
echo 5. Vivaldi
echo 6. Microsoft Edge
echo 7. Mozilla Firefox
echo 8. VOLTAR PARA MENU SOFTWARES
echo 9. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Brave.....
    winget install --id=Brave.Brave  -e
    pause
    goto :submenu28
    )
if "%escolha%"=="2" (
    echo Instalando Google Chrome.....
    winget install --id=Google.Chrome  -e
    pause
    goto :submenu28
    )
if "%escolha%"=="3" (
    echo Instalando Opera....
    winget install --id=Opera.Opera  -e
    pause
    goto :submenu28
    )
if "%escolha%"=="4" (
    echo Instalando Tor Browser.....
    winget install --id=TorProject.TorBrowser  -e
    pause
    goto :submenu28
    )
if "%escolha%"=="5" (
    echo Instalando Vivaldi.....
    winget install --id=VivaldiTechnologies.Vivaldi  -e
    pause
    goto :submenu28
    )
if "%escolha%"=="6" (
    echo Instalando Microsoft Edge.....
    winget install --id=Microsoft.Edge  -e
    pause
    goto :submenu28
    )
if "%escolha%"=="7" (
    echo Instalando Mozilla Firefox.....
    winget install --id=Mozilla.Firefox  -e
    pause
    goto :submenu28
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
goto :submenu28