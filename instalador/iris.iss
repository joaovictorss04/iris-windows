; O instalador da Íris (Inno Setup 6.7). Monte antes o Iris.exe com Iris\codigo\montar.ps1. Depois: ISCC instalador\iris.iss
; Não pede administrador: instala só para a pessoa. Os downloads grandes são feitos por Iris\baixar-partes.ps1, com o andamento nesta janela.
#define Versao "0.1.0"
#define Pagina "https://github.com/joaovictorss04/iris-windows"
; o "Pix copia e cola", sem valor fixo; sai de instalador\arte\pix.py, junto com o QR Code
#define Pix "00020126580014br.gov.bcb.pix0136b4cd1182-c346-4d15-9862-d4c9480f1ac35204000053039865802BR5920JOAO VICTOR DA SILVA6012IRACEMAPOLIS62070503***630452E2"
#define PixChave "b4cd1182-c346-4d15-9862-d4c9480f1ac3"

[Setup]
AppId={{7C1B3B52-5B0E-4C1C-9A57-1B15A9C6E0D4}
AppName=Íris
AppVersion={#Versao}
AppVerName=Íris {#Versao} (beta)
AppPublisher=João Victor da Silva
AppPublisherURL={#Pagina}
AppSupportURL={#Pagina}/issues
AppUpdatesURL={#Pagina}/releases
VersionInfoVersion={#Versao}.0
DefaultDirName={%USERPROFILE}\Iris
DisableDirPage=no
DisableWelcomePage=no
DisableProgramGroupPage=yes
DefaultGroupName=Íris
UninstallDisplayIcon={app}\Iris.exe
UninstallDisplayName=Íris (beta)
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
CloseApplications=no
LicenseFile=aviso.txt
SetupIconFile=..\Iris\iris.ico
WizardStyle=modern dark hidebevels
WizardBackColor=#14100D
WizardSizePercent=115
WizardImageFile=arte\lateral.png
WizardSmallImageFile=arte\pequena.png
WizardSmallImageBackColor=none
Compression=lzma2/max
SolidCompression=yes
SetupLogging=yes
OutputDir=saida
OutputBaseFilename=Instalar-Iris

[Languages]
Name: "ptbr"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Messages]
ptbr.WelcomeLabel1=Oi! Eu sou a Íris.
ptbr.WelcomeLabel2=Moro numa barrinha no topo da tela. Você fala em português, do seu jeito, e eu ajo no computador.%n%nEste assistente instala a versão [name/ver].%n%nEla é uma beta: pode errar. Salve o que estiver aberto antes de continuar.
ptbr.WizardLicense=Antes de instalar, leia isto
ptbr.LicenseLabel=A Íris ainda não é um produto pronto.
ptbr.LicenseLabel3=Leia o aviso abaixo. Para continuar, confirme que entendeu.
ptbr.LicenseAccepted=&Entendi que é uma beta e aceito
ptbr.LicenseNotAccepted=&Não quero instalar agora
ptbr.WizardSelectComponents=O que você quer instalar?
ptbr.SelectComponentsDesc=O programa funciona sozinho. A voz e a IA são baixadas agora, da internet.
ptbr.SelectComponentsLabel2=Escolha um pacote pronto ou marque o que quiser. Dá para rodar este instalador de novo e acrescentar o resto depois.
ptbr.FinishedHeadingLabel=Pronto. Olhe para o topo da tela.
ptbr.FinishedLabelNoIcons=A barrinha com dois olhos sou eu.%n%nAperte Ctrl+Alt+G, ou clique na barrinha, e peça:%n%n“que horas são”%n“abre a calculadora”%n“me lembra daqui a dez minutos de beber água”
ptbr.FinishedLabel=A barrinha com dois olhos sou eu.%n%nAperte Ctrl+Alt+G, ou clique na barrinha, e peça:%n%n“que horas são”%n“abre a calculadora”%n“me lembra daqui a dez minutos de beber água”
ptbr.ClickFinish=
ptbr.SetupLdrStartupMessage=Isto vai instalar a %1. Quer continuar?
ptbr.WizardSelectDir=Onde instalar
ptbr.SelectDirDesc=Em que pasta a [name] deve ficar?
ptbr.SelectDirLabel3=A [name] será instalada nesta pasta.
ptbr.SelectDirBrowseLabel=Para continuar, clique em Avançar. Para escolher outra pasta, clique em Procurar.
ptbr.WizardSelectTasks=Últimos detalhes
ptbr.SelectTasksDesc=Como você quer abrir a Íris?
ptbr.WizardReady=Pronto para instalar
ptbr.SelectTasksLabel2=Marque o que você quer e clique em Avançar.
ptbr.ReadyLabel1=Tudo pronto para instalar a [name] no seu computador.
ptbr.PreparingDesc=Preparando para instalar a [name].
ptbr.InstallingLabel=Espere enquanto a [name] é instalada.
ptbr.ConfirmUninstall=Quer mesmo remover a %1 deste computador?
ptbr.UninstallStatusLabel=Espere enquanto a %1 é removida.
ptbr.UninstalledAll=A %1 foi removida do seu computador.
ptbr.UninstalledMost=A %1 foi removida.%n%nAlguns arquivos ficaram na pasta. Você pode apagá-los à mão.

[Types]
Name: "voz"; Description: "Com voz (baixa cerca de 1 GB)"
Name: "completa"; Description: "Completa: voz e IA local (baixa cerca de 7 GB)"
Name: "basica"; Description: "Só o programa, sem baixar nada"
Name: "custom"; Description: "Do meu jeito"; Flags: iscustom

[Components]
Name: "programa"; Description: "A Íris: painel, lembretes, janelas, música e clima"; Types: voz completa basica custom; Flags: fixed
Name: "voz"; Description: "Voz: ela entende o que você fala, sem mandar o áudio para a internet"; Types: voz completa; ExtraDiskSpaceRequired: 1100000000
Name: "voz\placa"; Description: "Usar a placa NVIDIA e o modelo maior, que erra bem menos (mais 2,2 GB)"; ExtraDiskSpaceRequired: 2800000000; Check: TemNvidia
Name: "ia"; Description: "IA local: conversa livre e tarefas (recomendo placa com 8 GB ou mais)"; Types: completa; ExtraDiskSpaceRequired: 6300000000

[Tasks]
Name: "inicio"; Description: "Abrir a Íris junto com o Windows"
Name: "mesa"; Description: "Criar um atalho na Área de Trabalho"; Flags: unchecked

[Files]
Source: "..\Iris\fechar.ps1"; Flags: dontcopy
Source: "..\imagens\pix.png"; Flags: dontcopy
Source: "..\Iris\Iris.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Iris\ouvido.py"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Iris\habilidades.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Iris\pintura.jpg"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Iris\instalar.ps1"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Iris\baixar-partes.ps1"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\Iris\fechar.ps1"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
; nunca passa por cima dos lembretes e tarefas de quem já usa
Source: "..\Iris\iris-config.json"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{autoprograms}\Íris"; Filename: "{app}\Iris.exe"; WorkingDir: "{app}"; Comment: "Assistente de voz"
Name: "{autodesktop}\Íris"; Filename: "{app}\Iris.exe"; WorkingDir: "{app}"; Tasks: mesa
; o mesmo nome que o instalar.ps1 usa, para não abrir duas vezes
Name: "{userstartup}\Iris"; Filename: "{app}\Iris.exe"; WorkingDir: "{app}"; Tasks: inicio

[InstallDelete]
Type: files; Name: "{userstartup}\Iris.lnk"; Check: not WizardIsTaskSelected('inicio')

[Run]
Filename: "{app}\Iris.exe"; WorkingDir: "{app}"; Description: "Abrir a Íris agora"; Flags: postinstall nowait skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\instalacao.log"
Type: files; Name: "{app}\tempos-voz.txt"
Type: files; Name: "{app}\ouviu-o-nome.txt"
Type: files; Name: "{app}\por-que-fechou.txt"
Type: filesandordirs; Name: "{app}\ia"

[Code]
var
  Andamento: TOutputProgressWizardPage;
  Pular, Ajudar, Copiar: TNewButton;
  Pulou: Boolean;
  Placa: Integer;

function PowerShell: String;
begin
  Result := ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe');
end;

procedure Fecha(const Script, Pasta: String);
var
  R: Integer;
begin
  if FileExists(Pasta + '\Iris.exe') then
    Exec(PowerShell, '-NoProfile -ExecutionPolicy Bypass -File "' + Script + '" -Casa "' + Pasta + '"', '', SW_HIDE, ewWaitUntilTerminated, R);
end;

function TemNvidia: Boolean;
var
  N: TArrayOfString;
  I: Integer;
  D: String;
begin
  if Placa = 0 then begin
    Placa := 1;
    if RegGetSubkeyNames(HKLM, 'SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}', N) then
      for I := 0 to GetArrayLength(N) - 1 do
        if RegQueryStringValue(HKLM, 'SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\' + N[I], 'DriverDesc', D) and (Pos('NVIDIA', Uppercase(D)) > 0) then
          Placa := 2;
  end;
  Result := Placa = 2;
end;

procedure PularClick(Sender: TObject);
begin
  Pulou := True;
  Pular.Enabled := False;
  Andamento.SetText('Parando...', 'O que já baixou fica guardado.');
  SaveStringToFile(ExpandConstant('{tmp}\pare.txt'), 'pare', False);
end;

procedure CopiarClick(Sender: TObject);
var
  R: Integer;
begin
  if Exec(ExpandConstant('{cmd}'), '/s /c "<nul set /p ="{#Pix}"| clip"', '', SW_HIDE, ewWaitUntilTerminated, R) and (R = 0) then
    Copiar.Caption := 'Código copiado';
end;

{ O QR Code do Pix, sem valor fixo: quem decide se ajuda, e com quanto, é a pessoa. }
procedure AjudarClick(Sender: TObject);
var
  F: TSetupForm;
  T: TNewStaticText;
  I: TBitmapImage;
  E: TNewEdit;
  B: TNewButton;
begin
  ExtractTemporaryFile('pix.png');
  F := CreateCustomForm(380, 500, True, True);
  try
    F.Caption := 'Ajudar o projeto';
    F.Position := poScreenCenter;
    T := TNewStaticText.Create(F);
    T.Parent := F;
    T.AutoSize := False;
    T.WordWrap := True;
    T.SetBounds(ScaleX(24), ScaleY(18), F.ClientWidth - ScaleX(48), ScaleY(52));
    T.Caption := 'A Íris é grátis. Se quiser ajudar o projeto a crescer, aponte o aplicativo do seu banco para o código e escolha qualquer valor.';
    I := TBitmapImage.Create(F);
    I.Parent := F;
    I.Stretch := True;
    I.PngImage.LoadFromFile(ExpandConstant('{tmp}\pix.png'));
    I.SetBounds((F.ClientWidth - ScaleX(270)) div 2, ScaleY(80), ScaleX(270), ScaleX(270));
    T := TNewStaticText.Create(F);
    T.Parent := F;
    T.Left := ScaleX(24);
    T.Top := I.Top + I.Height + ScaleY(14);
    T.Caption := 'Chave Pix de João Victor da Silva:';
    E := TNewEdit.Create(F);
    E.Parent := F;
    E.ReadOnly := True;
    E.Text := '{#PixChave}';
    E.SetBounds(ScaleX(24), T.Top + ScaleY(20), F.ClientWidth - ScaleX(48), ScaleY(23));
    Copiar := TNewButton.Create(F);
    Copiar.Parent := F;
    Copiar.Caption := 'Copiar o Pix copia e cola';
    Copiar.SetBounds(ScaleX(24), F.ClientHeight - ScaleY(42), ScaleX(180), ScaleY(26));
    Copiar.OnClick := @CopiarClick;
    B := TNewButton.Create(F);
    B.Parent := F;
    B.Caption := 'Fechar';
    B.SetBounds(F.ClientWidth - ScaleX(114), Copiar.Top, ScaleX(90), ScaleY(26));
    B.ModalResult := mrOk;
    B.Cancel := True;
    B.Default := True;
    F.ActiveControl := B;
    F.ShowModal;
  finally
    F.Free;
  end;
end;

procedure CurPageChanged(CurPageID: Integer);
var
  T: TNewStaticText;
begin
  if (CurPageID <> wpFinished) or (Ajudar <> nil) then exit;
  WizardForm.RunList.Height := ScaleY(26);
  T := TNewStaticText.Create(WizardForm);
  T.Parent := WizardForm.FinishedPage;
  T.AutoSize := False;
  T.WordWrap := True;
  T.SetBounds(WizardForm.FinishedLabel.Left, WizardForm.RunList.Top + ScaleY(42), WizardForm.FinishedLabel.Width, ScaleY(34));
  T.Caption := 'Gostou? A Íris é feita por uma pessoa só. Ajude o projeto com o valor que quiser, por Pix.';
  Ajudar := TNewButton.Create(WizardForm);
  Ajudar.Parent := WizardForm.FinishedPage;
  Ajudar.Caption := 'Ajudar o projeto';
  Ajudar.SetBounds(T.Left, T.Top + T.Height + ScaleY(8), ScaleX(150), ScaleY(28));
  Ajudar.OnClick := @AjudarClick;
end;

procedure InitializeWizard;
begin
  Andamento := CreateOutputProgressPage('Baixando a voz e a IA', 'Pode demorar, conforme a sua internet. O programa já está instalado.');
  Pular := TNewButton.Create(Andamento);
  Pular.Parent := Andamento.Surface;
  Pular.Caption := 'Pular e baixar depois';
  Pular.Width := ScaleX(170);
  Pular.Height := WizardForm.CancelButton.Height;
  Pular.Top := Andamento.ProgressBar.Top + Andamento.ProgressBar.Height + ScaleY(20);
  Pular.TabStop := False; { um Enter sem querer não pode pular o download }
  Pular.OnClick := @PularClick;
end;

function Texto(const Etapa: String): String;
begin
  Result := 'Preparando...';
  if Etapa = 'python' then Result := 'Baixando o Python, que a voz usa...';
  if Etapa = 'pythoninst' then Result := 'Instalando o Python, só para você...';
  if Etapa = 'pacotes' then Result := 'Instalando o Whisper...';
  if Etapa = 'small' then Result := 'Baixando o modelo de voz (490 MB)...';
  if Etapa = 'turbo' then Result := 'Baixando o modelo de voz maior (1,6 GB)...';
  if Etapa = 'llama' then Result := 'Instalando o llama.cpp, que roda a IA...';
  if Etapa = 'qwen' then Result := 'Baixando a IA, o Qwen3-VL 8B (5 GB)...';
  if Etapa = 'olhos' then Result := 'Baixando a parte da IA que enxerga (750 MB)...';
  if Etapa = 'confere' then Result := 'Conferindo o arquivo baixado...';
end;

procedure Mostra(const R: String);
var
  Etapa: String;
  P, Pct: Integer;
begin
  P := Pos(' ', R);
  if P = 0 then begin
    Andamento.SetProgress(Andamento.ProgressBar.Position, 100);
    exit;
  end;
  Etapa := Copy(R, 1, P - 1);
  Pct := StrToIntDef(Trim(Copy(R, P + 1, 10)), -1);
  if Pulou then begin
    Andamento.ProgressBar.Style := npbstMarquee;
    Andamento.SetText('Parando...', 'O que já baixou fica guardado.');
  end else if Pct >= 0 then begin
    Andamento.ProgressBar.Style := npbstNormal;
    Andamento.SetText(Texto(Etapa), IntToStr(Pct) + '%');
    Andamento.SetProgress(Pct, 100);
  end else begin
    Andamento.ProgressBar.Style := npbstMarquee;
    Andamento.SetText(Texto(Etapa), 'Isso leva alguns minutos.');
  end;
end;

{ O Exec que espera trava a janela inteira, e o botão de pular não funcionaria. Por isso o script roda solto:
  conta o andamento num arquivo, e o cmd escreve o resultado em outro quando ele termina, do jeito que for. }
procedure BaixaPartes;
var
  A, Agora, Antes, Fim, T: String;
  L: AnsiString;
  R: Integer;
begin
  A := '';
  if WizardIsComponentSelected('voz') then A := A + ' -Voz';
  if WizardIsComponentSelected('voz\placa') then A := A + ' -Acelera -Turbo';
  if WizardIsComponentSelected('ia') then A := A + ' -Ia';
  if A = '' then exit;
  T := ExpandConstant('{tmp}');
  Fim := '';
  Andamento.SetText('Preparando...', '');
  Andamento.SetProgress(0, 100);
  Andamento.Show;
  try
    if Exec(ExpandConstant('{cmd}'), '/s /c ""' + PowerShell + '" -NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{app}\baixar-partes.ps1') + '" -Casa "' + ExpandConstant('{app}') + '" -Andamento "' + T + '\agora.txt" -Pare "' + T + '\pare.txt"' + A + ' && (echo certo>"' + T + '\fim.txt") || (echo errado>"' + T + '\fim.txt")"', '', SW_HIDE, ewNoWait, R) then begin
      while Fim = '' do begin
        Sleep(150);
        if LoadStringFromFile(T + '\agora.txt', L) and (L <> '') then Agora := String(L);
        if Agora <> Antes then Log('Partes: ' + Agora);
        Antes := Agora;
        Mostra(Agora);
        if LoadStringFromFile(T + '\fim.txt', L) then Fim := Trim(String(L));
      end;
    end;
  finally
    Andamento.Hide;
  end;
  Log('Partes, no fim: ' + Fim);
  if Fim = 'certo' then exit;
  if Pulou then
    SuppressibleMsgBox('A Íris está instalada, sem as partes que faltaram baixar.' + #13#10#13#10 + 'Para acrescentar depois, rode este instalador de novo: ele continua de onde parou.', mbInformation, MB_OK, IDOK)
  else
    SuppressibleMsgBox('A Íris está instalada, mas a voz ou a IA não baixou.' + #13#10#13#10 + 'Rode este instalador de novo para continuar de onde parou. O motivo está em:' + #13#10 + ExpandConstant('{app}\instalacao.log'), mbError, MB_OK, IDOK);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  ExtractTemporaryFile('fechar.ps1');
  Fecha(ExpandConstant('{tmp}\fechar.ps1'), ExpandConstant('{app}'));
  Result := '';
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then BaixaPartes;
end;

function InitializeUninstall: Boolean;
begin
  Fecha(ExpandConstant('{app}\fechar.ps1'), ExpandConstant('{app}'));
  Result := True;
end;

{ Só apaga os arquivos que a própria Íris cria, um por um: a pasta pode ter outras coisas da pessoa. }
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  N: TArrayOfString;
  I: Integer;
  B: String;
begin
  if CurUninstallStep <> usPostUninstall then exit;
  if SuppressibleMsgBox('Apagar também o que ela guardou: lembretes, conversas, gostos, atalhos e a conexão do e-mail?' + #13#10#13#10 + 'Escolha Não se pretende instalar de novo.', mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) = IDYES then begin
    N := ['iris-config.json', 'memoria.json', 'gostos.json', 'atalhos.json', 'email.dat', 'frases-novas.txt', 'o-que-fiz.txt', 'ultima-organizacao.json'];
    for I := 0 to GetArrayLength(N) - 1 do begin
      B := ExpandConstant('{app}\') + N[I];
      DeleteFile(B);
      DeleteFile(B + '.novo');
      DeleteFile(B + '.com-erro');
    end;
    DeleteFile(ExpandConstant('{%USERPROFILE}\Iris\email.dat')); { fica sempre aqui, mesmo com outra pasta (Correio.cs) }
    RemoveDir(ExpandConstant('{app}'));
  end;
end;
