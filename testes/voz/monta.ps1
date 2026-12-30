param($d)
$fw='C:\Windows\Microsoft.NET\Framework64\v4.0.30319'; $wm='C:\Windows\System32\WinMetadata'
& "$fw\csc.exe" /nologo /platform:x64 "/out:$d\compila.exe" "/r:$fw\System.Runtime.dll" "/r:$fw\System.Core.dll" "/r:$fw\System.Runtime.InteropServices.WindowsRuntime.dll" "/r:$wm\Windows.Foundation.winmd" "/r:$wm\Windows.Media.winmd" "/r:$wm\Windows.Storage.winmd" "/r:$wm\Windows.Globalization.winmd" "$d\compila.cs"
