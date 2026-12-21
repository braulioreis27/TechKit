@echo off
:submenu30_02 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Linux (Desktops e Servidores)
echo ============================
echo.
echo 1. Big Linux
echo 2. Linux Mint
echo 3. Pop OS
echo 4. Ubuntu
echo 5. ZorinOS
echo 6. Debian
echo 7. Kali Linux
echo 8. Fedora
echo 9. Open Media Vault
echo 10. TrueNAS
echo 11. Servidor Segundário
echo 12. VOLTAR PARA MENU ANTERIOR
echo 13. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial.....
    start https://www.biglinux.com.br/download/
    pause
    goto :submenu30_02
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial.....
    start https://www.linuxmint.com/download.php
    pause
    goto :submenu30_02
    )
if "%escolha%"=="3" (
    echo Abrindo o site Oficial.....
    start https://pop.system76.com/
    pause
    goto :submenu30_02
    )
if "%escolha%"=="4" (
    echo Abrindo o site Oficial.....
    start https://ubuntu.com/download
    pause
    goto :submenu30_02
    )
if "%escolha%"=="5" (
    echo Abrindo o site Oficial.....
    start https://zorin.com/os/download/
    pause
    goto :submenu30_02
    )
if "%escolha%"=="6" (
    echo Abrindo o site Oficial.....
    start https://www.debian.org/download
    pause
    goto :submenu30_02
    )
if "%escolha%"=="7" (
    echo Abrindo o site Oficial.....
    start https://www.kali.org/get-kali/#kali-platforms
    pause
    goto :submenu30_02
    )
if "%escolha%"=="8" (
    echo Abrindo o site Oficial.....
    start https://fedoraproject.org/workstation/download/
    pause
    goto :submenu30_02
    )
if "%escolha%"=="9" (
    echo Abrindo o site Oficial.....
    start https://www.openmediavault.org/?page_id=77
    pause
    goto :submenu30_02
    )
if "%escolha%"=="10" (
    echo Abrindo o site Oficial.....
    start https://www.truenas.com/download-truenas-core/
    pause
    goto :submenu30_02
    )
if "%escolha%"=="11" (
    echo Abrindo o site Terabox.....
    start https://terabox.com/s/1bsiliR-OsBMa13JgOBM9pg
    pause
    goto :submenu30_02
    )
if "%escolha%"=="12" (
    @echo off
    call submenu30.bat
)

if "%escolha%"=="13" (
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
goto :submenu30_02