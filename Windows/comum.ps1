# Valores do visual que os dois scripts usam. Só mexe nesta lista, e só no seu usuário.
$lista = @(
  @('HKEY_CURRENT_USER\Control Panel\Desktop', 'AutoColorization'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM', 'AccentColor'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM', 'ColorizationColor'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM', 'ColorizationAfterglow'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Accent', 'AccentColorMenu'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Accent', 'StartColorMenu'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Accent', 'AccentPalette'),
  @('HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize', 'ColorPrevalence'),
  @('HKEY_CURRENT_USER\Control Panel\Desktop', 'WallpaperStyle'),
  @('HKEY_CURRENT_USER\Control Panel\Desktop', 'TileWallpaper'))
Add-Type 'using System; using System.Text; using System.Runtime.InteropServices; public static class Tela {
 [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern bool SystemParametersInfo(int a, int n, string s, int f);
 [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SystemParametersInfoW")] public static extern bool Le(int a, int n, StringBuilder s, int f);
 [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, string l, uint f, uint t, out IntPtr r); }'
function Fundo { $b = New-Object Text.StringBuilder 600; [void][Tela]::Le(0x73, 600, $b, 0); $b.ToString() }
function Avisa { $r = [IntPtr]::Zero; foreach ($x in 'ImmersiveColorSet', 'WindowsThemeElement') { [void][Tela]::SendMessageTimeout([IntPtr]0xffff, 0x1A, [IntPtr]0, $x, 2, 2000, [ref]$r) } }
