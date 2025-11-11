using System;
namespace DesignPatternsApp.Facade
{
    public class AudioSystem
    {
        public void TurnOn() => Console.WriteLine("Аудиосистема включена.");
        public void SetVolume(int level) => Console.WriteLine($"Громкость аудиосистемы установлена на уровень {level}.");
        public void TurnOff() => Console.WriteLine("Аудиосистема выкл.");
    }
}