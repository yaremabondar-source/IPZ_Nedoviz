$ErrorActionPreference = 'Stop'
try {
  $c = New-Object Net.Sockets.TcpClient('127.0.0.1', 5055); $s = $c.GetStream()
  $b = [Text.Encoding]::UTF8.GetBytes('{"command":"ping"}' + [char]10); $s.Write($b, 0, $b.Length)
  $r = New-Object IO.StreamReader($s, [Text.Encoding]::UTF8); $r.ReadToEnd(); $c.Close()
} catch { Write-Host 'Server is not running. Start it first: Ctrl+Shift+B' }
