using System.Diagnostics;

namespace Labb2Threads
{
    internal class Race
    {
        public bool raceFinished = false;
        public List<Car> Podium = new List<Car>();
        public void StartRace()
        {
            Car car1 = new Car("Car 1", 120);
            Thread raceOneThread = new Thread(() => ActiveRace(car1));

            Car car2 = new Car("Car 2", 120);
            Thread raceTwoThread = new Thread(() => ActiveRace(car2));

            Car car3 = new Car("Car 3", 120);
            Thread raceThreeThread = new Thread(() => ActiveRace(car3));

            Thread timerThread = new Thread(() => Timer(car1, car2, car3));
            Thread hudThread = new Thread(() => HUD(car1, car2, car3));
            timerThread.Start();
            hudThread.Start();
            raceOneThread.Start();
            raceTwoThread.Start();
            raceThreeThread.Start();

            raceOneThread.Join();
            raceTwoThread.Join();
            raceThreeThread.Join();
            Console.WriteLine("Race finished!");
            foreach (var car in Podium)
            {
                Console.WriteLine($"{car.Name} - Time: {Math.Round(car.FinishedAt.TotalMinutes, 0)}");
            }
        }
        public void HUD(Car car1, Car car2, Car car3)
        {
            var carlist = new List<Car> { car1, car2, car3 };
            while (!raceFinished)
            {
                Console.Clear();
                foreach (var i in carlist)
                {
                    Console.WriteLine($"{i.Name} - {i.Speed} - {Math.Round(((i.AreaCovered /5) *100) <= 100 ? ((i.AreaCovered /5) *100) : 100, 2)}%");
                    if (i.EventDesc != null)
                    {
                        Console.WriteLine($"{i.Name} - {i.EventDesc}");
                        if (i.ExtraTime != 0)
                        {
                            Console.WriteLine($"{i.ExtraTime}");
                        }
                    }
                }
                
                Thread.Sleep(1000);
            }

        }

        public void ActiveRace(Car car)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();
            int speedModifier = 0;
            while (!raceFinished)
            {
                while (car.AreaCovered < 5)
                {
                    
                    if (car.ExtraTime != 0)
                    {
                        Thread.Sleep((int)car.ExtraTime);
                        car.ExtraTime = 0;
                    }
                    Thread.Sleep(1000);
                    car.AreaCovered += (double)car.Speed / 3600;
                }
                timer.Stop();
                car.FinishedAt = timer.Elapsed;
                Console.WriteLine($"{car.Name} has finished!");
                lock (Podium)
                {
                    Podium.Add(car);
                    if (Podium.Count == 3)
                    {
                        raceFinished = true;
                    }
                }
                break;
            }
        }
        public void Timer(Car car1, Car car2, Car car3)
        {
            int time = 0;
            int eventTime = 0;
            while (!raceFinished)
            {
                Thread.Sleep(1000);
                time++;
                eventTime++;
                Console.ForegroundColor = ConsoleColor.White;
                Thread randomEvent1 = new Thread(() =>
                {
                    car1.RandomEvent = rnd();
                    Console.WriteLine($"{car1.Name} - {car1.RandomEvent}");
                    RandomEvent(car1);

                });
                Thread randomEvent2 = new Thread(() =>
                {
                    car2.RandomEvent = rnd();
                    Console.WriteLine($"{car2.Name} - {car2.RandomEvent}");
                    RandomEvent(car2);
                });
                Thread randomEvent3 = new Thread(() =>
                {
                    car3.RandomEvent = rnd();
                    Console.WriteLine($"{car3.Name} - {car3.RandomEvent}");
                    RandomEvent(car3);
                });
                if (eventTime == 10)
                {
                    randomEvent1.Start();
                    randomEvent2.Start();
                    randomEvent3.Start();
                    eventTime = 0;
                }
            }
        }
        public void RandomEvent(Car car)
        {
            Console.WriteLine("Random event!");
            if (car.RandomEvent == 1)
            {
                Console.WriteLine($"{car.Name} - slut på bensin");
                car.EventDesc = "slut på bensin";
                car.ExtraTime = 15000;
            }
            else if (car.RandomEvent <= 3)
            {
                Console.WriteLine($"{car.Name} - Punktering");
                car.EventDesc = "Punktering";
                car.ExtraTime = 10000;
            }
            else if (car.RandomEvent <= 8)
            {
                Console.WriteLine($"{car.Name} - Fågel på rutan");
                car.EventDesc = "Fågel på rutan";
                car.ExtraTime = 5000;
            }
            else if (car.RandomEvent <= 18)
            {
                Console.WriteLine($"{car.Name} - Motorfel -1 speed");
                car.EventDesc = "Motorfel -1 speed";
                car.Speed -= 1;
            }

        }
        public int rnd()
        {
            Random rnd = new Random();
            int randomEvent = rnd.Next(1, 51);
            return randomEvent;
        }
    }
}
