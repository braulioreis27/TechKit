<!-- Documento gerado por tools/migrate/import_catalog.py. Não edite manualmente. -->
# Migração - SystemTI + Projeto-Softwares → TechKit

Este documento registra o que foi importado, corrigido, adicionado e removido
ao consolidar os dois repositórios legados no catálogo do TechKit.

## Resumo

- Itens ativos no catálogo: **149** em **27** categorias
- Itens com pacote **winget**: **74** (75 sem winget)
- Itens com pacote **Chocolatey**: **82** (67 sem choco)
- Itens **somente via site/download oficial**: **61**
- Itens descontinuados/retirados para `_retired.yaml`: **10**
- Itens removidos por política (TeraBox/ativadores/etc.): **23**
- Kits disponíveis: **3**

## Decisões aplicadas

- **Fonte única**: `catalog/*.yaml`; `docs/Menu_Principal.md` é gerado a partir dele.
- **Links removidos por política**: TeraBox (softwares pagos/ativadores), ativadores
  MAS/massgrave e `bios-pw.org` não fazem parte do catálogo.
- **Descontinuados**: Skype, Defraggler, VMware Player Free, Kaspersky Security Cloud,
  UNetbootin, ArgoUML, DVD Shrink, DriverPack, pacotes do win7games e Authy Desktop foram
  movidos para `catalog/_retired.yaml` com motivo e substituto.
- **Correções de links**: TeamViewer (apontava para download Linux), LibreOffice, Tor
  Browser, Sergei Strelec, VMware, Format Factory (nome/URL), Foxit, Logitech, Avira,
  CrystalDiskInfo (backtick solto na tabela) e Hiren's BootCD PE.
- **Pacotes padronizados**: IDs sem versão (Firebird, PostgreSQL, XAMPP), `.NET Desktop
  Runtime 10`, Eclipse Temurin JRE 25 (no lugar do Oracle JRE 8), Paint.NET,
  Visual C++ Redistributable, UniGetUI (antigo WingetUI), Trellix Stinger.
- **Itens adicionados a partir do app Python**: WhatsApp Desktop, Sublime Text 4 e
  VMware Workstation Pro (gratuito, substitui o Player).
- **Kits**: `essenciais-clientes`, `perfil-br` e `perfil-servidor`. O antigo perfil
  "Servidores - Clientes" era idêntico ao de Essenciais e virou um perfil enxuto.
  O perfil BR perdeu o Authy (descontinuado) e mantém o Bitwarden.

## Itens ativos por categoria

### Acesso Remoto (`acesso-remoto`) — 3

- **AnyDesk** — winget `AnyDeskSoftwareGmbH.AnyDesk`, choco `anydesk`
- **TeamViewer** — winget `TeamViewer.TeamViewer`, choco `teamviewer`
- **RustDesk** — winget `RustDesk.RustDesk`, choco `rustdesk`

### Compactadores (`compactadores`) — 3

- **WinRAR** — winget `RARLab.WinRAR`, choco `winrar`
- **7-Zip** — winget `7zip.7zip`, choco `7zip`
- **PeaZip** — winget `Giorgiotani.Peazip`, choco `peazip`

### Conversores de Vídeo (`conversores-de-video`) — 1

- **Format Factory** — choco `formatfactory`

### Criação de Discos Virtuais (`discos-virtuais`) — 1

- **Daemon Tools Lite** — somente site oficial

### Desfragmentadores de Discos (`desfragmentadores`) — 2

- **Auslogics Disk Defrag** — winget `Auslogics.DiskDefrag`, choco `diskdefragtouch`
- **Disk SpeedUp** — somente site oficial

### Diagnóstico de Hardware e CPU (`diagnostico-hardware`) — 9

