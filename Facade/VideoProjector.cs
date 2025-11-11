using System;
namespace DesignPatternsApp.Facade
{
    public class VideoProjector
    {
        public void TurnOn() => Console.WriteLine("видеопроектор включён.");
        public void SetResolution(string resolution) => Console.WriteLine($"Разрешение видео установлено: {resolution}.");
        public void TurnOff() => Console.WriteLine("видеопроектор выключен.");
    }
}