using System;
namespace DesignPatternsApp.Facade
{
    public class LightingSystem
    {
        public void TurnOn() => Console.WriteLine("освещение вкл.");
        public void SetBrightness(int level) => Console.WriteLine($"Яркость освещения установлена на уровень {level}.");
        public void TurnOff() => Console.WriteLine("Освещение выкл.");
    }
}