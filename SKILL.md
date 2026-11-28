---
name: oscilloscope-pro
description: Operate the 4-channel Digital Storage Oscilloscope (DSO), FFT Spectrum Analyzer, Arbitrary Function Generator, and Protocol Decoder directly inside Antigravity.
---

# Oscilloscope Pro Skill

Use the `oscilloscope-pro_dso` MCP server tools to launch and control a full benchtop 4-channel Digital Storage Oscilloscope inside Antigravity's side pane or inline in the conversation.

## Available MCP Tools

- `open_oscilloscope`: Opens the interactive 4-channel Oscilloscope Pro UI in Antigravity's side pane (`aux_pane`) or sidebar (`global`). Optionally accepts a preset (`default`, `biomedical`, `dual_phase`, `fft_modulation`, `uart_bus`).
- `configure_channel`: Configure CH1-CH4 vertical scale (`vDiv`), offset (`offsetDiv`), coupling (`DC`/`AC`/`GND`), probe (`1X`/`10X`/`100X`), bandwidth limit (`bwLimit20MHz`), invert (`invert`), and waveform source (`waveform`, `freqHz`, `ampV`, `dcOffsetV`, `phaseDeg`).
- `configure_trigger`: Configure trigger `mode` (`Auto`/`Normal`/`Single`), `type` (`Edge`/`Pulse`/`Slope`/`Runt`), `source` (`CH1`-`CH4`), `slope` (`Rising`/`Falling`/`Either`), `levelV`, and `holdoffUs`.
- `get_measurements`: Compute and return all 20 automated hardware measurements (Vpp, Vmax, Vmin, Vavg, Vrms, Frequency, Period, Duty Cycle, Rise/Fall Time, Overshoot, Phase) plus FFT fundamental frequency, THD%, and SNR dB directly from the DSP engine.
- `run_fft`: Run a 1024-point Radix-2 FFT with selectable window (`Hann`, `Hamming`, `Blackman`, `FlatTop`, `Rectangular`) on any channel and return peak harmonics, THD, and SNR.
