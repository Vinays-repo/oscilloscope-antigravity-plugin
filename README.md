# Oscilloscope Pro - Antigravity 4-Channel DSO Plugin

A full-featured 4-Channel Mixed-Domain Digital Storage Oscilloscope (DSO), Real-Time 1024-pt FFT Spectrum Analyzer, Arbitrary Function Generator (AFG), and Serial Protocol Decoder built as an Antigravity MCP App plugin (`ui://oscilloscope/app.html`) to replace a traditional benchtop oscilloscope.

## Features Replacing a Traditional Benchtop Oscilloscope

- **4 Analog Channels (CH1-CH4)**: Independent enable/disable, vertical scale (`1 mV/div` to `20 V/div`), vertical offset (`-4` to `+4 div`), input coupling (`DC`, `AC`, `GND`), probe attenuation (`1X`, `10X`, `100X`), 20 MHz bandwidth limit, and polarity invert.
- **Horizontal Timebase & Display**: `10 ns/div` to `5 s/div`, horizontal delay, `Y-T`, `X-Y` Lissajous phase portrait, `Roll` strip-chart mode, `Split Y-T + FFT`, Digital Phosphor Persistence (`Off`, `Short`, `Medium`, `Infinite`), Vectors/Dots, and one-click `AUTOSET`.
- **Hardware Trigger System**: `Auto`, `Normal`, and `Single` modes; `Edge`, `Pulse Width`, `Slope`, `Runt`, and `Video` trigger types; `Rising`/`Falling`/`Either` slope; adjustable trigger level with graticule indicator, holdoff, trigger coupling (`DC`/`AC`/`HF Reject`/`LF Reject`), and `FORCE` trigger.
- **Acquisition Modes**: `Sample`, `Peak Detect`, `Average (16x)`, and `High-Res` boxcar filtering.
- **Real-Time Math, Reference & Mask Testing**: `CH1+CH2`, `CH1-CH2`, `CH1*CH2`, `d(CH1)/dt`, `Integral(CH1)`, Reference waveform overlay, and automated Pass/Fail tolerance mask testing with live counters.
- **20 Automated Measurements & Interactive Cursors**: Vpp, Vmax, Vmin, Vrms, Vavg, Frequency, Period, Duty Cycle, +Width, Rise/Fall Time (10-90%), Overshoot, Phase, plus draggable Time (`dT`, `1/dT`) and Voltage (`dV`) cursors.
- **1024-pt Radix-2 FFT Spectrum Analyzer**: Selectable `Hann`, `Hamming`, `Blackman`, `Flat-Top`, and `Rectangular` windows with Peak Frequency, dBV, THD %, and SNR dB readout.
- **Built-in 4-Ch Arbitrary Function Generator & Hardware Mic Input**: 16 built-in waveforms (Sine, Square, Triangle, Sawtooth, Pulse, Sinc, Chirp, AM, FM, PWM, White Noise, Biomedical ECG, Biomedical PPG, UART, SPI, I2C), live WebAudio microphone/line-in capture, Serial Protocol Decoder (`UART`/`SPI`/`I2C`), and PNG/CSV export.
- **Native Antigravity MCP Server**: Zero-dependency C# (.NET) JSON-RPC 2.0 stdio server (`oscilloscope-mcp.exe`) exposing `open_oscilloscope`, `configure_channel`, `configure_trigger`, `get_measurements`, and `run_fft` tools with `aux_pane` and `global` Antigravity entrypoints.

## Build & Install in Antigravity

```powershell
# Compile the zero-dependency C# MCP server
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /optimize+ /reference:System.Web.Extensions.dll /out:bin\oscilloscope-mcp.exe src\OscilloscopeMcpServer.cs

# Run automated MCP JSON-RPC 2.0 verification suite
powershell -ExecutionPolicy Bypass -File tests\test_mcp_protocol.ps1
```

Copy the plugin directory to `~/.gemini/config/plugins/oscilloscope-pro/` to load automatically in Antigravity.

## License

MIT License. Copyright (c) 2026 Vinay Kavalipurapu.