- **AIDA64 Extreme** — winget `FinalWire.AIDA64.Extreme`, choco `aida64-extreme`
- **CPU-Z** — winget `CPUID.CPU-Z`, choco `cpu-z`
- **CrystalDiskInfo** — winget `CrystalDewWorld.CrystalDiskInfo`, choco `crystaldiskinfo`
- **CrystalDiskMark** — winget `CrystalDewWorld.CrystalDiskMark`, choco `crystaldiskmark`
- **Geekbench** — winget `PrimateLabs.Geekbench.6`, choco `geekbench`
- **HWiNFO** — winget `REALiX.HWiNFO`, choco `hwinfo`
- **Speccy** — winget `Piriform.Speccy`, choco `speccy`
- **ThrottleStop** — winget `TechPowerUp.ThrottleStop`
- **OCCT** — choco `occt`

### Ferramentas de Android & iOS (`android-ios`) — 4

- **ADB App Control** — winget `CyberCat.ADBAppControl`
- **Android Platform Tools** — winget `Google.PlatformTools`
- **Scrcpy** — winget `Genymobile.scrcpy`
- **iTunes** — winget `Apple.iTunes`, choco `itunes`

### Ferramentas de Bancos de Dados (`bancos-de-dados`) — 3

- **Firebird** — winget `FirebirdProject.Firebird`, choco `firebird`
- **MySQL** — winget `Oracle.MySQL`, choco `mysql`
- **PostgreSQL** — winget `PostgreSQL.PostgreSQL`, choco `postgresql`

### Ferramentas de Codecs e Java (`codecs-e-java`) — 5

- **Visual C++ Redistributable (x64)** — winget `Microsoft.VCRedist.2015+.x64`, choco `vcredist-all`
- **.NET Desktop Runtime 10 (LTS)** — winget `Microsoft.DotNet.DesktopRuntime.10`, choco `dotnet-10.0-desktopruntime`
- **K-Lite Codec Pack Full** — winget `CodecGuide.K-LiteCodecPack.Full`, choco `k-litecodecpackfull`
- **Eclipse Temurin JRE 25 (LTS)** — winget `EclipseAdoptium.Temurin.25.JRE`, choco `temurin25jre`
- **Visual C++ Redistributable All-in-One** — somente site oficial

### Ferramentas de Comunicação (`comunicacao`) — 3

- **Microsoft Teams** — winget `Microsoft.Teams`, choco `microsoft-teams.install`
- **Telegram** — winget `Telegram.TelegramDesktop`, choco `telegram`
- **WhatsApp Desktop** — somente site oficial

### Criação de Sistemas Bootáveis (`criacao-de-sistemas-bootaveis`) — 5

- **Balena Etcher** — choco `etcher`
- **Rufus** — winget `Rufus.Rufus`, choco `rufus`
- **Ventoy** — winget `Ventoy.Ventoy`, choco `ventoy`
- **WinToUSB** — somente site oficial
- **YUMI** — somente site oficial

### Ferramentas de Desenvolvimento (`desenvolvimento`) — 11

- **Android Studio** — winget `Google.AndroidStudio`, choco `androidstudio`
- **Dev-C++** — winget `Orwell.Dev-C++`, choco `orwelldevcpp`
- **Git** — winget `Git.Git`, choco `git`
- **GitHub Desktop** — winget `GitHub.GitHubDesktop`, choco `github-desktop`
- **Lazarus** — winget `Lazarus.Lazarus`, choco `lazarus`
- **NetBeans** — winget `Apache.NetBeans`, choco `netbeans`
- **Notepad++** — winget `Notepad++.Notepad++`, choco `notepadplusplus`
- **Visual Studio Code** — winget `Microsoft.VisualStudioCode`, choco `vscode`
- **WAMP Server** — choco `wamp-server`
- **XAMPP** — winget `ApacheFriends.Xampp`
- **Sublime Text 4** — winget `SublimeHQ.SublimeText.4`, choco `sublimetext4`

### Desinstalação de Softwares (`desinstalacao`) — 2

- **Geek Uninstaller** — winget `GeekUninstaller.GeekUninstaller`, choco `geekuninstaller`
- **Revo Uninstaller** — winget `RevoUninstaller.RevoUninstaller`, choco `revo-uninstaller`

