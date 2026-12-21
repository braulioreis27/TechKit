@echo off
:submenu22_02 Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo ============================
echo  Ferramentas de Antí-Virus
echo ============================
echo.
echo 1. Avira
echo 2. Avast
echo 3. AVG
echo 4. Bitdefender Antivirus
echo 5. Kaspersky Security Cloud
echo 6. Panda   
echo 7. VOLTAR PARA MENU ANTERIOR
echo 8. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    echo Abrindo o site Oficial......
    start https://www.avira.com/pt-br/downloads
    pause
    goto :submenu22_02
    )
if "%escolha%"=="2" (
    echo Abrindo o site Oficial......
    start https://www.avast.com/pt-br/free-antivirus-download#pc
    pause
    goto :submenu22_02
    )
if "%escolha%"=="3" (
    echo Abrindo o site Oficial......
    start https://www.avg.com/pt-br/free-antivirus-download#pc
    pause
    goto :submenu22_02
    )
if "%escolha%"=="4" (
    echo Abrindo o site Oficial......
    start https://www.bitdefender.com.br/solutions/free.html
    pause
    goto :submenu22_02
    )
if "%escolha%"=="5" (
    echo Abrindo o site Oficial......
    start https://www.kaspersky.com.br/downloads/free-antivirus
    pause
    goto :submenu22_02
    )
if "%escolha%"=="6" (
    echo Abrindo o site Oficial......
    start https://www.pandasecurity.com/pt/homeusers/free-antivirus/
    pause
    goto :submenu22_02
    )
if "%escolha%"=="7" (
    @echo off
    call submenu22.bat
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
goto :submenu22_02