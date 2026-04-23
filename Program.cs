using QuantumCar.Classes;
using static QuantumCar.Classes.CarFactory;

namespace QuantumCar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var factory = new CarFactory();
            Console.WriteLine();
            Console.WriteLine();


            var gasCar = factory.CreateCar(EngineType.Gasoline);
            gasCar.Start(); 
            gasCar.Accelerate(); 
            gasCar.Accelerate(); 
            gasCar.Brake();      
            gasCar.Brake();      
            gasCar.Stop();

            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine();

            var electricCar = factory.CreateCar(EngineType.Electronic);
            electricCar.Start();
            electricCar.Accelerate();
            electricCar.Accelerate();
            electricCar.Brake();
            electricCar.Brake();
            electricCar.Stop();


            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine();



            var hybrid = factory.CreateCar(EngineType.Hybrid);
            hybrid.Start();
            hybrid.Accelerate();  
            hybrid.Accelerate();  
            hybrid.Accelerate();  
            hybrid.Brake();       
            hybrid.Brake();       
            hybrid.Stop();

            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine();


            factory.ReplaceEngine(gasCar, EngineType.Hybrid);
            gasCar.Start();     
        }
    }
}
