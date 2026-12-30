param($d)
$ErrorActionPreference = 'Continue'
'TOKENS'; Get-ChildItem 'HKLM:\SOFTWARE\Microsoft\Speech_OneCore\Recognizers\Tokens' | ForEach-Object { "$($_.PSChildName) | $((Get-ItemProperty $_.PSPath).'(default)') | $((Get-ItemProperty (Join-Path $_.PSPath 'Attributes') -ErrorAction SilentlyContinue).Language)" }
$frases = 'mostra pra mim as minhas janelas abertas', 'que janelas eu tenho abertas', 'abre o bloco de notas', 'vai chover hoje', 'me recomenda três vídeos', 'anota comprar pão amanhã'
Add-Type -AssemblyName System.Speech; $k = 0
foreach ($f in $frases) { $k++; $v = New-Object System.Speech.Synthesis.SpeechSynthesizer; $v.SelectVoice('Microsoft Maria Desktop'); $v.SetOutputToWaveFile("$d\f$k.wav", (New-Object System.Speech.AudioFormat.SpeechAudioFormatInfo 16000, 'Sixteen', 'Mono')); $v.Speak($f); $v.Dispose() }
$t = Get-ChildItem 'HKLM:\SOFTWARE\Microsoft\Speech_OneCore\Recognizers\Tokens' | Where-Object { (Get-ItemProperty (Join-Path $_.PSPath 'Attributes')).Language -match '416' } | Select-Object -First 1
$k = 0; foreach ($f in $frases) { $k++
  try { $r = New-Object -ComObject SAPI.SpInprocRecognizer; $o = New-Object -ComObject SAPI.SpObjectToken; $o.SetId($t.Name); $r.Recognizer = $o; $s = New-Object -ComObject SAPI.SpFileStream; $s.Open("$d\f$k.wav", 0); $r.AudioInputStream = $s; $c = $r.CreateRecoContext(); $g = $c.CreateGrammar(1); $g.DictationLoad('', 0); $g.DictationSetState(1)
    $ev = Register-ObjectEvent $c Recognition -SourceIdentifier "r$k"; $fim = (Get-Date).AddSeconds(8); $txt = ''; while ((Get-Date) -lt $fim -and -not $txt) { $e = Get-Event -SourceIdentifier "r$k" -ErrorAction SilentlyContinue | Select-Object -First 1; if ($e) { $txt = $e.SourceArgs[3].PhraseInfo.GetText() } else { Start-Sleep -Milliseconds 50 } }; "$f  =>  $txt"; Unregister-Event "r$k" } catch { "$f  =>  ERRO $($_.Exception.Message)" } }
