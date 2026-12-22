using System;
using System.IO;
using System.Text;

namespace Sonoria.Editor
{
    internal enum Cue { Step, Leap, Land }

    internal static class MovementSound
    {
        const int Rate = 24000;
        const double Tau = 2 * Math.PI;

        // Precompute mono PCM once in the Editor. No synthesis on the audio thread.
        public static byte[] Render(Cue cue)
        {
            int samples = cue == Cue.Step ? 3600 : 8400;
            var noise = new Random(502 + (int)cue);
            using var buffer = new MemoryStream();
            using var writer = new BinaryWriter(buffer);
            void Tag(string id) => writer.Write(Encoding.ASCII.GetBytes(id));
            Tag("RIFF"); writer.Write(36 + samples*2); Tag("WAVE");
            Tag("fmt "); writer.Write(16);
            writer.Write((short)1); writer.Write((short)1);
            writer.Write(Rate); writer.Write(Rate*2);
            writer.Write((short)2); writer.Write((short)16);
            Tag("data"); writer.Write(samples*2);

            double slow = 0, fast = 0;
            for (int i = 0; i < samples; i++)
            {
                double t = (double)i / Rate;
                double white = noise.NextDouble() * 2 - 1;
                fast += (white - fast) * .53;
                slow += (white - slow) * .12;
                double grit = fast - slow;
                double v;
                if (cue == Cue.Leap)
                {
                    double bell = Math.Sin(Tau * (477*t + 320*t*t)) + .44 * Math.Sin(Tau*956*t);
                    v = bell * .22 * Math.Exp(-13*t) + 2.1 * slow * Math.Exp(-270*(t-.098)*(t-.098));
                }
                else
                {
                    double pitch = cue == Cue.Land ? 98 : 181;
                    double body = Math.Sin(Tau * (pitch*t + 1 - Math.Exp(-62*t)));
                    double crack = Math.Exp(-63*t) + .36 * Math.Exp(-125*Math.Abs(t-.029));
                    v = (.66*body + slow) * Math.Exp((cue == Cue.Step ? -40 : -22)*t) + 1.24 * grit * crack;
                }
                double envelope = Math.Min(1, i / 58.0) * Math.Min(1, (samples-1-i) / 400.0);
                writer.Write((short)(26000 * envelope * Math.Tanh(v)));
            }
            writer.Flush();
            return buffer.ToArray();
        }
    }
}
