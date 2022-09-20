using Avalonia;
using System;

namespace Checkers {
    class Program {
        
        // Will be removed soon
        public static void Main(String[] args) {
            Console.WriteLine("Hello World!");
        }
        //
        
        /*
         
        // Initialization code. Don't use any Avalonia, third-party APIs or any
        // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
        // yet and stuff might break.
        [STAThread]
        public static void Main(string[] args) => BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);

        // Avalonia configuration, don't remove; also used by visual designer.
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
                
        */
    }
}