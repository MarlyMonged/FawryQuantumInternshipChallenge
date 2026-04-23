using QuantumCar.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuantumCar.Classes
{
    public class MixedHybridEngine : IEngine
    {
        private readonly GasolineEngine _gasEngine = new GasolineEngine();
        private readonly ElectronicEngine _electricEngine = new ElectronicEngine();

        private  IEngine _activeEngine;

        private int _speed = 0;

        public MixedHybridEngine()
        {
            _activeEngine = _electricEngine;
        }

        private void SwitchEngine()
        {
            if(_speed < 50)
            {
                _activeEngine = _electricEngine;
            }
            else
            {
                _activeEngine = _gasEngine;
            }
        }
        public void IncreaseSpeed()
        {
            _speed++;
            SwitchEngine();
            _activeEngine.SetSpeed(_speed);

        }
        public void DecreaseSpeed()
        {
            if (_speed > 0)
                _speed--;

            SwitchEngine();
            _activeEngine.SetSpeed(_speed);
        }

        public int GetCurrentSpeed()
        {
            return _speed;
        }

        public string GetEngineType()
        {
            return   $"Hybrid Engine using {_activeEngine.GetEngineType()}";
        }

       

        public void SetSpeed(int speed)
        {
            _speed = speed;
            SwitchEngine();
            _activeEngine.SetSpeed(_speed);
        }
    }
}
