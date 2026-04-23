using QuantumCar.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuantumCar.Classes
{
    class CarFactory
    {
        public enum EngineType { Gasoline, Electronic, Hybrid }

        
        public Car CreateCar(EngineType type)
        {
            IEngine engine = BuildEngine(type);
            return new Car(engine);
        }

        
        public void ReplaceEngine(Car car, EngineType type)
        {
            IEngine engine = BuildEngine(type);
            car.ReplaceEngine(engine);
        }

       
        private IEngine BuildEngine(EngineType type)
        {
           switch(type) {
               case EngineType.Gasoline:
                   return new GasolineEngine();
               case EngineType.Electronic:
                   return new ElectronicEngine();
               case EngineType.Hybrid:
                   return new MixedHybridEngine();
               default:
                   throw new ArgumentException("Invalid engine type");
           }
        }
    }
}
