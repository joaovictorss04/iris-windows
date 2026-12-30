param($d)
Add-Type -AssemblyName System.Speech; $s = New-Object Speech.Synthesis.SpeechSynthesizer; $v = $s.GetInstalledVoices() | Where-Object { $_.VoiceInfo.Culture.Name -eq 'pt-BR' } | Select-Object -First 1; $s.SelectVoice($v.VoiceInfo.Name); $f = New-Object Speech.AudioFormat.SpeechAudioFormatInfo 16000, 'Sixteen', 'Mono'
$l = @{ janelas = 'Íris, mostra pra mim as minhas janelas abertas.'; fecha = 'Fecha a janela azul.'; pode = 'Pode fechar.'; vai = 'Vai para a janela verde.'; livre = 'Qual é a capital da França?'; anota = 'Coloca na minha lista que eu preciso ligar para o banco amanhã.' }
foreach ($k in $l.Keys) { $s.SetOutputToWaveFile("$d\fala-$k.wav", $f); $s.Speak($l[$k]) }; $s.Dispose(); $v.VoiceInfo.Name