### Ferramentas de Downloads (`downloads`) — 2

- **Free Download Manager** — winget `SoftDeluxe.FreeDownloadManager`, choco `freedownloadmanager`
- **Transmission** — winget `Transmission.Transmission`, choco `transmission`

### Ferramentas de Drivers (`drivers`) — 9

- **Display Driver Uninstaller (DDU)** — winget `Wagnardsoft.DisplayDriverUninstaller`, choco `ddu`
- **Driver Store Explorer** — choco `rapr`
- **3DP Net** — somente site oficial
- **Driver Cloud** — somente site oficial
- **Driver SDI** — somente site oficial
- **Driver AMD Ryzen 5 3500U** — somente site oficial
- **Driver ASUS M515D** — somente site oficial
- **Logi Options+** — winget `Logitech.OptionsPlus`, choco `logioptionsplus`
- **Driver Backup!** — somente site oficial

### Editores Gráficos (`editores-graficos`) — 2

- **GIMP** — winget `GIMP.GIMP`, choco `gimp`
- **Paint.NET** — winget `dotPDN.PaintDotNet`, choco `paint.net`

### Ferramentas de FTP (`ftp`) — 2

- **FileZilla** — choco `filezilla`
- **PuTTY** — winget `PuTTY.PuTTY`, choco `putty`

### Leitores de PDF (`leitores-pdf`) — 2

- **Adobe Acrobat Reader DC** — winget `Adobe.Acrobat.Reader.64-bit`, choco `adobereader`
- **Foxit PDF Reader** — winget `Foxit.FoxitReader`, choco `foxitreader`

### Navegadores (`navegadores`) — 7

- **Brave** — winget `Brave.Brave`, choco `brave`
- **Google Chrome** — winget `Google.Chrome`, choco `googlechrome`
- **Opera** — winget `Opera.Opera`
- **Tor Browser** — winget `TorProject.TorBrowser`, choco `tor-browser`
- **Vivaldi** — winget `Vivaldi.Vivaldi`, choco `vivaldi`
- **Microsoft Edge** — winget `Microsoft.Edge`, choco `microsoft-edge`
- **Mozilla Firefox** — winget `Mozilla.Firefox`, choco `firefox`

### Otimizações do Windows (`otimizacao-windows`) — 28

- **AskAdmin** — somente site oficial
- **Defender Control** — somente site oficial
- **Easy Context Menu** — somente site oficial
- **Fix Print Spooler** — somente site oficial
- **Hibernate Enable or Disable** — somente site oficial
- **NTFS Drive Protection** — somente site oficial
- **Microsoft PowerToys** — winget `Microsoft.PowerToys`, choco `powertoys`
- **PyDebloatX** — somente site oficial
- **Rectify** — somente site oficial
- **Run As Tools** — somente site oficial
- **Safe Mode Launcher** — somente site oficial
- **Switch Power Scheme** — somente site oficial
- **Temp Cleaner** — somente site oficial
- **Windows Update Blocker** — somente site oficial
- **Reduce Memory** — somente site oficial
- **Firemin** — somente site oficial
- **Win Memory Cleaner** — somente site oficial
- **Defender Remover** — somente site oficial
- **Win11Debloat** — somente site oficial
- **WinUtil** — somente site oficial
- **Clean Mgr Plus** — somente site oficial
- **CCleaner** — winget `Piriform.CCleaner`, choco `ccleaner`
- **Optimizer** — somente site oficial
- **Dism++** — somente site oficial
- **Glary Utilities** — winget `Glarysoft.GlaryUtilities`, choco `glaryutilities-free`
- **Windows Sysinternals** — winget `Microsoft.Sysinternals`, choco `sysinternals`
- **Scripts Cleaner Baboo** — somente site oficial
- **UniGetUI** — winget `Devolutions.UniGetUI`, choco `unigetui`

### Players (`players`) — 4

