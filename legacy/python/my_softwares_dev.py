import os
import webbrowser
import sys

def clear_screen():
    os.system('cls' if os.name == 'nt' else 'clear')

def submenu_boas_vindas(): # MENU DE BOAS VINDAS!
    print("SEJA BEM-VINDO! ")
    print()
    input("Pressione Enter para continuar...")

def submenu_principal(): # MENU PRINCIPAL
    while  True:
        submenu_boas_vindas()
        clear_screen()
        print("=== MENU PRINCIPAL ===")
        print()
        print("1. Softwares")
        print("2. Sistemas Personalizados")
        print("3. Atualizações de Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Tela Categorias de Softwares")
            submenu_softwares()
        if escolha == "2":
            print("Abrindo Tela Categorias Perfis Avançados")
            submenu_perfil_avancados()
        if escolha == "3":
            print("Abrindo Tela Categorias de Comandos Avançados")
            submenu_comandos_avancados()
               
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida! Tente novamente.") # MENU PRINCIPAL TERMINA AQUI

def submenu_softwares(): # MENU SOFTWARES 
    while True:
        clear_screen()
        print("=== ESCOLHA CATEGORIA DE SOFTWARES ===")
        print()
        print("1.  Acesso Remoto                            2.  Ativadores Windows e Office")
        print("3.  Compactadores                            4.  Conversores de Vídeos")
        print("5.  Criação de Discos Virtuais               6.  Desfragmentadores de Discos")
        print("7.  Diagnósticos de Hardwares e CPUs         8.  Ferramentas de Android, IOS")
        print("9.  Ferramentas de Bancos de Dados           10. Ferramentas de Codecs e Java")
        print("11. Ferramentas de Comunicação               12. Ferramentas de Criação Sistemas Bootáveis")
        print("13. Ferramentas de Desenvolvimento           14. Ferramentas de Desinstalação de Softwares ")
        print("15. Ferramentas de Downloads                 16. Ferramentas de Drivers")
        print("17. Ferramentas de Editores Gráficos         18. Ferramentas de FTP")
        print("19. Ferramentas de Gravações de Discos       20. Ferramentas de HDS")
        print("21. Ferramentas de Leitores de PDFs          22. Ferramentas de Navegadores")
        print("23. Ferramentas de Otimizações do Windows    24. Ferramentas de Players")
        print("25. Ferramentas de Redes                     26. Ferramentas de Seguranças")
        print("27. Ferramentas de Suites                    28. Ferramentas de Suporte TI")
        print("29. Ferramentas de Virtualizações OS         30. Sistemas Operacionais")
        print("0. Sair                                      31. Voltar para Menu Principal")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            submenu1()
        elif escolha == "2":
            submenu2()
        elif escolha == "3":
            submenu3()
        elif escolha == "4":
            submenu4()
        elif escolha == "5":
            submenu5()
        elif escolha == "6":
            submenu6()
        elif escolha == "7":
            submenu7()
        elif escolha == "8":
            submenu8()
        elif escolha == "9":
            submenu9()
        elif escolha == "10":
            submenu10()
        elif escolha == "11":
            submenu11()
        elif escolha == "12":
            submenu12()
        elif escolha == "13":
            submenu13()
        elif escolha == "14":
            submenu14()
        elif escolha == "15":
            submenu15()
        elif escolha == "16":
            submenu16()
        elif escolha == "17":
            submenu17()
        elif escolha == "18":
            submenu18()
        elif escolha == "19":
            submenu19()
        elif escolha == "20":
            submenu20()
        elif escolha == "21":
            submenu21()
        elif escolha == "22":
            submenu22()
        elif escolha == "23":
            submenu23()
        elif escolha == "24":
            submenu24()
        elif escolha == "25":
            submenu25()
        elif escolha == "26":
            submenu26()
        elif escolha == "27":
            submenu27()
        elif escolha == "28":
            submenu28()
        elif escolha == "29":
            submenu29()
        elif escolha == "30":
            submenu30()
        elif escolha == "31":
            print("Voltando para Menu Principal")
            submenu_principal()
        elif escolha == "0":
            print("Saindo do programa. Até Mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") # TERMINA O MEUN SOFTWARES

