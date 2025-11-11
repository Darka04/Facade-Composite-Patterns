using System;
namespace DesignPatternsApp.Facade
{
    public static class FacadeDemo
    {
        public static void Run()
        {
            Console.WriteLine(" Демонстрация паттерна Фасад-");
            Console.WriteLine();
            AudioSystem audio = new AudioSystem();
            VideoProjector video = new VideoProjector();
            LightingSystem lights = new LightingSystem();

            HomeTheaterFacade homeTheater = new HomeTheaterFacade(audio, video, lights);
            homeTheater.StartMovie();
            Console.WriteLine();
            homeTheater.EndMovie();
            Console.WriteLine();
        }
    }
}