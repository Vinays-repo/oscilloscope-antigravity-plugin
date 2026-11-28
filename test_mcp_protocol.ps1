param(
    [string]$ExePath = "C:\Users\kaval\.gemini\config\plugins\oscilloscope-pro\bin\oscilloscope-mcp.exe",
    [string]$UiPath  = "C:\Users\kaval\.gemini\config\plugins\oscilloscope-pro\ui\oscilloscope.html"
)

$ErrorActionPreference = "Stop"
$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = $ExePath
$psi.Arguments = "--ui=`"$UiPath`""
$psi.UseShellExecute = $false
$psi.RedirectStandardInput = $true
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$psi.CreateNoWindow = $true

$proc = [System.Diagnostics.Process]::Start($psi)

function Send-Rpc($obj) {
    $line = ($obj | ConvertTo-Json -Compress -Depth 8)
    $proc.StandardInput.WriteLine($line)
    $proc.StandardInput.Flush()
    if ($null -ne $obj.id) {
        $respLine = $proc.StandardOutput.ReadLine()
        return ($respLine | ConvertFrom-Json)
    }
    return $null
}

$passed = 0
$total = 0

function Assert-Test($name, $cond, $detail) {
    $script:total++
    if ($cond) {
        $script:passed++
        Write-Host ("[PASS] " + $name + " - " + $detail) -ForegroundColor Green
    } else {
        Write-Host ("[FAIL] " + $name + " - " + $detail) -ForegroundColor Red
    }
}

try {
    $r1 = Send-Rpc @{ jsonrpc="2.0"; id=1; method="initialize"; params=@{} }
    Assert-Test "initialize" ($r1.result.serverInfo.name -eq "oscilloscope-pro-dso") ("server=" + $r1.result.serverInfo.name)

    Send-Rpc @{ jsonrpc="2.0"; method="notifications/initialized"; params=@{} } | Out-Null

    $r2 = Send-Rpc @{ jsonrpc="2.0"; id=2; method="tools/list"; params=@{} }
    Assert-Test "tools/list" ($r2.result.tools.Count -ge 5) ("tools=" + $r2.result.tools.Count)

    $r3 = Send-Rpc @{ jsonrpc="2.0"; id=3; method="resources/list"; params=@{} }
    Assert-Test "resources/list" ($r3.result.resources[0].uri -eq "ui://oscilloscope/app.html" -and $r3.result.resources[0].mimeType -eq "text/html;profile=mcp-app") ("uri=" + $r3.result.resources[0].uri)

    $r4 = Send-Rpc @{ jsonrpc="2.0"; id=4; method="resources/read"; params=@{ uri="ui://oscilloscope/app.html" } }
    $htmlLen = $r4.result.contents[0].text.Length
    Assert-Test "resources/read" ($htmlLen -gt 10000) ("htmlBytes=" + $htmlLen)

    $r5 = Send-Rpc @{ jsonrpc="2.0"; id=5; method="tools/call"; params=@{ name="open_oscilloscope"; arguments=@{ preset="biomedical" } } }
    Assert-Test "open_oscilloscope(biomedical)" ($r5.result.structuredContent.channels[0].waveform -eq "ecg") ($r5.result.content[0].text)

    $r6 = Send-Rpc @{ jsonrpc="2.0"; id=6; method="tools/call"; params=@{ name="configure_channel"; arguments=@{ channel="CH1"; waveform="sine"; freqHz=1000; ampV=2.5; coupling="DC"; probe=1 } } }
    Assert-Test "configure_channel" ($r6.result.structuredContent.channels[0].freqHz -eq 1000) ($r6.result.content[0].text)

    $r7 = Send-Rpc @{ jsonrpc="2.0"; id=7; method="tools/call"; params=@{ name="configure_trigger"; arguments=@{ mode="Normal"; type="Edge"; source="CH1"; slope="Rising"; levelV=0.5 } } }
    Assert-Test "configure_trigger" ($r7.result.structuredContent.trigger.levelV -eq 0.5) ($r7.result.content[0].text)

    $r8 = Send-Rpc @{ jsonrpc="2.0"; id=8; method="tools/call"; params=@{ name="get_measurements"; arguments=@{ channel="CH1" } } }
    Assert-Test "get_measurements" ($r8.result.structuredContent.vpp -gt 4.0) ($r8.result.content[0].text)

    $r9 = Send-Rpc @{ jsonrpc="2.0"; id=9; method="tools/call"; params=@{ name="run_fft"; arguments=@{ channel="CH1"; window="Blackman" } } }
    Assert-Test "run_fft" ($r9.result.structuredContent.fft.fftWindow -eq "Blackman") ($r9.result.content[0].text)
}
finally {
    try { $proc.StandardInput.Close() } catch {}
    if (-not $proc.HasExited) { $proc.Kill() }
}

Write-Host ("SUMMARY: " + $passed + "/" + $total + " MCP tests passed.")
if ($passed -ne $total) { exit 1 }
