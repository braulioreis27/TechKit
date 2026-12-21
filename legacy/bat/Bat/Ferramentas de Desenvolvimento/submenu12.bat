@echo off
:submenu12 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Desenvolvimento
echo ============================
echo.
echo 1. Android Studio               
echo 2. Argo UML                     
echo 3. Bootstrap Studio             
echo 4. Dev C++                      
echo 5. Git CMD                      
echo 6. GitHub Desktop            
echo 7. Lazarus
echo 8. Netbeans
echo 9. Notepad++
echo 10. Sublime Text
echo 11. Visual Studio Code
echo 12. Wamp Server
echo 13. Xampp
echo 14. VOLTAR PARA MENU SOFTWARES
echo 15. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Instalando Android Studio....
    winget install --id=Google.AndroidStudio  -e
    pause
    goto :submenu12
)

if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://argouml-tigris-org.github.io/tigris/argouml/
    pause
    goto :submenu12
)

if "%escolha%"=="3" (
    echo Abrindo o site Terabox....
    start https://terabox.com/s/1_ynC0xqKB0OKeGUEM-B1Kw
    pause
    goto :submenu12
)
if "%escolha%"=="4" (
    echo Instalando Dev C++ ....
    winget install --id=Orwell.Dev-C++  -e
    pause
    goto :submenu12
)
if "%escolha%"=="5" (
    echo Instalando Git ....
    winget install --id=Git.Git  -e
    pause
    goto :submenu12
)
if "%escolha%"=="6" (
    echo Abrindo o site Oficial....
    start https://desktop.github.com/
    pause
    goto :submenu12
)
if "%escolha%"=="7" (
    echo Instalando Lazarus....
    winget install --id=Lazarus.Lazarus  -e
    pause
    goto :submenu12
)
if "%escolha%"=="8" (
    echo Abrindo o site Oficial....
    start https://netbeans.apache.org/download/
    pause
    goto :submenu12
)
if "%escolha%"=="9" (
    echo Instalando Notepad++ ....
    winget install --id=Notepad++.Notepad++  -e
    pause
    goto :submenu12
)
if "%escolha%"=="10" (
    echo Instalando Sublime Text ....
    winget install --id=SublimeHQ.SublimeText.4  -e
    pause
    goto :submenu12
)
if "%escolha%"=="11" (
    echo Instalando Visual Studio Code ....
    winget install --id=Microsoft.VisualStudioCode  -e
    pause
    goto :submenu12
)
if "%escolha%"=="12" (
    echo Abrindo o site Oficial ....
    start https://sourceforge.net/projects/wampserver/
    pause
    goto :submenu12
)
if "%escolha%"=="13" (
    echo Instalando Xampp....
    winget install --id=ApacheFriends.Xampp.8.2  -e
    pause
    goto :submenu12
)
if "%escolha%"=="14" (
    @echo off
    cd .. 
    cd ./Index
    call softwares.bat
)
if "%escolha%"=="15" (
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
goto :submenu12