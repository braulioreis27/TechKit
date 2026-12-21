@echo off
:comandos_avancados Menu de Categorias
cls
@echo off
chcp 65001 > nul
echo =========================================
echo  ESCOLHA UMA OPÇÃO DE COMANDOS AVANÇADOS!
echo =========================================
echo.
echo 1. Verificar quais softwares atualizar
echo 2. Atualizar todos os softwares disponível
echo 3. VOLTAR PARA MENU PRINCIPAL
echo 0. Sair
echo.

set /p escolha=Digite o numero da categoria desejada: 

if "%escolha%"=="1" (
    @echo off
    winget upgrade
    pause
    goto :comandos_avancados
)
if "%escolha%"=="2" (
    @echo off
    winget upgrade --all
    pause
    goto :comandos_avancados
)
if "%escolha%"=="3" (
    @echo off
    cd .. 
    cd .\Index
    call tela_principal.bat
)
if "%escolha%"=="0" (
    exit
)

echo Escolha inválida. Tente novamente.
pause
goto :comandos_avancados