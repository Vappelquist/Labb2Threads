using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Labb2Threads
{
    internal class Car
    {
        public string Name{ get; set; }
        public int Speed { get; set; }
        public double TimeForKm { get; set; }
        public double AreaCovered { get; set; }
        public int RandomEvent { get; set; }
        public string EventDesc { get; set; }
        public double ExtraTime { get; set; }
        public TimeSpan FinishedAt { get; set; }

        public Car(string name, int speed)
        {
            Name = name;
            Speed = speed;
            TimeForKm = speed / 60.0;
            AreaCovered = 0;
        }
    }
}
