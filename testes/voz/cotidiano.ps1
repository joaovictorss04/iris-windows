# Gera apenas WAVs de teste com a voz local de pt-BR, sem alto-falante ou microfone.
param([Parameter(Mandatory=$true)][string]$Pasta)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Speech
$voz = New-Object System.Speech.Synthesis.SpeechSynthesizer
$formato = New-Object System.Speech.AudioFormat.SpeechAudioFormatInfo 16000, 'Sixteen', 'Mono'
try {
    $voz.SelectVoice('Microsoft Maria Desktop')
    $voz.Rate = 2
    $frases = [ordered]@{
        hora='Que horas são?'
        site='Abra o iutube'
        nome='Íris, abre o iutube'
        calc='Abre a calculadora'
        volume='Coloca o volume em trinta e cinco'
        foco='Começa um foco de vinte minutos'
        nega='Não'
        aceita='Pode sim'
        curta='Abra o iu'
        corrige='Não, eu quis dizer foco de meia hora'
        atualizar='Corrige o atalho hora de estudar para foco de quarenta e cinco minutos'
        cancela='Abre o iutube, deixa pra lá'
        aprender='Quando eu disser hora de estudar, começa um foco de vinte minutos'
        apelido='Hora de estudar'
        troca='Abre o iutube, quer dizer, abre a calculadora'
        nota='Me lembra daqui a dez minutos de beber água'
        pausa='Abre o'
        bloco='Bloco de notas'
        esqueca='Esquece o atalho hora de estudar'
        musica='Abra o iutube Music'
        grava='Grava uma rotina chamada meu intervalo'
        segundo='Começa um foco de meia hora'
        salva='Salvar rotina'
        chama='Meu intervalo'
        spotify='Coloca o Spotify em tela cheia'
        youtube='Tira o iutube da tela cheia'
    }
    foreach ($item in $frases.GetEnumerator()) {
        $arquivo=Join-Path $Pasta ($item.Key + '.wav')
        $voz.SetOutputToWaveFile($arquivo,$formato)
        $voz.Speak($item.Value)
        $voz.SetOutputToNull()
    }
} finally { $voz.Dispose() }
