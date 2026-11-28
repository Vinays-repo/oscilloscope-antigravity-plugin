using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace OscilloscopeMcp
{
    public class ChannelState
    {
        public string id;
        public bool enabled;
        public double vDiv;
        public double offsetDiv;
        public string coupling;   // DC, AC, GND
        public int probe;         // 1, 10, 100
        public bool bwLimit20MHz;
        public bool invert;
        public double deskewUs;
        public string waveform;   // sine, square, triangle, sawtooth, pulse, sinc, chirp, am, fm, pwm, noise, ecg, ppg, uart, spi, i2c
        public double freqHz;
        public double ampV;
        public double dcOffsetV;
        public double phaseDeg;
        public double dutyPct;
    }

    public class TriggerState
    {
        public string mode;       // Auto, Normal, Single
        public string type;       // Edge, Pulse, Slope, Runt, Video
        public string source;     // CH1, CH2, CH3, CH4, EXT, LINE
        public string slope;      // Rising, Falling, Either
        public double levelV;
        public double holdoffUs;
        public string coupling;   // DC, AC, HFReject, LFReject
    }

    public class ScopeState
    {
        public bool running = true;
        public double timebaseSecDiv = 0.0005; // 500 us/div
        public double horizPosDiv = 0.0;
        public string displayMode = "YT";      // YT, XY, ROLL, FFT
        public string acqMode = "Sample";      // Sample, PeakDetect, Average, HighRes
        public string persistence = "Off";
        public string mathOp = "OFF";
        public bool fftEnabled = false;
        public string fftWindow = "Hann";
        public string fftSource = "CH1";
        public string protocolMode = "OFF";
        public TriggerState trigger = new TriggerState
        {
            mode = "Auto",
            type = "Edge",
            source = "CH1",
            slope = "Rising",
            levelV = 0.0,
            holdoffUs = 10.0,
            coupling = "DC"
        };
        public List<ChannelState> channels = new List<ChannelState>
        {
            new ChannelState { id="CH1", enabled=true,  vDiv=1.0, offsetDiv= 1.2, coupling="DC", probe=1,  bwLimit20MHz=false, invert=false, deskewUs=0, waveform="sine",   freqHz=1000, ampV=2.0, dcOffsetV=0.0, phaseDeg=0,  dutyPct=50 },
            new ChannelState { id="CH2", enabled=true,  vDiv=1.0, offsetDiv=-1.2, coupling="DC", probe=1,  bwLimit20MHz=false, invert=false, deskewUs=0, waveform="square", freqHz=1000, ampV=1.6, dcOffsetV=0.0, phaseDeg=45, dutyPct=50 },
            new ChannelState { id="CH3", enabled=false, vDiv=1.0, offsetDiv= 0.0, coupling="DC", probe=10, bwLimit20MHz=false, invert=false, deskewUs=0, waveform="ecg",    freqHz=1.2,  ampV=1.5, dcOffsetV=0.0, phaseDeg=0,  dutyPct=50 },
            new ChannelState { id="CH4", enabled=false, vDiv=2.0, offsetDiv=-2.0, coupling="DC", probe=1,  bwLimit20MHz=false, invert=false, deskewUs=0, waveform="uart",   freqHz=1200, ampV=3.3, dcOffsetV=0.0, phaseDeg=0,  dutyPct=50 }
        };
    }

    class Program
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 20 * 1024 * 1024 };
        private static readonly ScopeState State = new ScopeState();
        private static string UiHtmlPath = "";
        private const string APP_URI = "ui://oscilloscope/app.html";

        static void Main(string[] args)
        {
            Console.InputEncoding = new UTF8Encoding(false);
            Console.OutputEncoding = new UTF8Encoding(false);

            foreach (var arg in args)
            {
                if (arg.StartsWith("--ui=", StringComparison.OrdinalIgnoreCase))
                    UiHtmlPath = arg.Substring(5).Trim('"');
            }
            if (string.IsNullOrEmpty(UiHtmlPath))
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                UiHtmlPath = Path.GetFullPath(Path.Combine(exeDir, "..", "ui", "oscilloscope.html"));
            }

            string line;
            while ((line = Console.In.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.Length == 0) continue;
                try
                {
                    var req = Json.Deserialize<Dictionary<string, object>>(line);
                    if (req == null) continue;
                    string method = req.ContainsKey("method") && req["method"] != null ? req["method"].ToString() : "";
                    object id = req.ContainsKey("id") ? req["id"] : null;
                    var p = req.ContainsKey("params") ? req["params"] as Dictionary<string, object> : null;

                    if (method == "notifications/initialized" || id == null)
                    {
                        continue; // notification, no response required
                    }

                    object result = null;
                    Dictionary<string, object> error = null;

                    try
                    {
                        switch (method)
                        {
                            case "initialize":
                                result = HandleInitialize();
                                break;
                            case "ping":
                                result = new Dictionary<string, object>();
                                break;
                            case "tools/list":
                                result = HandleToolsList();
                                break;
                            case "tools/call":
                                result = HandleToolsCall(p);
                                break;
                            case "resources/list":
                                result = HandleResourcesList();
                                break;
                            case "resources/read":
                                result = HandleResourcesRead(p);
                                break;
                            default:
                                error = new Dictionary<string, object> { { "code", -32601 }, { "message", "Method not found: " + method } };
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        error = new Dictionary<string, object> { { "code", -32603 }, { "message", ex.Message } };
                    }

                    var resp = new Dictionary<string, object>
                    {
                        { "jsonrpc", "2.0" },
                        { "id", id }
                    };
                    if (error != null) resp["error"] = error;
                    else resp["result"] = result;

                    Console.Out.WriteLine(Json.Serialize(resp));
                    Console.Out.Flush();
                }
                catch (Exception ex)
                {
                    var errResp = new Dictionary<string, object>
                    {
                        { "jsonrpc", "2.0" },
                        { "id", null },
                        { "error", new Dictionary<string, object> { { "code", -32700 }, { "message", "Parse error: " + ex.Message } } }
                    };
                    Console.Out.WriteLine(Json.Serialize(errResp));
                    Console.Out.Flush();
                }
            }
        }

        static Dictionary<string, object> HandleInitialize()
        {
            return new Dictionary<string, object>
            {
                { "protocolVersion", "2025-03-26" },
                { "capabilities", new Dictionary<string, object>
                    {
                        { "tools", new Dictionary<string, object> { { "listChanged", false } } },
                        { "resources", new Dictionary<string, object> { { "subscribe", false }, { "listChanged", false } } }
                    }
                },
                { "serverInfo", new Dictionary<string, object>
                    {
                        { "name", "oscilloscope-pro-dso" },
                        { "version", "1.0.0" }
                    }
                }
            };
        }

        static Dictionary<string, object> HandleResourcesList()
        {
            return new Dictionary<string, object>
            {
                { "resources", new object[]
                    {
                        new Dictionary<string, object>
                        {
                            { "uri", APP_URI },
                            { "name", "Oscilloscope Pro 4-Ch DSO" },
                            { "description", "Interactive 4-Channel Digital Storage Oscilloscope, FFT Spectrum Analyzer, Function Generator, and Protocol Decoder." },
                            { "mimeType", "text/html;profile=mcp-app" },
                            { "_meta", new Dictionary<string, object>
                                {
                                    { "ui", new Dictionary<string, object> { { "prefersBorder", false } } }
                                }
                            }
                        }
                    }
                }
            };
        }

        static Dictionary<string, object> HandleResourcesRead(Dictionary<string, object> p)
        {
            string uri = p != null && p.ContainsKey("uri") && p["uri"] != null ? p["uri"].ToString() : APP_URI;
            if (uri != APP_URI) throw new Exception("Unknown resource URI: " + uri);
            string html = File.Exists(UiHtmlPath)
                ? File.ReadAllText(UiHtmlPath, Encoding.UTF8)
                : "<html><body><h1>Oscilloscope UI not found at " + UiHtmlPath + "</h1></body></html>";

            return new Dictionary<string, object>
            {
                { "contents", new object[]
                    {
                        new Dictionary<string, object>
                        {
                            { "uri", APP_URI },
                            { "mimeType", "text/html;profile=mcp-app" },
                            { "text", html },
                            { "_meta", new Dictionary<string, object>
                                {
                                    { "ui", new Dictionary<string, object> { { "prefersBorder", false } } }
                                }
                            }
                        }
                    }
                }
            };
        }

        static Dictionary<string, object> HandleToolsList()
        {
            var paneMeta = new Dictionary<string, object>
            {
                { "ui", new Dictionary<string, object> { { "resourceUri", APP_URI } } },
                { "com.google.antigravity/ui", new Dictionary<string, object>
                    {
                        { "entrypoints", new object[]
                            {
                                new Dictionary<string, object> { { "type", "aux_pane" }, { "title", "Oscilloscope Pro" } },
                                new Dictionary<string, object> { { "type", "global" }, { "title", "Oscilloscope Pro" } }
                            }
                        }
                    }
                }
            };

            var inlineMeta = new Dictionary<string, object>
            {
                { "ui", new Dictionary<string, object> { { "resourceUri", APP_URI } } }
            };

            var appOnlyMeta = new Dictionary<string, object>
            {
                { "ui", new Dictionary<string, object> { { "visibility", new[] { "app" } } } }
            };

            return new Dictionary<string, object>
            {
                { "tools", new object[]
                    {
                        new Dictionary<string, object>
                        {
                            { "name", "open_oscilloscope" },
                            { "title", "Oscilloscope Pro" },
                            { "description", "Open the 4-channel Digital Storage Oscilloscope, FFT Spectrum Analyzer, Function Generator, and Serial Protocol Decoder. Optional preset: default, biomedical, dual_phase, fft_modulation, uart_bus." },
                            { "inputSchema", new Dictionary<string, object>
                                {
                                    { "type", "object" },
                                    { "properties", new Dictionary<string, object>
                                        {
                                            { "preset", new Dictionary<string, object> { { "type", "string" }, { "description", "Optional preset: default, biomedical, dual_phase, fft_modulation, uart_bus" } } }
                                        }
                                    }
                                }
                            },
                            { "_meta", paneMeta }
                        },
                        new Dictionary<string, object>
                        {
                            { "name", "configure_channel" },
                            { "title", "Configure Oscilloscope Channel" },
                            { "description", "Configure vertical scale, coupling, probe attenuation, bandwidth limit, invert, and waveform generator settings for CH1-CH4." },
                            { "inputSchema", new Dictionary<string, object>
                                {
                                    { "type", "object" },
                                    { "properties", new Dictionary<string, object>
                                        {
                                            { "channel", new Dictionary<string, object> { { "type", "string" }, { "description", "CH1, CH2, CH3, or CH4" } } },
                                            { "enabled", new Dictionary<string, object> { { "type", "boolean" } } },
                                            { "vDiv", new Dictionary<string, object> { { "type", "number" } } },
                                            { "coupling", new Dictionary<string, object> { { "type", "string" }, { "description", "DC, AC, or GND" } } },
                                            { "probe", new Dictionary<string, object> { { "type", "integer" }, { "description", "1, 10, or 100" } } },
                                            { "waveform", new Dictionary<string, object> { { "type", "string" }, { "description", "sine, square, triangle, sawtooth, pulse, sinc, chirp, am, fm, pwm, noise, ecg, ppg, uart, spi, i2c" } } },
                                            { "freqHz", new Dictionary<string, object> { { "type", "number" } } },
                                            { "ampV", new Dictionary<string, object> { { "type", "number" } } },
                                            { "phaseDeg", new Dictionary<string, object> { { "type", "number" } } }
                                        }
                                    },
                                    { "required", new[] { "channel" } }
                                }
                            },
                            { "_meta", inlineMeta }
                        },
                        new Dictionary<string, object>
                        {
                            { "name", "configure_trigger" },
                            { "title", "Configure Trigger System" },
                            { "description", "Configure oscilloscope trigger mode (Auto/Normal/Single), type (Edge/Pulse/Slope/Runt/Video), source (CH1-CH4), slope (Rising/Falling/Either), and levelV." },
                            { "inputSchema", new Dictionary<string, object>
                                {
                                    { "type", "object" },
                                    { "properties", new Dictionary<string, object>
                                        {
                                            { "mode", new Dictionary<string, object> { { "type", "string" } } },
                                            { "type", new Dictionary<string, object> { { "type", "string" } } },
                                            { "source", new Dictionary<string, object> { { "type", "string" } } },
                                            { "slope", new Dictionary<string, object> { { "type", "string" } } },
                                            { "levelV", new Dictionary<string, object> { { "type", "number" } } }
                                        }
                                    }
                                }
                            },
                            { "_meta", inlineMeta }
                        },
                        new Dictionary<string, object>
                        {
                            { "name", "get_measurements" },
                            { "title", "Get Automated Oscilloscope Measurements" },
                            { "description", "Compute all automated hardware measurements (Vpp, Vmax, Vmin, Vavg, Vrms, Frequency, Period, Duty Cycle, Rise Time, Fall Time, Overshoot) and FFT THD/SNR for a channel." },
                            { "inputSchema", new Dictionary<string, object>
                                {
                                    { "type", "object" },
                                    { "properties", new Dictionary<string, object>
                                        {
                                            { "channel", new Dictionary<string, object> { { "type", "string" }, { "description", "CH1, CH2, CH3, or CH4 (default CH1)" } } }
                                        }
                                    }
                                }
                            }
                        },
                        new Dictionary<string, object>
                        {
                            { "name", "run_fft" },
                            { "title", "Run FFT Spectrum Analysis" },
                            { "description", "Execute a 1024-point Radix-2 FFT on the selected channel with Hann, Hamming, Blackman, FlatTop, or Rectangular window and return peak frequency, harmonics, THD %, and SNR dB." },
                            { "inputSchema", new Dictionary<string, object>
                                {
                                    { "type", "object" },
                                    { "properties", new Dictionary<string, object>
                                        {
                                            { "channel", new Dictionary<string, object> { { "type", "string" } } },
                                            { "window", new Dictionary<string, object> { { "type", "string" }, { "description", "Hann, Hamming, Blackman, FlatTop, or Rectangular" } } }
                                        }
                                    }
                                }
                            },
                            { "_meta", inlineMeta }
                        },
                        new Dictionary<string, object>
                        {
                            { "name", "app_sync_state" },
                            { "title", "Sync UI State" },
                            { "description", "App-only state synchronization tool." },
                            { "inputSchema", new Dictionary<string, object> { { "type", "object" } } },
                            { "_meta", appOnlyMeta }
                        }
                    }
                }
            };
        }

        static void ApplyPreset(string preset)
        {
            if (string.IsNullOrEmpty(preset)) return;
            switch (preset.ToLowerInvariant())
            {
                case "biomedical":
                    State.timebaseSecDiv = 0.2;
                    State.displayMode = "YT";
                    State.channels[0].enabled = true; State.channels[0].waveform = "ecg"; State.channels[0].freqHz = 1.2; State.channels[0].ampV = 1.4; State.channels[0].vDiv = 0.5; State.channels[0].offsetDiv = 1.5;
                    State.channels[1].enabled = true; State.channels[1].waveform = "ppg"; State.channels[1].freqHz = 1.2; State.channels[1].ampV = 1.0; State.channels[1].vDiv = 0.5; State.channels[1].offsetDiv = -1.5;
                    State.channels[2].enabled = false; State.channels[3].enabled = false;
                    State.trigger.source = "CH1"; State.trigger.levelV = 0.6;
                    break;
                case "dual_phase":
                    State.timebaseSecDiv = 0.0005;
                    State.displayMode = "XY";
                    State.channels[0].enabled = true; State.channels[0].waveform = "sine"; State.channels[0].freqHz = 1000; State.channels[0].ampV = 2.0; State.channels[0].phaseDeg = 0;
                    State.channels[1].enabled = true; State.channels[1].waveform = "sine"; State.channels[1].freqHz = 1000; State.channels[1].ampV = 2.0; State.channels[1].phaseDeg = 90;
                    break;
                case "fft_modulation":
                    State.timebaseSecDiv = 0.001;
                    State.displayMode = "FFT";
                    State.fftEnabled = true;
                    State.channels[0].enabled = true; State.channels[0].waveform = "am"; State.channels[0].freqHz = 2000; State.channels[0].ampV = 2.5;
                    State.channels[1].enabled = false;
                    break;
                case "uart_bus":
                    State.timebaseSecDiv = 0.0005;
                    State.displayMode = "YT";
                    State.protocolMode = "UART";
                    State.channels[0].enabled = true; State.channels[0].waveform = "uart"; State.channels[0].freqHz = 1200; State.channels[0].ampV = 3.3; State.channels[0].vDiv = 1.0; State.channels[0].offsetDiv = 0.0;
                    State.channels[1].enabled = true; State.channels[1].waveform = "spi"; State.channels[1].freqHz = 2400; State.channels[1].ampV = 3.3; State.channels[1].vDiv = 1.0; State.channels[1].offsetDiv = -2.2;
                    break;
            }
        }

        static double SampleWaveform(ChannelState ch, double t)
        {
            if (ch.coupling == "GND") return 0.0;
            double f = Math.Max(0.1, ch.freqHz);
            double phi = 2.0 * Math.PI * f * t + (ch.phaseDeg * Math.PI / 180.0);
            double cyc = ((f * t + ch.phaseDeg / 360.0) % 1.0 + 1.0) % 1.0;
            double v = 0.0;
            switch ((ch.waveform ?? "sine").ToLowerInvariant())
            {
                case "sine": v = Math.Sin(phi); break;
                case "square": v = cyc < (ch.dutyPct / 100.0) ? 1.0 : -1.0; break;
                case "triangle": v = 2.0 * Math.Abs(2.0 * cyc - 1.0) - 1.0; break;
                case "sawtooth": v = 2.0 * cyc - 1.0; break;
                case "pulse": v = cyc < 0.15 ? 1.0 : -0.2; break;
                case "am": v = (1.0 + 0.6 * Math.Sin(2.0 * Math.PI * (f * 0.12) * t)) * Math.Sin(phi) * 0.65; break;
                case "fm": v = Math.Sin(phi + 3.0 * Math.Sin(2.0 * Math.PI * (f * 0.1) * t)); break;
                case "ecg":
                    v = 0.15 * Math.Exp(-Math.Pow((cyc - 0.18) / 0.03, 2))
                      - 0.14 * Math.Exp(-Math.Pow((cyc - 0.28) / 0.012, 2))
                      + 1.15 * Math.Exp(-Math.Pow((cyc - 0.30) / 0.014, 2))
                      - 0.25 * Math.Exp(-Math.Pow((cyc - 0.325) / 0.014, 2))
                      + 0.32 * Math.Exp(-Math.Pow((cyc - 0.52) / 0.055, 2));
                    break;
                case "ppg":
                    v = 0.85 * Math.Exp(-Math.Pow((cyc - 0.36) / 0.08, 2))
                      + 0.42 * Math.Exp(-Math.Pow((cyc - 0.56) / 0.12, 2)) - 0.2;
                    break;
                default: v = Math.Sin(phi); break;
            }
            double val = v * ch.ampV + (ch.coupling == "AC" ? 0.0 : ch.dcOffsetV);
            if (ch.invert) val = -val;
            return val * ch.probe;
        }

        static Dictionary<string, object> ComputeChannelMetrics(ChannelState ch, string windowName)
        {
            int N = 1024;
            double totalTime = Math.Max(1e-6, State.timebaseSecDiv * 10.0);
            double dt = totalTime / N;
            double fs = 1.0 / dt;
            double[] samples = new double[N];
            double minV = double.MaxValue, maxV = double.MinValue, sum = 0, sumSq = 0;

            for (int i = 0; i < N; i++)
            {
                double v = SampleWaveform(ch, i * dt);
                samples[i] = v;
                if (v < minV) minV = v;
                if (v > maxV) maxV = v;
                sum += v;
                sumSq += v * v;
            }
            double vAvg = sum / N;
            double vRms = Math.Sqrt(sumSq / N);
            double vPp = maxV - minV;
            double mid = (maxV + minV) * 0.5;
            int highCount = 0;
            List<int> risingCross = new List<int>();
            for (int i = 1; i < N; i++)
            {
                if (samples[i] >= mid) highCount++;
                if (samples[i - 1] < mid && samples[i] >= mid) risingCross.Add(i);
            }
            double estFreq = ch.freqHz;
            if (risingCross.Count >= 2)
            {
                double avgPeriodSamples = (double)(risingCross[risingCross.Count - 1] - risingCross[0]) / (risingCross.Count - 1);
                estFreq = fs / Math.Max(1.0, avgPeriodSamples);
            }
            double dutyPct = (highCount * 100.0) / N;

            // Simple Radix-2 FFT
            double[] re = new double[N];
            double[] im = new double[N];
            for (int i = 0; i < N; i++)
            {
                double w = 1.0;
                string wn = (windowName ?? "Hann").ToLowerInvariant();
                if (wn == "hann") w = 0.5 * (1.0 - Math.Cos(2.0 * Math.PI * i / (N - 1)));
                else if (wn == "hamming") w = 0.54 - 0.46 * Math.Cos(2.0 * Math.PI * i / (N - 1));
                else if (wn == "blackman") w = 0.42 - 0.5 * Math.Cos(2.0 * Math.PI * i / (N - 1)) + 0.08 * Math.Cos(4.0 * Math.PI * i / (N - 1));
                re[i] = (samples[i] - vAvg) * w;
            }
            FftInPlace(re, im);

            int peakBin = 1;
            double peakMag = 0;
            double totalPower = 0;
            for (int k = 1; k < N / 2; k++)
            {
                double mag = Math.Sqrt(re[k] * re[k] + im[k] * im[k]) * 2.0 / N;
                totalPower += mag * mag;
                if (mag > peakMag) { peakMag = mag; peakBin = k; }
            }
            double fundFreq = peakBin * fs / N;
            double fundPower = peakMag * peakMag;
            double noiseDistPower = Math.Max(1e-12, totalPower - fundPower);
            double snrDb = 10.0 * Math.Log10(Math.Max(1e-12, fundPower) / noiseDistPower);
            double thdPct = Math.Sqrt(noiseDistPower / Math.Max(1e-12, fundPower)) * 100.0;

            return new Dictionary<string, object>
            {
                { "channel", ch.id },
                { "waveform", ch.waveform },
                { "vpp", Math.Round(vPp, 4) },
                { "vmax", Math.Round(maxV, 4) },
                { "vmin", Math.Round(minV, 4) },
                { "vavg", Math.Round(vAvg, 4) },
                { "vrms", Math.Round(vRms, 4) },
                { "frequencyHz", Math.Round(estFreq, 2) },
                { "periodMs", Math.Round(1000.0 / Math.Max(0.001, estFreq), 4) },
                { "dutyCyclePct", Math.Round(dutyPct, 2) },
                { "fftWindow", windowName ?? "Hann" },
                { "fftPeakHz", Math.Round(fundFreq, 2) },
                { "fftPeakDbv", Math.Round(20.0 * Math.Log10(Math.Max(1e-6, peakMag)), 2) },
                { "thdPct", Math.Round(Math.Min(100.0, thdPct), 2) },
                { "snrDb", Math.Round(snrDb, 2) }
            };
        }

        static void FftInPlace(double[] re, double[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j)
                {
                    double tr = re[i]; re[i] = re[j]; re[j] = tr;
                    double ti = im[i]; im[i] = im[j]; im[j] = ti;
                }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -2.0 * Math.PI / len;
                double wlenR = Math.Cos(ang), wlenI = Math.Sin(ang);
                for (int i = 0; i < n; i += len)
                {
                    double wR = 1.0, wI = 0.0;
                    for (int j = 0; j < len / 2; j++)
                    {
                        double uR = re[i + j], uI = im[i + j];
                        double vR = re[i + j + len / 2] * wR - im[i + j + len / 2] * wI;
                        double vI = re[i + j + len / 2] * wI + im[i + j + len / 2] * wR;
                        re[i + j] = uR + vR; im[i + j] = uI + vI;
                        re[i + j + len / 2] = uR - vR; im[i + j + len / 2] = uI - vI;
                        double nxtR = wR * wlenR - wI * wlenI;
                        wI = wR * wlenI + wI * wlenR;
                        wR = nxtR;
                    }
                }
            }
        }

        static ChannelState FindChannel(string chId)
        {
            string target = string.IsNullOrEmpty(chId) ? "CH1" : chId.ToUpperInvariant();
            foreach (var c in State.channels) if (c.id == target) return c;
            return State.channels[0];
        }

        static Dictionary<string, object> HandleToolsCall(Dictionary<string, object> p)
        {
            string name = p != null && p.ContainsKey("name") ? p["name"].ToString() : "";
            var args = p != null && p.ContainsKey("arguments") ? p["arguments"] as Dictionary<string, object> : new Dictionary<string, object>();
            if (args == null) args = new Dictionary<string, object>();

            string summary = "";
            object structured = State;

            switch (name)
            {
                case "open_oscilloscope":
                    if (args.ContainsKey("preset") && args["preset"] != null) ApplyPreset(args["preset"].ToString());
                    summary = "Oscilloscope Pro (4-Ch DSO) opened. Active channels: CH1 (" + State.channels[0].waveform + " " + State.channels[0].freqHz + " Hz), CH2 (" + State.channels[1].waveform + " " + State.channels[1].freqHz + " Hz). Timebase: " + State.timebaseSecDiv + " s/div.";
                    break;

                case "configure_channel":
                    var ch = FindChannel(args.ContainsKey("channel") ? args["channel"].ToString() : "CH1");
                    if (args.ContainsKey("enabled")) ch.enabled = Convert.ToBoolean(args["enabled"]);
                    if (args.ContainsKey("vDiv")) ch.vDiv = Convert.ToDouble(args["vDiv"]);
                    if (args.ContainsKey("coupling")) ch.coupling = args["coupling"].ToString();
                    if (args.ContainsKey("probe")) ch.probe = Convert.ToInt32(args["probe"]);
                    if (args.ContainsKey("waveform")) ch.waveform = args["waveform"].ToString();
                    if (args.ContainsKey("freqHz"))
                    {
                        ch.freqHz = Convert.ToDouble(args["freqHz"]);
                        if (ch.freqHz > 0) State.timebaseSecDiv = 0.25 / ch.freqHz;
                    }
                    if (args.ContainsKey("ampV")) ch.ampV = Convert.ToDouble(args["ampV"]);
                    if (args.ContainsKey("phaseDeg")) ch.phaseDeg = Convert.ToDouble(args["phaseDeg"]);
                    summary = "Configured " + ch.id + ": enabled=" + ch.enabled + ", waveform=" + ch.waveform + ", freq=" + ch.freqHz + " Hz, amp=" + ch.ampV + " V, vDiv=" + ch.vDiv + " V/div, coupling=" + ch.coupling + ".";
                    break;

                case "configure_trigger":
                    if (args.ContainsKey("mode")) State.trigger.mode = args["mode"].ToString();
                    if (args.ContainsKey("type")) State.trigger.type = args["type"].ToString();
                    if (args.ContainsKey("source")) State.trigger.source = args["source"].ToString();
                    if (args.ContainsKey("slope")) State.trigger.slope = args["slope"].ToString();
                    if (args.ContainsKey("levelV")) State.trigger.levelV = Convert.ToDouble(args["levelV"]);
                    summary = "Trigger configured: " + State.trigger.mode + " " + State.trigger.type + " on " + State.trigger.source + " (" + State.trigger.slope + " @ " + State.trigger.levelV + " V).";
                    break;

                case "get_measurements":
                    var mCh = FindChannel(args.ContainsKey("channel") ? args["channel"].ToString() : "CH1");
                    var metrics = ComputeChannelMetrics(mCh, State.fftWindow);
                    structured = metrics;
                    summary = mCh.id + " Measurements: Vpp=" + metrics["vpp"] + " V, Vrms=" + metrics["vrms"] + " V, Freq=" + metrics["frequencyHz"] + " Hz, Duty=" + metrics["dutyCyclePct"] + "%, THD=" + metrics["thdPct"] + "%, SNR=" + metrics["snrDb"] + " dB.";
                    break;

                case "run_fft":
                    var fCh = FindChannel(args.ContainsKey("channel") ? args["channel"].ToString() : "CH1");
                    string win = args.ContainsKey("window") && args["window"] != null ? args["window"].ToString() : State.fftWindow;
                    State.fftEnabled = true;
                    State.displayMode = "FFT";
                    State.fftSource = fCh.id;
                    State.fftWindow = win;
                    var fftRes = ComputeChannelMetrics(fCh, win);
                    structured = new Dictionary<string, object> { { "state", State }, { "fft", fftRes } };
                    summary = "FFT (" + win + " window) on " + fCh.id + ": Peak=" + fftRes["fftPeakHz"] + " Hz (" + fftRes["fftPeakDbv"] + " dBV), THD=" + fftRes["thdPct"] + "%, SNR=" + fftRes["snrDb"] + " dB.";
                    break;

                case "app_sync_state":
                    summary = "State synced.";
                    break;

                default:
                    throw new Exception("Unknown tool: " + name);
            }

            return new Dictionary<string, object>
            {
                { "content", new object[] { new Dictionary<string, object> { { "type", "text" }, { "text", summary } } } },
                { "structuredContent", structured }
            };
        }
    }
}
