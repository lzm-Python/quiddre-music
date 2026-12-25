using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QuiddreMusic
{
    // 简谱试听：把单声部谱面渲染成 44.1kHz / 16bit 单声道 WAV，交给 Engine 播放。
    // 自写合成器，不外挂 VST、不装 ASIO：正弦基频 + 两个泛音，起音与收尾做包络。
    public static class ScoreSynth
    {
        const int SR = 44100;

        public static double Seconds(QumScore s)
        {
            double tpb = Math.Max(1, s.TicksPerBeat);
            double secPerTick = 60.0 / (Math.Max(20, s.Tempo) * tpb);
            return s.TotalTicks * secPerTick;
        }

        // 调号里那个主音的半音偏移（相对 C）
        static int KeyOffset(string key)
        {
            if (string.IsNullOrEmpty(key)) return 0;
            for (int i = key.Length - 1; i >= 0; i--)
            {
                char c = char.ToUpper(key[i]);
                switch (c)
                {
                    case 'C': return 0;
                    case 'D': return 2;
                    case 'E': return 4;
                    case 'F': return 5;
                    case 'G': return 7;
                    case 'A': return 9;
                    case 'B': return 11;
                }
            }
            return 0;
        }

        // 简谱音级 1-7 到半音（相对主音）
        static int StepSemitone(int step)
        {
            switch (step)
            {
                case 1: return 0;
                case 2: return 2;
                case 3: return 4;
                case 4: return 5;
                case 5: return 7;
                case 6: return 9;
                case 7: return 11;
            }
            return -1;      // 0 休止
        }

        // 返回写好的 wav 路径
        public static string Render(QumScore s)
        {
            string dir = Path.Combine(Settings.Dir, "score");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "preview.wav");

            double tpb = Math.Max(1, s.TicksPerBeat);
            double secPerTick = 60.0 / (Math.Max(20, s.Tempo) * tpb);
            int keyOff = KeyOffset(s.Key);

            // 先把音展开成时间线上的一个个发音段（连音线把两段合成一段）
            var segs = new List<int[]>();        // [midi, startTick, lenTick]  midi 0 表示休止
            int cursor = 0;
            int lastMidi = 0;
            foreach (var m in s.Measures)
            {
                foreach (var n in m.Notes)
                {
                    int len = Math.Max(1, n.Ticks);
                    int semi = StepSemitone(n.Step);
                    int midi = semi < 0 ? 0 : 60 + keyOff + semi + (n.Acc == 1 ? 1 : n.Acc == 2 ? -1 : 0) + 12 * n.Oct;
                    if (n.Tie && segs.Count > 0 && lastMidi == midi && midi != 0)
                    {
                        segs[segs.Count - 1][2] += len;     // 连音：延长上一段，不重新起音
                    }
                    else
                    {
                        segs.Add(new[] { midi, cursor, len });
                        lastMidi = midi;
                    }
                    cursor += len;
                }
            }

            double total = cursor * secPerTick;
            if (total > 600) total = 600;                       // 单次试听最多 10 分钟
            int samples = Math.Max(1, (int)Math.Round(total * SR));
            var buf = new short[samples];

            foreach (var seg in segs)
            {
                int midi = seg[0];
                if (midi <= 0) continue;
                double f = 440.0 * Math.Pow(2, (midi - 69) / 12.0);
                if (f > SR / 2.2) continue;
                double start = seg[1] * secPerTick;
                double len = seg[2] * secPerTick;
                int i0 = (int)Math.Round(start * SR);
                int i1 = (int)Math.Round((start + len) * SR);
                if (i0 >= samples) continue;
                if (i1 > samples) i1 = samples;
                int n0 = i1 - i0;
                if (n0 <= 0) continue;

                double attack = Math.Min(0.008, len / 3.0);
                double release = Math.Min(0.05, len / 3.0);
                double w1 = 2 * Math.PI * f / SR, w2 = 2 * w1, w3 = 3 * w1;

                for (int i = 0; i < n0; i++)
                {
                    double tt = i / (double)SR;
                    double env;
                    if (tt < attack) env = tt / attack;
                    else if (tt > len - release) env = Math.Max(0, (len - tt) / release);
                    else env = 1.0;
                    if (env <= 0) continue;
                    double v = Math.Sin(w1 * i) + 0.32 * Math.Sin(w2 * i) + 0.1 * Math.Sin(w3 * i);
                    v = v / 1.42 * env * 0.78;
                    int idx = i0 + i;
                    double cur = buf[idx] / 32768.0 + v;
                    if (cur > 1) cur = 1; else if (cur < -1) cur = -1;
                    buf[idx] = (short)(cur * 32767);
                }
            }

            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                int dataBytes = samples * 2;
                fs.Write(Encoding.ASCII.GetBytes("RIFF"), 0, 4);
                WriteU32(fs, (uint)(36 + dataBytes));
                fs.Write(Encoding.ASCII.GetBytes("WAVEfmt "), 0, 8);
                WriteU32(fs, 16);
                WriteU16(fs, 1);            // PCM
                WriteU16(fs, 1);            // 单声道
                WriteU32(fs, SR);
                WriteU32(fs, SR * 2);       // 每秒字节
                WriteU16(fs, 2);            // 块对齐
                WriteU16(fs, 16);           // 位深
                fs.Write(Encoding.ASCII.GetBytes("data"), 0, 4);
                WriteU32(fs, (uint)dataBytes);
                var bytes = new byte[dataBytes];
                for (int i = 0; i < samples; i++)
                {
                    bytes[i * 2] = (byte)(buf[i] & 0xFF);
                    bytes[i * 2 + 1] = (byte)((buf[i] >> 8) & 0xFF);
                }
                fs.Write(bytes, 0, bytes.Length);
            }
            return path;
        }

        static void WriteU32(Stream s, uint v)
        {
            s.Write(new[] { (byte)(v & 0xFF), (byte)((v >> 8) & 0xFF), (byte)((v >> 16) & 0xFF), (byte)((v >> 24) & 0xFF) }, 0, 4);
        }

        static void WriteU16(Stream s, ushort v)
        {
            s.Write(new[] { (byte)(v & 0xFF), (byte)((v >> 8) & 0xFF) }, 0, 2);
        }
    }
}