def submenu_perfil_avancados(): # COMEÇA O MENU PERFIS AVANÇADOS
    while True:
        clear_screen()
        print("=== ESCOLHA UMA CATEGORIA ===")
        print()
        print("1. Sistemas Essencias - Clientes")
        print("2. Sistemas Personalizados - Perfil BR")
        print("3. Sistemas Servidores - Clientes")
        print("4. Voltar para o Menu Principal")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Sistemas Essencias - Clientes... ")
            os.system("winget install --id=Spotify.Spotify -e && winget install --id=Google.Chrome -e && winget install --id=AnyDeskSoftwareGmbH.AnyDesk -e ")
            os.system("winget install --id=TeamViewer.TeamViewer -e  && winget install --id=VideoLAN.VLC -e  && winget install --id=RARLab.WinRAR -e ")
            os.system("winget install --id=Foxit.FoxitReader -e  && winget install --id=GIMP.GIMP -e")
            os.system("winget install --id=Oracle.JavaRuntimeEnvironment -e  && winget install --id=7zip.7zip -e  && winget install --id=CodecGuide.K-LiteCodecPack.Full -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Sistemas Personalizados - Perfil BR... ")
            os.system("winget install --id=Google.Chrome -e  && winget install --id=Twilio.Authy -e  && winget install --id=Bitwarden.Bitwarden -e")
            os.system("winget install --id=SoftDeluxe.FreeDownloadManager -e  && winget install --id=Microsoft.VisualStudioCode -e  && winget install --id=Spotify.Spotify -e ")
            os.system("winget install --id=ONLYOFFICE.DesktopEditors -e  && winget install --id=Notepad++.Notepad++ -e  && winget install --id=AnyDeskSoftwareGmbH.AnyDesk -e ")
            os.system("winget install --id=TeamViewer.TeamViewer -e  && winget install --id=VideoLAN.VLC -e  && winget install --id=RARLab.WinRAR -e ")
            os.system("winget install --id=Foxit.FoxitReader -e  && winget install --id=GIMP.GIMP -e  && winget install --id=Oracle.VirtualBox -e")
            os.system("winget install --id=Oracle.JavaRuntimeEnvironment -e  && winget install --id=7zip.7zip -e  && winget install --id=CodecGuide.K-LiteCodecPack.Full -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando Sistemas Servidores - Clientes... ")
            os.system("winget install --id=Spotify.Spotify -e && winget install --id=Google.Chrome -e && winget install --id=AnyDeskSoftwareGmbH.AnyDesk -e ")
            os.system("winget install --id=TeamViewer.TeamViewer -e  && winget install --id=VideoLAN.VLC -e  && winget install --id=RARLab.WinRAR -e ")
            os.system("winget install --id=Foxit.FoxitReader -e  && winget install --id=GIMP.GIMP -e")
            os.system("winget install --id=Oracle.JavaRuntimeEnvironment -e  && winget install --id=7zip.7zip -e  && winget install --id=CodecGuide.K-LiteCodecPack.Full -e")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Principal")
            submenu_principal()     
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") # TERMINA O MENU PERFIL AVANÇADOS

def submenu_comandos_avancados(): # COMEÇA O MENU COMANDOS AVANÇADOS
    while True:
        clear_screen()
        print("=== ESCOLHA UMA CATEGORIA ===")
        print()
        print("1. Verificar Atualizações de Softwares Disponíveis")
        print("2. Atualizar Softwares Disponíveis")
        print("3. Voltar para o Menu Principal")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Verificação Atualizações de Softwares Disponíveis... ")
            os.system("winget upgrade")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Atualizando Softwares Disponíveis... ")
            os.system("winget upgrade --all")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Principal")
            submenu_principal()   
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") # TERMINA MENU COMANDO AVANÇADOS

#### CATEGORIAS DE MENU SOFTWARES #####
def submenu1(): #
    while True:
        clear_screen()
        print("=== ACESSO REMOTO === ")
        print()
        print("1. AnyDesk")
        print("2. RustDesk")
        print("3. TeamViewer")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando AnyDesk... ")
            os.system("winget install --id=AnyDeskSoftwareGmbH.AnyDesk -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando RustDesk... ")
            os.system("winget install --id=RustDesk.RustDesk -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando TeamViewer... ")
            os.system("winget install --id=TeamViewer.TeamViewer -e")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") # /Terminou o menu acesso 
            
def submenu2(): # Começa o Menu Ativadores de Windows e Offices
    while True:
        clear_screen()
        print("=== Ativadores Windows e Offices ===")
        print()
        print("1. Atividadores Windows e Offices")
        print("2. Projeto Ativador Microsoft Activation Scripts")
        print("3. Site de Ativador - Terceiros - Massgrave")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o Site Terabox... ")
            webbrowser.open("https://terabox.com/s/1Zp4cWHfcoew8q0FxtcT3Ww")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo site Oficial")
            webbrowser.open("https://github.com/massgravel/Microsoft-Activation-Scripts")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo Site...")
            webbrowser.open("https://massgrave.dev/")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")
def submenu3(): # Começa o Menu Compactadores 
    while True:
        clear_screen()
        print("=== Ferramentas de Compactadores ===")
        print()
        print("1. Winrar")
        print("2. 7-Zip")
        print("3. Ativador e Extras Winrar")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Winrar...")
            os.system("winget install --id=RARLab.WinRAR -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando 7-Zip...")
            os.system("winget install --id=7zip.7zip -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo site Oficial")
            webbrowser.open("https://terabox.com/s/1nOVBIAGHIQjXnm3IDqXJHA")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")

def submenu4(): # Começa o Menu Conversores de Vídeos
    while True:
        clear_screen()
        print("=== Conversores de Vídeos ===")
        print()
        print("1. Format Factory")
        print("2. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o Site Oficial...")
            webbrowser.open("http://www.pcfreetime.com/formatfactory/index.php?language=pt")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")            

def submenu5(): # Começa o Menu Crição de Discos Virtuais
    while True:
        clear_screen()
        print("=== Criação de Discos Virtuais ===")
        print()
        print("1. Álcool 120%")
        print("2. Daemon Tools Lite")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando o Site Terabox...")
            webbrowser.open("https://terabox.com/s/10VyTQ2mn2vF31hLI4DaLhA")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando o Site Terabox...")
            webbrowser.open("https://terabox.com/s/10VyTQ2mn2vF31hLI4DaLhA")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")

