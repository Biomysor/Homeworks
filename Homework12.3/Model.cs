namespace Homework12._3
{
    class Model
    {
        public int Seconds { get; private set; } = 0;

        public void Increment()
        {
            Seconds++;
        }

        public void Reset()
        {
            Seconds = 0;
        }

        public string GetTime()
        {
            TimeSpan ts = TimeSpan.FromSeconds(Seconds);
            return ts.ToString(@"hh\:mm\:ss");
        }
    }
}