- **AIMP** — winget `AIMP.AIMP`, choco `aimp`
- **Audacity** — winget `Audacity.Audacity`, choco `audacity`
- **Spotify** — winget `Spotify.Spotify`, choco `spotify`
- **VLC Media Player** — winget `VideoLAN.VLC`, choco `vlc`

### Ferramentas de Redes (`redes`) — 6

- **DNS Jumper** — somente site oficial
- **DNS Lock** — somente site oficial
- **DNS Benchmark** — somente site oficial
- **Advanced IP Scanner** — choco `advanced-ip-scanner`
- **Angry IP Scanner** — somente site oficial
- **Wireshark** — choco `wireshark`

### Ferramentas de Segurança (`seguranca`) — 13

- **AdwCleaner** — winget `Malwarebytes.AdwCleaner`, choco `adwcleaner`
- **Kaspersky Vírus Remover Tools** — somente site oficial
- **Malwarebytes** — winget `Malwarebytes.Malwarebytes`, choco `malwarebytes`
- **Trellix Stinger** — choco `stinger`
- **Super Anti-Spyware** — somente site oficial
- **Loaris Trojan Remover** — somente site oficial
- **Spybot - Search & Destroy** — somente site oficial
- **Avira** — choco `avirafreeantivirus`
- **Avast Free Antivirus** — choco `avastfreeantivirus`
- **AVG Free Antivirus** — choco `avgantivirusfree`
- **Bitdefender Free Antivirus** — winget `Bitdefender.Bitdefender`, choco `bitdefenderavfree`
- **Panda Free Antivirus** — choco `pandafreeantivirus`
- **Bitwarden Desktop** — winget `Bitwarden.Bitwarden`, choco `bitwarden`

### Suítes de Escritório (`suites-escritorio`) — 2

- **LibreOffice** — winget `TheDocumentFoundation.LibreOffice`, choco `libreoffice-fresh`
- **OnlyOffice Desktop** — winget `ONLYOFFICE.DesktopEditors`, choco `onlyoffice`

### Ferramentas de Suporte TI (`suporte-ti`) — 6

- **Boot Repair Disk** — somente site oficial
- **Clonezilla** — somente site oficial
- **Hiren's BootCD PE** — somente site oficial
- **Rescuezilla** — somente site oficial
- **System Rescue** — somente site oficial
- **WinPE Sergei Strelec** — somente site oficial

### Virtualização de Sistemas Operacionais (`virtualizacao`) — 2

- **Oracle VirtualBox** — winget `Oracle.VirtualBox`, choco `virtualbox`
- **VMware Workstation Pro** — choco `vmwareworkstation`

### Sistemas Operacionais (`sistemas-operacionais`) — 12

- **Microsoft Oficial** — somente site oficial
- **UUP Dump** — somente site oficial
- **Big Linux** — somente site oficial
- **Linux Mint** — somente site oficial
- **Pop OS** — somente site oficial
- **Ubuntu** — somente site oficial
- **Zorin OS** — somente site oficial
- **Debian** — somente site oficial
- **Kali Linux** — somente site oficial
- **Fedora** — somente site oficial
- **Open Media Vault** — somente site oficial
- **TrueNAS** — somente site oficial

## Itens sem pacote (somente link oficial)

