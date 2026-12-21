@echo off
:submenu20 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Criação Sistemas Bootavel
echo ============================
echo.
echo 1. Balena Etcher 
echo 2. Rufus
echo 3. Ventoy
echo 4. WinToUSB
echo 5. Yumi
echo 6. UNetbootin
echo 7. VOLTAR PARA MENU SOFTWARES
echo 8. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://etcher.balena.io/
    pause
    goto :submenu20
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial....
    start https://rufus.ie/pt_BR/
    pause
    goto :submenu20
)
if "%escolha%"=="3" (
   echo Abrindo o site Oficial....
    start https://www.ventoy.net/en/download.html
    pause
    goto :submenu20
)
if "%escolha%"=="4" (
   echo Abrindo o site Oficial....
    start https://www.easyuefi.com/wintousb/
    pause
    goto :submenu20
)
if "%escolha%"=="5" (
   echo Abrindo o site Oficial....
    start https://www.pendrivelinux.com/yumi-multiboot-usb-creator/
    pause
    goto :submenu20
)
if "%escolha%"=="6" (
   echo Abrindo o site Oficial....
    start https://unetbootin.github.io/
    pause
    goto :submenu20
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
goto :submenu20