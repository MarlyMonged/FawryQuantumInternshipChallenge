using QuantumCar.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuantumCar.Classes
{
    public class ElectronicEngine : IEngine
    {
        private int _speed = 0;
        public void IncreaseSpeed()
        {
            _speed++;
        }

        public void DecreaseSpeed()
        {
            if (_speed > 0)
                _speed--;
        }

        public int GetCurrentSpeed()
        {
            return _speed;
        }

        public string GetEngineType()
        {
           return "Electric Engine";
        }

      

        public void SetSpeed(int speed)
        {
            _speed = speed;

            Console.WriteLine($" [Electric Engine] running at {_speed} km/h");
        }
    }
}