- 3DP Net — https://www.3dpchip.com/3dpchip/3dp/net_down_pt_br.php
- Angry IP Scanner — https://angryip.org/download/#windows
- AskAdmin — https://www.sordum.org/7941/askadmin-v2-1/
- Big Linux — https://www.biglinux.com.br/pt-br/download/
- Boot Repair Disk — https://sourceforge.net/p/boot-repair-cd/home/pt/
- Clean Mgr Plus — https://github.com/builtbybel/CleanmgrPlus
- Clonezilla — https://clonezilla.org/downloads.php
- Daemon Tools Lite — https://www.daemon-tools.cc/por/downloads
- Debian — https://www.debian.org/download
- Defender Control — https://www.sordum.org/9480/defender-control-v2-1/
- Defender Remover — https://github.com/ionuttbara/windows-defender-remover
- Disk SpeedUp — https://www.glarysoft.com/disk-speedup
- Dism++ — https://github.com/Chuyu-Team/Dism-Multi-language
- DNS Benchmark — https://www.grc.com/dns/benchmark.htm
- DNS Jumper — https://www.sordum.org/7952/dns-jumper-v2-3/
- DNS Lock — https://www.sordum.org/9432/dns-lock-v1-5/
- Driver AMD Ryzen 5 3500U — https://www.amd.com/pt/support/downloads/drivers.html/processors/ryzen/ryzen-3000-series/amd-ryzen-5-3500u.html
- Driver ASUS M515D — https://www.asus.com/br/supportonly/m515da/helpdesk_download/
- Driver Backup! — https://sourceforge.net/projects/drvback
- Driver Cloud — https://www.driverscloud.com/pt/my-drivers
- Driver SDI — https://sdi-tool.org/download
- Easy Context Menu — https://www.sordum.org/7615/easy-context-menu-v1-6/
- Fedora — https://fedoraproject.org/workstation/download/
- Firemin — https://rizonesoft.com/downloads/firemin/
- Fix Print Spooler — https://www.sordum.org/9199/fix-print-spooler-v1-3/
- Hibernate Enable or Disable — https://www.sordum.org/9502/hibernate-enable-or-disable-v1-5/
- Hiren's BootCD PE — https://www.hirensbootcd.org/download/
- Kali Linux — https://www.kali.org/get-kali/#kali-platforms
- Kaspersky Vírus Remover Tools — https://www.kaspersky.com.br/downloads/free-virus-removal-tool
- Linux Mint — https://www.linuxmint.com/download.php
- Loaris Trojan Remover — https://loaris.app/
- Microsoft Oficial — https://www.microsoft.com/pt-br/software-download
- NTFS Drive Protection — https://www.sordum.org/8117/ntfs-drive-protection-v1-5/
- Open Media Vault — https://www.openmediavault.org/?page_id=77
- Optimizer — https://github.com/hellzerg/optimizer/releases
- Pop OS — https://system76.com/pop
- PyDebloatX — https://github.com/Teraskull/PyDebloatX
- Rectify — https://github.com/Rectify11/Installer
- Reduce Memory — https://www.sordum.org/9197/reduce-memory-v1-8/
- Rescuezilla — https://rescuezilla.com
- Run As Tools — https://www.sordum.org/8727/runastool-v1-7/
- Safe Mode Launcher — https://www.sordum.org/12964/safe-mode-launcher-v1-1/
- Scripts Cleaner Baboo — https://www.baboo.com.br/tutorial-windows/script-do-baboo-para-apagar-arquivos-temporarios/
- Spybot - Search & Destroy — https://www.safer-networking.org/products/spybot-free-edition/
- Super Anti-Spyware — https://www.superantispyware.com/
- Switch Power Scheme — https://www.sordum.org/12818/switch-power-scheme-v1-3/
- System Rescue — https://www.system-rescue.org/Download/
- Temp Cleaner — https://www.sordum.org/9190/temp-cleaner-v1-3/
- TrueNAS — https://www.truenas.com/download/
- Ubuntu — https://ubuntu.com/download
- UUP Dump — https://uupdump.net
- Visual C++ Redistributable All-in-One — https://www.techpowerup.com/download/visual-c-redistributable-runtime-package-all-in-one/
- WhatsApp Desktop — https://www.whatsapp.com/download
- Win Memory Cleaner — https://github.com/IgorMundstein/WinMemoryCleaner
- Win11Debloat — https://github.com/Raphire/Win11Debloat?tab=readme-ov-file#apps-that-are-removed
- Windows Update Blocker — https://www.sordum.org/9470/windows-update-blocker-v1-8/
- WinPE Sergei Strelec — https://sergeistrelec.name/
- WinToUSB — https://www.easyuefi.com/wintousb/
- WinUtil — https://github.com/ChrisTitusTech/winutil
- YUMI — https://pendrivelinux.com/yumi-multiboot-usb-creator/
- Zorin OS — https://zorin.com/os/download/