def submenu6(): # Começa o Menu Defragmentadores de Discos
    while True:
        clear_screen()
        print("=== Desfragmentadores de Discos ===")
        print()
        print("1. Auslogics Disk Defrag")
        print("2. Defraggler")
        print("3. Disk SpeedUp")
        print("4. Hard Disk Sentinel")
        print("5. SSD Fresh Plus 2023")
        print("6. Raxco PerfectDisk Professional Business")
        print("7. SSD Booster .NET")
        print("8. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Auslogics Disk Defrag...")
            os.system("winget install --id=Auslogics.DiskDefrag -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Defraggler...")
            os.system("winget install --id=Piriform.Defraggler -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Oficial do Disk SpeedUp...")
            webbrowser.open("https://www.glarysoft.com/disk-speedup/")
            input("Pressione Enter para continuar...")
        elif escolha == "4" or escolha == "5" or escolha == "6" or escolha == "7":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://terabox.com/s/1WioYEdA_1YXsH_NF2GKqvw")
            input("Pressione Enter para continuar...")    
        elif escolha == "8":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")
            
def submenu7(): # Começa o Menu Diagnósticos de Hardware e CPUs
    while True:
        clear_screen()
        print("=== Diagnósticos de Hardware e CPUs ===")
        print()
        print("1. AIDA64 Extreme")
        print("2. CPU-Z")
        print("3. CrystalDiskInfo")
        print("4. CrystalDiskMark")
        print("5. Geekbench")
        print("6. HWiNFO")
        print("7. Speccy")
        print("8. ThrottleStop")
        print("9. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando AIDA64 Extreme...")
            os.system("winget install --id=FinalWire.AIDA64.Extreme -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando CPU-Z...")
            os.system("winget install --id=CPUID.CPU-Z -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando CrystalDiskInfo...")
            os.system("winget install --id=CrystalDewWorld.CrystalDiskInfo -e")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Instalando CrystalDiskMark...")
            os.system("winget install --id=CrystalDewWorld.CrystalDiskMark -e")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Instalando Geekbench...")
            os.system("winget install --id=PrimateLabs.Geekbench.5 -e")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Instalando HWiNFO...")
            os.system("winget install --id=REALiX.HWiNFO -e")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Instalando Speccy...")
            os.system("winget install --id=Piriform.Speccy -e")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Abrindo o site oficial do ThrottleStop...")
            webbrowser.open("https://www.techpowerup.com/download/techpowerup-throttlestop/")
            input("Pressione Enter para continuar...")
        elif escolha == "9":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")

def submenu8(): # Começa o Menu Ferramentas de Android, IOS
    while True:
        clear_screen()
        print("=== Ferramentas de Android, IOS ===")
        print()
        print("1. ADBAppControl")
        print("2. Platform Tools")
        print("3. Scrypy")
        print("4. iTunes")
        print("5. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://adbappcontrol.com/en")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://developer.android.com/tools/releases/platform-tools")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://www.apple.com/itunes/")
            input("Pressione Enter para continuar...")    
        elif escolha == "4":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://github.com/Genymobile/scrcpy ")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")
def submenu9(): # Começa o Menu Ferramentas de Banco de Dados
    while True:
        clear_screen()
        print("=== Ferramentas de Banco de Dados ===")
        print()
        print("1. Firebird")
        print("2. MySQL")
        print("3. PostgreSQL")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Firebird...")
            os.system("winget install --id=FirebirdProject.Firebird.4 -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando MySQL...")
            os.system("winget install --id=Oracle.MySQL -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando PostgreSQL...")
            os.system("winget install --id=PostgreSQL.PostgreSQL -e")
            input("Pressione Enter para continuar...")   
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")      
def submenu10(): # Começa o Menu Ferramentas de Codecs e Java
    while True:
        clear_screen()
        print("=== Ferramentas de Codecs e Java ===")
        print()
        print("1. Visual C++")
        print("2. Dotnet")
        print("3. K-Lite Codec Pack Full")
        print("4. Java Run Time Environment")
        print("5. Visual C++ Redistributble Runtimes All-in-One")
        print("6. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Visual C++...")
            os.system("winget install --id=Microsoft.VCRedist.2015+.x64 -e && winget install --id=Microsoft.VCRedist.2015+.x86 -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Dotnet...")
            os.system("winget install --id=Microsoft.dotnet -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando K-Lite Codec Pack Full...")
            os.system("winget install --id=CodecGuide.K-LiteCodecPack.Full -e")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Instalando Java...")
            os.system("winget install --id=Oracle.JavaRuntimeEnvironment -e")
            input("Pressione Enter para continuar...")  
        elif escolha == "5":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://www.techpowerup.com/download/visual-c-redistributable-runtime-package-all-in-one/ ")
            input("Pressione Enter para continuar...")    
        elif escolha == "6":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
    
def submenu11(): # Começa o Menu Ferramentas de Comunicação
    while True:
        clear_screen()
        print("=== Ferramentas de Comunicação ===")
        print()
        print("1. Skype")
        print("2. Telegram")
        print("3. WhatsApp")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Skype...")
            os.system("winget install --id=Microsoft.Skype -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Telegram...")
            os.system("winget install --id=Telegram.TelegramDesktop -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando WhatsApp...")
            os.system("winget install --id=WhatsApp.WhatsApp -e")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
            
