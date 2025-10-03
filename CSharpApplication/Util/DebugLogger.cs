namespace CSharpApplication
{
    class DebugLogger
    {
        public static void WriteVoid()
        {
            WriteInColor(@"         

                 ô&&&&&&&&&&&&&               a&&&&&&&&&&&&a       
                  a&&&&&&&&&&&&&             aaaaaaaaaaaaa&        
                   aaaaaaaaaaaaaa            aaaaaaaaaaaaaü        
                   üaaaaaaaaaaaaaa          üaaaaaaaaaaaaü         
                    üaaaaaaaaaaaaa         &aaaaaaaaaaaaa          
                     aaaaaaaaaaaaaa        aaaaaaaaaaaaaa          
                     2aaaaaaaaaaaaaa      aaaaaaaaaaaaaa           
                      aaaaaaaaaaaaaa     üaaaaaaaaaaaaa            
                       aaaaaaaaaaaaaa    aaaaaaaaaaaaaü            
                       aaaaaaaaaaaaaa   üaaaaaaaaaaaaü             
                        üaaaaaaaaaaaaa ™aaaaaaaaaaaaa              
                         aaaaaaaaaaaaa™aaaaaaaaaaaaaa              
                         ™üüüüüüüüüüüüüüüüüüüüüüüüüü               
                          ™üüüüüüüüüüüüüüüüüüüüüüüü                
                           üüüüüüüü™™™2™ù  üü™™2ü™ü                
                           üüüüüü™2ü                               
                           üüüü™™ù                                 
                          ™üüü™22   2ùù2ùùù                        
                          ™üü™™2ù  ù22222™™2ù                      
                          ™™ü™™ù2 2222ùùù22™22                     
                          ü™ü™™22 ùù22ùùùù2™™2                     
                           ™™™™™ù2 2ùùùùùù2™™2                     
                            ™™™™™2ùùùùùùù2™™22                     
                             ü™™™™™™222™™™™22                      
                               ™™™™™™™™™™2™       

            ", ConsoleColor.White);
            Console.WriteLine();
        }

        public static void Log(string _message)
        {
            var prevColor = Console.ForegroundColor;

            WriteInColor("[Log] ", ConsoleColor.Green);

            Console.ForegroundColor = prevColor;
            Console.WriteLine(_message);

            Console.ForegroundColor = prevColor;
        }

        public static void Warning(string _message)
        {
            var prevColor = Console.ForegroundColor;

            WriteInColor("[Warning] ", ConsoleColor.DarkYellow);

            Console.ForegroundColor = prevColor;
            Console.WriteLine(_message);

            Console.ForegroundColor = prevColor;
        }

        private static void WriteInColor(string _text, ConsoleColor _color)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = _color;
            Console.Write(_text);
            Console.ForegroundColor = prev;
        }
    }
}