using QuantumCar.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuantumCar.Classes
{
    public class Car
    {
        private IEngine _engine;

        public Car(IEngine engine)
        {
            _engine = engine;
        }

        public void ReplaceEngine(IEngine newEngine)
        {
            _engine = newEngine;
            Console.WriteLine("Engine replaced!");
        }

        public void Start()
        {
            _engine.SetSpeed(0);
            Console.WriteLine("Car started");
        }

        public void Stop()
        {
            if (_engine.GetCurrentSpeed() == 0)
            {
                Console.WriteLine("Car stopped");
            }
            else
            {
                Console.WriteLine("Stop failed: speed must be 0 first");
            }
        }

        public void Accelerate()
        {
            int newSpeed = _engine.GetCurrentSpeed() + 20;

            if (newSpeed > 200)
                newSpeed = 200;

            _engine.SetSpeed(newSpeed);
        }

        public void Brake()
        {
            int newSpeed = _engine.GetCurrentSpeed() - 20;

            if (newSpeed < 0)
                newSpeed = 0;

            _engine.SetSpeed(newSpeed);
        }

        public void ShowStatus()
        {
            Console.WriteLine($"Speed: {_engine.GetCurrentSpeed()}");
            Console.WriteLine($"Engine: {_engine.GetEngineType()}");
        }
    }
}
