using System;
using System.Collections.Generic;
using System.Text;

namespace QuantumCar.Interface
{
    public interface IEngine
    {
        void IncreaseSpeed();
        void DecreaseSpeed();

        int GetCurrentSpeed();

        void SetSpeed(int speed);
        string GetEngineType();


    }
}
