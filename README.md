# Oscilloscope Pro - Universal HTML5 4-Channel DSO & Web Plugin

A full-featured 4-Channel Mixed-Domain Digital Storage Oscilloscope (DSO), Real-Time 1024-pt FFT Spectrum Analyzer, Arbitrary Function Generator (AFG), and Serial Protocol Decoder that **runs natively on ANY computer (Windows, macOS, Linux) in any browser** as a standalone HTML5 application or drop-in HTML/JS web plugin, with optional Antigravity MCP App integration.

## Quick Start (Any Computer - Zero Installation)

1. **Standalone App**: Download or clone this repository and double-click `index.html` in Chrome, Edge, Firefox, or Safari. Works 100% offline with zero external dependencies.
2. **Embeddable HTML Plugin**: Drop `index.html` and `oscilloscope-plugin.js` into any web project:
   ```html
   <div data-oscilloscope-plugin data-height="700px"></div>
   <script src="oscilloscope-plugin.js"></script>
   ```
   Or mount programmatically:
   ```js
   OscilloscopeProPlugin.mount('#scope-container', { src: './index.html', height: '720px' });
   ```

## Features Replacing a Traditional Benchtop Oscilloscope

- **4 Analog Channels (CH1-CH4)**: Independent enable/disable, vertical scale (`1 mV/div` to `20 V/div`), vertical offset (`-4` to `+4 div`), input coupling (`DC`, `AC`, `GND`), probe attenuation (`1X`, `10X`, `100X`), 20 MHz bandwidth limit, and polarity invert.
- **Horizontal Timebase & Display**: `10 ns/div` to `5 s/div`, horizontal delay, `Y-T`, `X-Y` Lissajous phase portrait, `Roll` strip-chart mode, `Split Y-T + FFT`, Digital Phosphor Persistence (`Off`, `Short`, `Medium`, `Infinite`), Vectors/Dots, and one-click `AUTOSET`.
- **Hardware Trigger System**: `Auto`, `Normal`, and `Single` modes; `Edge`, `Pulse Width`, `Slope`, `Runt`, and `Video` trigger types; `Rising`/`Falling`/`Either` slope; adjustable trigger level with graticule indicator, holdoff, trigger coupling (`DC`/`AC`/`HF Reject`/`LF Reject`), and `FORCE` trigger.
- **Acquisition Modes**: `Sample`, `Peak Detect`, `Average (16x)`, and `High-Res` boxcar filtering.
- **Real-Time Math, Reference & Mask Testing**: `CH1+CH2`, `CH1-CH2`, `CH1*CH2`, `d(CH1)/dt`, `Integral(CH1)`, Reference waveform overlay, and automated Pass/Fail tolerance mask testing with live counters.
- **20 Automated Measurements & Interactive Cursors**: Vpp, Vmax, Vmin, Vrms, Vavg, Frequency, Period, Duty Cycle, +Width, Rise/Fall Time (10-90%), Overshoot, Phase, plus draggable Time (`dT`, `1/dT`) and Voltage (`dV`) cursors.
- **1024-pt Radix-2 FFT Spectrum Analyzer**: Selectable `Hann`, `Hamming`, `Blackman`, `Flat-Top`, and `Rectangular` windows with Peak Frequency, dBV, THD %, and SNR dB readout.
- **Built-in 4-Ch Arbitrary Function Generator & Live Soundcard/Mic Input**: 16 built-in waveforms (Sine, Square, Triangle, Sawtooth, Pulse, Sinc, Chirp, AM, FM, PWM, White Noise, Biomedical ECG, Biomedical PPG, UART, SPI, I2C), live WebAudio microphone/line-in hardware capture, Serial Protocol Decoder (`UART`/`SPI`/`I2C`), and PNG/CSV export.

## Optional: Antigravity MCP Plugin Support

Also includes `plugin.json`, `mcp_config.json`, `OscilloscopeMcpServer.cs`, `SKILL.md`, and `test_mcp_protocol.ps1` for optional native Antigravity side-pane integration.

## License

MIT License. Copyright (c) 2026 Vinay Kavalipurapu.
