using CSharpApplication;
using SDL2;

class Program
{
    static void Main(string[] args)
    {
        if (SDL.SDL_Init(SDL.SDL_INIT_VIDEO) < 0)
        {
            Console.WriteLine($"SDL could not initialize! SDL_Error: {SDL.SDL_GetError()}");
            return;
        }

        IntPtr window = SDL.SDL_CreateWindow(
            "Hacksaw PLINKO!",
            SDL.SDL_WINDOWPOS_CENTERED,
            SDL.SDL_WINDOWPOS_CENTERED,
            800, 600,
            SDL.SDL_WindowFlags.SDL_WINDOW_SHOWN
        ); 

        IntPtr renderer = SDL.SDL_CreateRenderer(window, -1, SDL.SDL_RendererFlags.SDL_RENDERER_ACCELERATED);

        Game game = new Game();
        SDL.SDL_Event sdlEvent;

        bool quit = false;
        while (!quit)
        {
            while (SDL.SDL_PollEvent(out sdlEvent) != 0)
            {
                switch (sdlEvent.type)
                {
                    case SDL.SDL_EventType.SDL_KEYDOWN:
                    { 
                        if (sdlEvent.key.keysym.sym == SDL.SDL_Keycode.SDLK_SPACE)
                        {
                            game.BuyBall();
                        }

                        if (sdlEvent.key.keysym.sym == SDL.SDL_Keycode.SDLK_a)
                        {
                            game.analyticsHandler.Analyze();
                        }
                        break;
                    }
                }
            }

            SDL.SDL_SetRenderDrawColor(renderer, 43, 36, 79, 255);
            SDL.SDL_RenderClear(renderer);

            game.Update();
            game.Render(renderer);

            SDL.SDL_RenderPresent(renderer);
        }

        SDL.SDL_DestroyWindow(window);
        SDL.SDL_Quit();
    }
}