## Itens descontinuados / retirados (`_retired.yaml`)

| Item | Desde | Motivo | Substitutos |
|------|-------|--------|-------------|
| **ArgoUML** | 2011-12-09 | Sem releases desde 2011; projeto praticamente abandonado. | — |
| **Authy Desktop** | 2024-08-19 | Apps desktop do Authy descontinuados pela Twilio. | bitwarden-desktop |
| **Classic Paint, Sticky Notes e Calculadora (win7games)** | 2026-12-21 | Portes não oficiais de aplicativos do Windows 7; risco de segurança e falta de atualizações. | — |
| **Defraggler** | 2026-09-11 | End of life (Piriform/Gen Digital); download e suporte removidos. | auslogics-disk-defrag |
| **DriverPack Solution** | 2021-01-01 | Distribuição polêmica com instaladores de terceiros/riskware; preferir Snappy Driver Installer Origin. | driver-sdi |
| **DVD Shrink** | 2004-07-25 | Último release em 2004; não é mantido e tem baixa compatibilidade com Windows atual. | — |
| **Kaspersky Security Cloud** | 2022-08-04 | Linha descontinuada em 2022; sucessores são Kaspersky Standard/Plus/Premium. | — |
| **Skype** | 2025-05-05 | Descontinuado pela Microsoft; dados e contatos migram para o Microsoft Teams Free. | microsoft-teams |
| **UNetbootin** | 2021-02-04 | Sem novos releases desde 2021 (versão 702); projeto estagnado. | rufus, ventoy, balena-etcher |
| **VMware Player Free** | 2024-04-30 | VMware Player foi descontinuado; o VMware Workstation Pro passou a ser gratuito para todos os usos. | vmware-workstation-pro, oracle-virtualbox |

## Itens removidos por política (`_removed.yaml`)

Total: 23 (links em hosts removidos por política: 19).

| Item | Origem | Motivo |
|------|--------|--------|
| Ativadores Windows e Offices | Menu_Principal.md | Seção removida por política: Ativadores Windows e Offices |
| Projeto Ativador - Microsoft Activation Scripts | Menu_Principal.md | Seção removida por política: Ativadores Windows e Offices |
| Projeto Ativador Mas Grave | Menu_Principal.md | Seção removida por política: Ativadores Windows e Offices |
| Álcool 120% | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Hard Disk Sentinel | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| SSD Fresh Plus 2023 | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Raxco Perfect Disk Professional Business | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| SSD Booster .NET | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Bootstrap Studio | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Suporte de BIOS | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Outros Drivers (TeraBox) | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Ferramentas Adobe | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| CorelCAD & CorelDRAW | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Google SketchUp | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Nero Burning ROM & Nero Platinum | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Ferramentas de Particionamento de HDs | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Ferramentas de Recuperação de Arquivos | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Ferramentas de Resetar Senhas do Windows | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Ferramentas de Clonagem & Backup de HDs & SSDs | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Ativador do GPEdit | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Outros Otimizadores | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |
| Microsoft Office | Menu_Principal.md | Seção removida por política: Microsoft Office 207-2024 |
| TeraBox | Menu_Principal.md | Link em host removido por política (TeraBox/ativador/bios-pw) |

## Observações sobre o legado

- As fontes Python/Bat foram copiadas para `legacy/` apenas para consulta; nenhum
  executável/binário foi trazido do repositório antigo.
- A pasta `Ativadores Windows Office` do legado Bat foi omitida do TechKit.
- `my_softwares_dev.py` tinha URLs de Scrcpy/iTunes trocadas, URL quebrada do 3DP Net
  (`...phpstall`), kits duplicados e IDs conflitantes; tudo isso foi normalizado no
  catálogo YAML.
