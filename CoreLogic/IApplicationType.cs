
using SFML.Graphics;
using SFML.Window;

namespace CoreLogic
{
    public interface IApplicationType
    {
        public IDrawStrategy GetDrawStrategyType();
        public RenderWindow GetWindow();
        public ApplicationType GetApplicationType();
    }

    public class ConsoleApplication : IApplicationType 
    {
        public ConsoleApplication()
        {
            Console.Title = "Lode Runner";
        }

        public IDrawStrategy GetDrawStrategyType()
        {
            return new ConsoleDrawStrategy();
        }

        public RenderWindow GetWindow()
        {
            return null;
        }

        public ApplicationType GetApplicationType()
        {
            return ApplicationType.Console;
        }
    }

    public class GUIApplication : IApplicationType
    {
        public GUIApplication(bool isfullScreen = false)
        {
            window_ = isfullScreen ? new RenderWindow(VideoMode.DesktopMode, "Lode Runner", Styles.Fullscreen) : new RenderWindow(VideoMode.DesktopMode, "Lode Runner", Styles.Default);

            Image image = new("images/logo.jpg");
            window_.SetIcon(image.Size.X, image.Size.Y, image.Pixels);
        }

        public IDrawStrategy GetDrawStrategyType()
        {
            return new SFMLDrawStrategy(window_);
        }

        public RenderWindow GetWindow()
        {
            return window_;
        }

        public ApplicationType GetApplicationType()
        {
            return ApplicationType.SFML;
        }

        private RenderWindow window_;
    }
}
