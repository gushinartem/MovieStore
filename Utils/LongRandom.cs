using Bogus;

namespace MovieStore.Utils
{


    public static class SeedUtils
    {
        public static ulong Mix(ulong x)
        {
            unchecked
            {
                x += 0x9E3779B97F4A7C15;
                x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9;
                x = (x ^ (x >> 27)) * 0x94D049BB133111EB;
                return x ^ (x >> 31);
            }
        }
    }

    // inherit from default random to receive long as seed
    public class LongRandom : Random
    {
        private ulong _state;

        public LongRandom(ulong seed) => _state = seed;

        private ulong NextULong()
        {
            ulong result = SeedUtils.Mix(_state);
            unchecked { _state += 0x9E3779B97F4A7C15; }
            return result;
        }

        protected override double Sample() => (NextULong() >> 11) * (1.0 / (1UL << 53));
        public override double NextDouble() => Sample();
        public override int Next() => Next(0, int.MaxValue);
        public override int Next(int max) => Next(0, max);
        public override int Next(int min, int max) =>
            (int)(min + (long)(Sample() * ((long)max - min)));

        public override void NextBytes(byte[] buffer)
        {
            for (int i = 0; i < buffer.Length; i++)
                buffer[i] = (byte)(NextULong() >> 56);
        }
    }

    public class LongRandomizer : Randomizer
    {
        public LongRandomizer(ulong seed) => localSeed = new LongRandom(seed);
    }
}
