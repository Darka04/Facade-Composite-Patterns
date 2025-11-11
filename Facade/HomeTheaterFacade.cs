using System;
namespace DesignPatternsApp.Facade
{
    public class HomeTheaterFacade
    {
        private AudioSystem _audioSystem;
        private VideoProjector _videoProjector;
        private LightingSystem _lightingSystem;
        public HomeTheaterFacade(AudioSystem audioSystem, VideoProjector videoProjector, LightingSystem lightingSystem)
        {
            _audioSystem = audioSystem;
            _videoProjector = videoProjector;
            _lightingSystem = lightingSystem;
        }
        public void StartMovie()
        {
            Console.WriteLine("Подготовка к началу просмотра фильма-");
            _lightingSystem.TurnOn();
            _lightingSystem.SetBrightness(5);
            _audioSystem.TurnOn();
            _audioSystem.SetVolume(8);
            _videoProjector.TurnOn();
            _videoProjector.SetResolution("HD");
            Console.WriteLine("Просмотр фильма начат.");
        }
        public void EndMovie()
        {
            Console.WriteLine("Завершение просмотра фильма...");
            _videoProjector.TurnOff();
            _audioSystem.TurnOff();
            _lightingSystem.TurnOff();
            Console.WriteLine("Просмотр завершён.");
        }
    }
}