param($g, $s)
powershell -NoProfile -ExecutionPolicy Bypass -File "$g\codigo\montar.ps1"; if ($LASTEXITCODE -ne 0) { "NAO MONTOU"; exit 1 }
"montou: $((Get-Item "$g\Gota.exe").Length / 1KB) KB"
$p = Start-Process "$g\Gota.exe" -ArgumentList '--entende', "`"$s\frases.txt`"" -PassThru; $q = Start-Process "$g\Gota.exe" -ArgumentList '--fotos', "`"$s`"" -PassThru
foreach ($x in $p, $q) { if (-not $x.WaitForExit(40000)) { "demorou"; $x.Kill() } else { "saiu: $($x.ExitCode)" } }
Get-Content "$s\frases.txt.saida" -Encoding UTF8
Add-Type -AssemblyName System.Drawing; $b = New-Object Drawing.Bitmap 1440, 1870; $d = [Drawing.Graphics]::FromImage($b); $y = 0
foreach ($n in @('1-repouso',100),@('2-foco',100),@('3-musica',100),@('7-aviso',120),@('6-pedido',250),@('4-aberta',600),@('5-resposta',600)) { $im = [Drawing.Image]::FromFile("$s\$($n[0]).png"); $d.DrawImage($im, (New-Object Drawing.Rectangle 0,$y,1440,$n[1]), (New-Object Drawing.Rectangle 0,0,1440,$n[1]), 2); $im.Dispose(); $y += $n[1] }
$b.Save("$s\tudo.png"); $d.Dispose(); $b.Dispose()
