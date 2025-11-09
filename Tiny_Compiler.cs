using Tiny_Compiler;
using System;
using System.Collections.Generic;

namespace Tiny_Compiler
{
    public static class Tiny_Compiler
    {
        public static Scanner Tiny_Scanner = new Scanner();
        public static List<Token> TokenStream = new List<Token>();

        public static void Start_Compiling(string SourceCode)
        {
            Errors.Error_List.Clear();
            Tiny_Scanner.StartScanning(SourceCode);
            TokenStream = Tiny_Scanner.Tokens;

            // Copy scanner errors to global error list
            foreach (var err in Tiny_Scanner.Errors)
                Errors.Error_List.Add(err);
        }
    }
}