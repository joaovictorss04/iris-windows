Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$f = foreach ($i in @('Vermelha','Crimson',200), @('Verde','SeaGreen',320), @('Azul','RoyalBlue',440), @('Amarela','Gold',560)) { $x = New-Object Windows.Forms.Form; $x.Text = "Janela $($i[0])"; $x.BackColor = $i[1]; $x.StartPosition = 'Manual'; $x.Left = 900 + ($i[2] / 4); $x.Top = $i[2]; $x.Width = 640; $x.Height = 380; $x }
$x = New-Object Windows.Forms.Form; $x.Show(); $x.Close()
$f[3].WindowState = 'Minimized'; $f | ForEach-Object { $_.Show() }; $t = New-Object Windows.Forms.Timer; $t.Interval = 240000; $t.Add_Tick({ [Windows.Forms.Application]::Exit() }); $t.Start(); [Windows.Forms.Application]::Run()