def submenu12(): # Começa o Menu Ferramentas de Criação de Sistemas Bootável
    while True:
        clear_screen()
        print("=== Ferramentas de Criação de Sistemas Bootável ===")
        print()
        print("1. Balena Etcher")
        print("2. Rufus")
        print("3. Ventoy")
        print("4. WinToUSB")
        print("5. Yumi")
        print("6. UNetbootin")
        print("7. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site oficial...")
            webbrowser.open("https://etcher.balena.io/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site oficial...")
            webbrowser.open("https://rufus.ie/pt_BR/")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site oficial...")
            webbrowser.open("https://www.ventoy.net/en/download.html")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o site oficial...")
            webbrowser.open("https://www.easyuefi.com/wintousb/")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o site oficial...")
            webbrowser.open("https://www.pendrivelinux.com/yumi-multiboot-usb-creator/")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site oficial...")
            webbrowser.open("https://unetbootin.github.io/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu13(): # Começa o Menu Ferramentas de Desenvolvimento"
    while True:
        clear_screen()
        print("=== Ferramentas de Desenvolvimento ===")
        print()
        print("1. Android Studio")
        print("2. Argo UML")
        print("3. Bootstrap Studio")
        print("4. Dev C++")
        print("5. Git CMD")
        print("6. GitHub Desktop")
        print("7. Lazarus")
        print("8. Netbeans")
        print("9. Notepad++")
        print("10. Sublime Text")
        print("11. Visual Studio Code")
        print("12. Wamp Server")
        print("13. Xampp")
        print("14. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Android Studio...")
            os.system("winget install --id=Google.AndroidStudio  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site oficial do Argo UML...")
            webbrowser.open("https://argouml-tigris-org.github.io/tigris/argouml/")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Terabox...")
            webbrowser.open("https://terabox.com/s/1_ynC0xqKB0OKeGUEM-B1Kw")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Instalando Dev C++...")
            os.system("winget install --id=Orwell.Dev-C++  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Instalando Git...")
            os.system("winget install --id=Git.Git  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site oficial do GitHub Desktop...")
            webbrowser.open("https://desktop.github.com/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Instalando Lazarus...")
            os.system("winget install --id=Lazarus.Lazarus  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Abrindo o site oficial do Netbeans...")
            webbrowser.open("https://netbeans.apache.org/download/")
            input("Pressione Enter para continuar...")
        elif escolha == "9":
            print("Instalando Notepad++...")
            os.system("winget install --id=Notepad++.Notepad++  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "10":
            print("Instalando Sublime Text...")
            os.system("winget install --id=SublimeHQ.SublimeText.4  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "11":
            print("Instalando Visual Studio Code...")
            os.system("winget install --id=Microsoft.VisualStudioCode  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "12":
            print("Abrindo o site do Wamp Server no SourceForge...")
            os.system("start https://sourceforge.net/projects/wampserver/")
            input("Pressione Enter para continuar...")
        elif escolha == "13":
            print("Instalando Xampp...")
            os.system("winget install --id=ApacheFriends.Xampp.8.2  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "14":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu14(): # Começa o Menu Ferramentas de Desinstalação de Softwares
    while True:
        clear_screen()
        print("=== Ferramentas de Desinstalação de Softwares  ===")
        print()
        print("1. Geek Uninstaller")
        print("2. Revo Uninstaller")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Geek Uninstaller...")
            os.system("winget install --id=GeekUninstaller.GeekUninstaller  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Revo Uninstaller...")
            os.system("winget install --id=RevoUninstaller.RevoUninstaller  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu15(): # Começa o Menu Ferramentas de Downloads
    while True:
        clear_screen()
        print("=== Ferramentas de Downloads  ===")
        print()
        print("1. Free Download Manager")
        print("2. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Free Download Manager...")
            os.system("winget install --id=SoftDeluxe.FreeDownloadManager  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu16(): # Começa o Menu Ferramentas de Drivers
    while True:
        clear_screen()
        print("=== Ferramentas de Drivers  ===")
        print()
        print("1. Ferramentas de Remoção de Drivers")
        print("2. Ferramentas de Atualização de Drivers")
        print("3. Ferramentas de Backup de Drivers")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
          submenu16_01()
        elif escolha == "2":
          submenu16_02()
        elif escolha == "3":
          submenu16_03()
        elif escolha == "4":
          print("Voltando para Menu Softwares")
          submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu16_01(): # Começa o Menu Ferramentas de Remoção de Drivers
    while True:
        clear_screen()
        print("=== Ferramentas de Remoção de Drivers  ===")
        print()
        print("1. Display Driver Uninstaller (DDU)")
        print("2. Driver Store Explorer")
        print("3. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://www.wagnardsoft.com/display-driver-uninstaller-ddu-?ref=winstall")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://github.com/lostindark/DriverStoreExplorer")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Anterior")
            submenu16()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
            
def submenu16_02(): # Começa o Menu Ferramentas de Atualização de Drivers
    while True:
        clear_screen()
        print("=== Ferramentas de Atualização de Drivers  ===")
        print()
        print("1. 3DP_Net")
        print("2. DriverPack Offline Full, Network, Online")
        print("3. Drivers Cloud")
        print("4. SDI Full, Lite")
        print("5. Suporte Drivers AMD")
        print("6. Suporte Drivers ASUS - M515D")
        print("7. Suporte BIOS Master")
        print("8. Driver Logi Options+")
        print("9. Outros Drivers")
        print("10. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://www.3dpchip.com/3dpchip/3dp/net_down_pt_br.phpstall")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://driverpack.io/pt-br/foradmin")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Terabox...")
            webbrowser.open("https://www.driverscloud.com/pt/my-drivers")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o site oficial...")
            webbrowser.open("https://sdi-tool.org/download/")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o site oficial...")
            webbrowser.open("https://x.gd/JV5Gr")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site oficial...")
            webbrowser.open("https://x.gd/P44VL")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Abrindo o site oficial...")
            webbrowser.open("https://bios-pw.org/")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Abrindo o site Terabox...")
            webbrowser.open("https://support.logi.com/hc/pt-br/articles/1500005516462-Logi-Options-Release-Notes")
            input("Pressione Enter para continuar...")
        elif escolha == "9":
            print("Abrindo o site Terabox...")
            webbrowser.open("https://terabox.com/s/1oum7fPoXyTnlp8kLl-jjtg")
            input("Pressione Enter para continuar...")
        elif escolha == "10":
            print("Voltando para Menu Anterior")
            submenu16()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu16_03(): # Começa o Menu Ferramentas de Backup de Drivers
    while True:
        clear_screen()
        print("=== Ferramentas de Backup de Drivers ===")
        print()
        print("1. DriverBackup!")
        print("2. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando o Site Oficial...")
            webbrowser.open("https://sourceforge.net/projects/drvback/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Voltando para Menu Anterior")
            submenu16()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu17(): # Começa o Menu Ferramentas de Editores Gráficos 
    while True:
        clear_screen()
        print("=== Ferramentas de Editores Gráficos  ===")
        print()
        print("1. Gimp")
        print("2. Paint.Net")
        print("3. Ferramentas ADOBE")
        print("4. Ferramentas CORELCAD, CORELDRAW")
        print("5. Ferramentas GOOGLE SKETCHUP")
        print("6. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Gimp...")
            os.system("winget install --id=GIMP.GIMP -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Paint.Net...")
            os.system("winget install --id=dotPDNLLC.paintdotnet -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo Site Terabox..")
            webbrowser.open("https://terabox.com/s/1O_woa0ZQmgN35rkxOB0erg")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/1UjwOxVjldZuKfHdic0T97g")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/18n882z33CkansL7JUSDUeQ")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu18(): # Começa o Menu Ferramentas de FTP
    while True:
        clear_screen()
        print("=== Ferramentas de FTP  ===")
        print()
        print("1. FileZilla")
        print("2. PuTTY")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site oficial...")
            webbrowser.open("https://filezilla-project.org/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando PuTTY...")
            os.system("winget install --id=PuTTY.PuTTY -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu19(): # Começa o Menu Ferramentas de Gravações de Discos
    while True:
        clear_screen()
        print("=== Ferramentas de Gravações de Discos  ===")
        print()
        print("1. DVD Shrink")
        print("2. Nero Burning ROM")
        print("3. Nero Platinum 2019")
        print("4. Nero Burning ROM 2020")
        print("5. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        elif escolha in ("1", "2", "3", "4"):
            print("Abrindo o site Terabox...")
            webbrowser.open("https://terabox.com/s/1mnawpQNZz6KHdF4PzrhcGw")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        else:
            print("Opção inválida. Tente novamente.") 

def submenu20(): # Começa o Menu Ferramentas de HDS
    while True:
        clear_screen()
        print("=== Ferramentas de HDS ===")
        print()
        print("1. Ferramentas de Particionar HDs")
        print("2. Ferramentas de Recuperação de Arquivos")
        print("3. Ferramentas de Resetar Senha do Windows")
        print("4. Ferramentas para Clonagem, Backups de HDs")
        print("5. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/1idoZOiqKgqLzFcLW-LY-EQ")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/147QDV_3piyfFUfyLsFgR-g")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/1FSkkjym_iB-1sjpEjlM4ng")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/1FF37H7fdFL2CLnQ8QU0P8w")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu21(): # Começa o Menu Ferramentas de Leitores de PDFs
    while True:
        clear_screen()
        print("=== Ferramentas de Leitores de PDFs ===")
        print()
        print("1. Adobe Acrobat Reader DC")
        print("2. Foxit PDF Reader")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Adobe Acrobat Reader DC...")
            os.system("winget install --id=Adobe.Acrobat.Reader.64-bit -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Foxit PDF Reader...")
            os.system("winget install --id=Foxit.FoxitReader -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 
def submenu22(): # Começa o Menu Ferramentas de Navegadores
    while True:
        clear_screen()
        print("=== Ferramentas de Navegadores ===")
        print()
        print("1. Brave")
        print("2. Google Chrome")
        print("3. Opera")
        print("4. Tor Browser")
        print("5. Vivaldi")
        print("6. Microsoft Edge")
        print("7. Mozilla Firefox")
        print("8. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Brave...")
            os.system("winget install --id=Brave.Brave  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Google Chrome...")
            os.system("winget install --id=Google.Chrome  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Instalando Opera...")
            os.system("winget install --id=Opera.Opera  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Instalando Tor Browser...")
            os.system("winget install --id=TorProject.TorBrowser  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Instalando Vivaldi...")
            os.system("winget install --id=VivaldiTechnologies.Vivaldi  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Instalando Microsoft Edge...")
            os.system("winget install --id=Microsoft.Edge  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Instalando Mozilla Firefox...")
            os.system("winget install --id=Mozilla.Firefox  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")      

def submenu23(): # Começa o Menu Ferramentas de Otimizações do Windows
    while True:
        clear_screen()
        print("=== Ferramentas de Otimizações do Windows ===")
        print()
        print("1. Ferramentas de Melhorias e Performance")
        print("2. Limpadores e Otimizadores")
        print("3. Ferramentas Microsoft")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Ferramentas de Melhorias e Performance...")
            submenu23_01()
        elif escolha == "2":
            print("Abrindo Limpadores e Otimizadores..")
            submenu23_02()
        elif escolha == "3":
            print("Abrindo Ferramentas Microsoft...")
            submenu23_03()
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()           
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")  
def submenu23_01(): # Começa o Menu Ferramentas de Melhorias e Performance
    while True:
        clear_screen()
        print("=== Ferramentas de Melhorias e Performance ===")
        print()
        print("1. AskAdmin                           10. Rectify")
        print("2. Ativar GPEDIT                      11. RunAsTool")
        print("3. Defender Control                   12. Safe Mode Launcher")
        print("4. Easy Context Menu                  13. Switch Power Scheme")
        print("5. Fix Print Spooler                  14. Temp Cleaner")
        print("6. Hibernate Enable or Disable        15. Windows Update Blocker")
        print("7. Ntfs Drive Protection              16. Reduce Memory")
        print("8. PowerToys                          17. Firemin")
        print("9. PyDebloatX                         18. Win Memory Cleaner")
        print("19. Defeder Remover                   20. Win11Debloat")
        print("21. Winutil                           22. Cleanmgr Plus")
        print("0. Sair                               23. Voltar para Menu Anterior")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/7941/askadmin-v2-0/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo Site Terabox")
            webbrowser.open("https://terabox.com/s/1NsLcvw5xUVkDVAMa8oOiTA")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/9480/defender-control-v2-1/")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/7615/easy-context-menu-v1-6/")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/9199/fix-print-spooler-v1-3/")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/9502/hibernate-enable-or-disable-v1-3/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/8117/ntfs-drive-protection-v1-5/")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://learn.microsoft.com/pt-br/windows/powertoys/")
            input("Pressione Enter para continuar...")
        elif escolha == "9":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/Teraskull/PyDebloatX")
            input("Pressione Enter para continuar...")
        elif escolha == "10":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/Rectify11/Installer")
            input("Pressione Enter para continuar...")
        elif escolha == "11":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/8727/runastool-v1-5/")
            input("Pressione Enter para continuar...")
        elif escolha == "12":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/12964/safe-mode-launcher-v1-1/")
            input("Pressione Enter para continuar...")
        elif escolha == "13":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/12818/switch-power-scheme-v1-3/")
            input("Pressione Enter para continuar...")
        elif escolha == "14":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/9190/temp-cleaner-v1-3/")
            input("Pressione Enter para continuar...")
        elif escolha == "15":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/9470/windows-update-blocker-v1-8/")
            input("Pressione Enter para continuar...")
        elif escolha == "16":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.sordum.org/9197/reduce-memory-v1-6/")
            input("Pressione Enter para continuar...")
        elif escolha == "17":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.rizonesoft.com/downloads/firemin/")
            input("Pressione Enter para continuar...")
        elif escolha == "18":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/IgorMundstein/WinMemoryCleaner")
            input("Pressione Enter para continuar...")
        elif escolha == "19":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/ionuttbara/windows-defender-remover")
            input("Pressione Enter para continuar...")
        elif escolha == "20":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/Raphire/Win11Debloat?tab=readme-ov-file#apps-that-are-removed")
            input("Pressione Enter para continuar...")
        elif escolha == "21":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/ChrisTitusTech/winutil")
            input("Pressione Enter para continuar...")
        elif escolha == "22":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://github.com/builtbybel/CleanmgrPlus")
            input("Pressione Enter para continuar...")
        elif escolha == "23":
            print("Voltando para Menu Anterior")
            submenu23()   
        elif escolha =="0":
            print("Saindo do programa. Até mais!")
            sys.exit()        
        else:
            print("Opção inválida. Tente novamente.") 

def submenu23_02(): # Começa o Menu Limpadores e Otimizadores
    while True:
        clear_screen()
        print("=== Limpadores e Otimizadores ===")
        print()
        print("1. CCleaner")
        print("2. Optimizer")
        print("3. Dism++")
        print("4. Glary Utilities")
        print("5. Windows Sysinternals")
        print("6. Scripts Cleaner BABOO")
        print("7. Outros Otimizadores")
        print("8. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando CCleaner...")
            os.system("winget install --id=Piriform.CCleaner  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo Site Oficial")
            webbrowser.open("https://github.com/hellzerg/optimizer/releases")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo Site Oficial")
            webbrowser.open("https://github.com/Chuyu-Team/Dism-Multi-language")
            input("Pressione Enter para continuar...")    
        elif escolha == "4":
            print("Instalando Glary Utilities...")
            os.system("winget install --id=Glarysoft.GlaryUtilities  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://learn.microsoft.com/pt-br/sysinternals/downloads/")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o Site Oficial...")
            webbrowser.open("https://www.baboo.com.br/windows-10/conteudo-essencial-windows/script-que-substitui-o-ccleaner/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/1h-IW2qmmktgoNLLN7tb_rQ")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Voltando para Menu Anterior")
            submenu23()
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()     
        else:
            print("Opção inválida. Tente novamente.") 

def submenu23_03(): # Começa o Menu Ferramentas Microsoft
    while True:
        clear_screen()
        print("=== Ferramentas Microsoft ===")
        print()
        print("1. WingetUI")
        print("2. Classic Paint")
        print("3. Classic Sticky Notes")
        print("4. Calculadora Antiga para Win11 e Win10")
        print("5. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Site Oficial")
            webbrowser.open("https://github.com/marticliment/WingetUI")
            input("Pressione Enter para continuar...")
        elif escolha == "2" or escolha == "3" or escolha == "4":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://win7games.com/#mspaint")
            input("Pressione Enter para continuar...") 
        elif escolha == "5":
            print("Voltando para Menu Anterior")
            submenu23()   
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()        
        else:
            print("Opção inválida. Tente novamente.") 

def submenu24(): # Começa o Menu Ferramentas de Players
    while True:
        clear_screen()
        print("=== Ferramentas de Players ===")
        print()
        print("1. AIMP")
        print("2. Audacity")
        print("3. Spotify ")
        print("4. VLC Media Player")
        print("5. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando AIMP...")
            os.system("winget install --id=AIMP.AIMP  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando Audacity...")
            os.system("winget install --id=Audacity.Audacity  -e")
            input("Pressione Enter para continuar...") 
        elif escolha == "3":
            print("Instalando Spotify...")
            os.system("winget install --id=Spotify.Spotify  -e") 
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Instalando VLC Media Player...")
            os.system("winget install --id=VideoLAN.VLC  -e")  
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Voltando para Menu Softwares")
            submenu_softwares()    
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu25(): # Começa o Menu Ferramentas de Redes
    while True:
        clear_screen()
        print("=== Ferramentas de Redes ===")
        print()
        print("1. Ferramentas de DNS")
        print("2. Ferramentas de IP SCANNER")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Ferramentas de DNS...")
            submenu25_01()
        elif escolha == "2":
            print("Abrindo Ferramentas de IP SCANNER...")
            submenu25_02()
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares() 
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()           
        else:
            print("Opção inválida. Tente novamente.") 
def submenu25_01(): # Começa o Menu Ferramentas de DNS
    while True:
        clear_screen()
        print("=== Ferramentas de DNS ===")
        print()
        print("1. DNS Jumper")
        print("2. DNS Lock")
        print("3. DNS Benchmark")
        print("4. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site Oficial do DNS Jumper...")
            webbrowser.open("https://www.sordum.org/7952/dns-jumper-v2-2/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site Oficial do DNS Lock...")
            webbrowser.open("https://www.sordum.org/9432/dns-lock-v1-5/")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site do DNS Benchmark...")
            webbrowser.open("https://www.grc.com/dns/benchmark.htm")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Anterior")
            submenu25()    
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()           
        else:
            print("Opção inválida. Tente novamente.") 

def submenu25_02(): # Começa o Menu Ferramentas de IP SCANNER
    while True:
        clear_screen()
        print("=== Ferramentas de IP SCANNER ===")
        print()
        print("1. Advanced IP Scanner")
        print("2. Angry IP Scanner")
        print("3. WireShark")
        print("4. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site oficial do Advanced IP Scanner...")
            webbrowser.open("https://www.advanced-ip-scanner.com/br/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site oficial do Angry IP Scanner...")
            webbrowser.open("https://angryip.org/download/#windows")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site oficial do WireShark...")
            webbrowser.open("https://www.wireshark.org/download.html")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Anterior")
            submenu25()        
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()        
        else:
            print("Opção inválida. Tente novamente.") 

def submenu26(): # Começa o Menu Ferramentas de Segurança
    while True:
        clear_screen()
        print("=== Ferramentas de Segurança ===")
        print()
        print("1. Ferramentas de Anti-Spywares e Adwares")
        print("2. Ferramentas de Antí-Virus")
        print("3. Ferramentas de Autenticações")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Ferramentas de Anti-Spywares e Adwares...")
            submenu26_01()
        elif escolha == "2":
            print("Abrindo Ferramentas de Antí-Virus...")
            submenu26_02()
        elif escolha == "3":
            print("Abrindo Ferramentas de Autenticações...")
            submenu26_03()    
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares() 
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu26_01(): # Começa o Menu Ferramentas de Anti-Spywares e Adwares
    while True:
        clear_screen()
        print("=== Ferramentas de Anti-Spywares e Adwares ===")
        print()
        print("1. AdwCleaner")
        print("2. Kaspersky Virus Remover Tool")
        print("3. Malwarebytes")
        print("4. McAfee Labs Stinger")
        print("5. SUPERAntiSpyware")
        print("6. Loaris Trojan Remover")
        print("7. Spybot - Search & Destroy")
        print("8. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://br.malwarebytes.com/adwcleaner/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.kaspersky.com.br/downloads/free-virus-removal-tool")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://br.malwarebytes.com/mwb-download/")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.mcafee.com/en-us/consumer-corporate/mcafee-labs/free-tools/stinger.html")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.superantispyware.com/")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://loaris.app/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.safer-networking.org/products/spybot-free-edition/")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Voltando para Menu Anterior")
            submenu26()     
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()           
        else:
            print("Opção inválida. Tente novamente.") 

def submenu26_02(): # Começa o Menu Ferramentas de Antivírus
    while True:
        clear_screen()
        print("=== Ferramentas de Antivírus ===")
        print()
        print("1. Avira")
        print("2. Avast")
        print("3. AVG")
        print("4. Bitdefender Antivirus")
        print("5. Kaspersky Security Cloud")
        print("6. Panda")
        print("7. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.avira.com/pt-br/downloads")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.avast.com/pt-br/free-antivirus-download#pc")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.avg.com/pt-br/free-antivirus-download#pc")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.bitdefender.com.br/solutions/free.html")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.kaspersky.com.br/downloads/free-antivirus")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.pandasecurity.com/pt/homeusers/free-antivirus/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Voltando para Menu Anterior")
            submenu26()   
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu26_03(): # Começa o Menu Ferramentas de Autenticações
    while True:
        clear_screen()
        print("=== Ferramentas de Autenticações ===")
        print()
        print("1. Bitwarden Desktop")
        print("2. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando Bitwarden Desktop..")
            os.system("winget install --id=Bitwarden.Bitwarden -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Voltando para Menu Anterior")
            submenu26()      
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu27(): # Começa o Menu Ferramentas de Suites
    while True:
        clear_screen()
        print("=== Ferramentas de Suites ===")
        print()
        print("1. Microsoft Offices 2007-2021")
        print("2. OpenSource Offices")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/12DD78Dc60B89TUiLUQsOWA")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            submenu27_01()
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares()    
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()            
        else:
            print("Opção inválida. Tente novamente.") 

def submenu27_01(): # Começa o Menu OpenSource Offices
    while True:
        clear_screen()
        print("=== OpenSource Offices ===")
        print()
        print("1. LibreOffice")
        print("2. OnlyOffice Desktop Editoren")
        print("3. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Instalando LibreOffice...")
            os.system("winget install --id=TheDocumentFoundation.LibreOffice  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Instalando OnlyOffice...")
            os.system("winget install --id=ONLYOFFICE.DesktopEditors  -e")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Anterior")
            submenu27()
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()    
        else:
            print("Opção inválida. Tente novamente.")        

def submenu28(): # Começa o Menu Ferramentas de Suporte TI
    while True:
        clear_screen()
        print("=== Ferramentas de Suporte TI ===")
        print()
        print("1. Boot Repair Disk")
        print("2. Clonezilla")
        print("3. Hiren's BootCD")
        print("4. Rescuezilla")
        print("5. SystemRescue")
        print("6. WimPE 11-10-8 Sergei Strelec")
        print("7. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://sourceforge.net/p/boot-repair-cd/home/pt/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://clonezilla.org/downloads.php")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.hirensbootcd.org/download/")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://rescuezilla.com/")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.system-rescue.org/Download/")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://sergeistrelec.name/winpe-10-8-sergei-strelec-english/")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Voltando para Menu Softwares")
            submenu_softwares()   
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()             
        else:
            print("Opção inválida. Tente novamente.")       

def submenu29(): # Começa o Menu Ferramentas de Virtualização Sistemas Operacionais
    while True:
        clear_screen()
        print("=== Ferramentas de Virtualização Sistemas Operacionais ===")
        print()
        print("1. Oracle VirtualBox")
        print("2. VMware Player")
        print("3. Voltar para Menu Softwares")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":  
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.virtualbox.org/wiki/Downloads")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.vmware.com/br/products/workstation-player/workstation-player-evaluation.html")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Voltando para Menu Softwares")
            submenu_softwares()      
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.") 

def submenu30(): # Começa o Menu Sistemas Operacionais
    while True:
        clear_screen()
        print("=== Sistemas Operacionais ===")
        print()
        print("1. Linux - Desktops e Servidores")
        print("2. Windows - Desktops e Servidores")
        print("3. Downloads - Site Terceiros - Windows")
        print("4. Voltar para Menu Softwares")
        print("0. Sair")

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo Linux - Desktops e Servidores...")
            submenu30_01()
        elif escolha == "2":
            print("Abrindo Site Terabox...")
            webbrowser.open("https://terabox.com/s/1HUa6a4toKk0OiL-bgcxrDg")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo Site...")
            webbrowser.open("https://uupdump.net")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Voltando para Menu Softwares")
            submenu_softwares()       
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()
        else:
            print("Opção inválida. Tente novamente.")       
def submenu30_01(): # Começa o Menu Linux - Desktops e Servidores
    while True:
        clear_screen()
        print("=== Linux - Desktops e Servidores ===")
        print()
        print("1. Big Linux")
        print("2. Linux Mint")
        print("3. Pop OS")
        print("4. Ubuntu")
        print("5. Zorin OS")
        print("6. Debian")
        print("7. Kali Linux")
        print("8. Fedora")
        print("9. Open Media Vault")
        print("10. TrueNAS")
        print("11. Voltar para Menu Anterior")
        print("0. Sair")
        print()

        escolha = input("Escolha uma opção: ")

        if escolha == "1":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.biglinux.com.br/download/")
            input("Pressione Enter para continuar...")
        elif escolha == "2":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.linuxmint.com/download.php")
            input("Pressione Enter para continuar...")
        elif escolha == "3":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://pop.system76.com/")
            input("Pressione Enter para continuar...")
        elif escolha == "4":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://ubuntu.com/download")
            input("Pressione Enter para continuar...")
        elif escolha == "5":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://zorin.com/os/download/")
            input("Pressione Enter para continuar...")
        elif escolha == "6":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.debian.org/download")
            input("Pressione Enter para continuar...")
        elif escolha == "7":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.kali.org/get-kali/#kali-platforms")
            input("Pressione Enter para continuar...")
        elif escolha == "8":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://fedoraproject.org/workstation/download/")
            input("Pressione Enter para continuar...")
        elif escolha == "9":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.openmediavault.org/?page_id=77")
            input("Pressione Enter para continuar...")
        elif escolha == "10":
            print("Abrindo o site Oficial...")
            webbrowser.open("https://www.truenas.com/download-truenas-core/")
            input("Pressione Enter para continuar...")
        elif escolha == "11":
            print("Voltando para Menu Anterior")
            submenu30()        
        elif escolha == "0":
            print("Saindo do programa. Até mais!")
            sys.exit()   
        else:
            print("Opção inválida. Tente novamente.")       


if __name__ == "__main__":
    submenu_principal()