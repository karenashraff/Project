using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Tiny_Compiler
{
    public enum Token_Class
    {
        // Keywords
        Int, Float, String, Read, Write, Repeat, Until, If, ElseIf, Else, Then, Return, Endl, Main,

        // Symbols & Operators
        PlusOp, MinusOp, MultiplyOp, DivideOp,
        EqualOp, LessThanOp, GreaterThanOp, NotEqualOp,
        AndOp, OrOp, AssignOp,
        Semicolon, Comma, LParanthesis, RParanthesis, LCurly, RCurly,

        // Literals
        Number, Identifier, StringLiteral, Comment,

        // Undefined
        Undefined
    }

    public class Token
    {
        public string Lexeme { get; set; }
        public Token_Class Type { get; set; }
        public int Line { get; set; }
        public int Column { get; set; }
    }

    public class Scanner
    {
        public List<Token> Tokens = new List<Token>();
        public List<string> Errors = new List<string>();

        Dictionary<string, Token_Class> ReservedWords = new Dictionary<string, Token_Class>()
{
{"int", Token_Class.Int},
{"float", Token_Class.Float},
{"string", Token_Class.String},
{"read", Token_Class.Read},
{"write", Token_Class.Write},
{"repeat", Token_Class.Repeat},
{"until", Token_Class.Until},
{"if", Token_Class.If},
{"elseif", Token_Class.ElseIf},
{"else", Token_Class.Else},
{"then", Token_Class.Then},
{"return", Token_Class.Return},
{"endl", Token_Class.Endl},
{"main", Token_Class.Main}
};

        Dictionary<string, Token_Class> Operators = new Dictionary<string, Token_Class>()
{
{"+", Token_Class.PlusOp},
{"-", Token_Class.MinusOp},
{"*", Token_Class.MultiplyOp},
{"/", Token_Class.DivideOp},
{"=", Token_Class.EqualOp},
{"<", Token_Class.LessThanOp},
{">", Token_Class.GreaterThanOp},
{"<>", Token_Class.NotEqualOp},
{"&&", Token_Class.AndOp},
{"||", Token_Class.OrOp},
{":=", Token_Class.AssignOp},
{";", Token_Class.Semicolon},
{",", Token_Class.Comma},
{"(", Token_Class.LParanthesis},
{")", Token_Class.RParanthesis},
{"{", Token_Class.LCurly},
{"}", Token_Class.RCurly}
};

        // Regular expressions
        Regex NumberRegex = new Regex(@"^\d+(\.\d+)?$");
        Regex InvalidFloatRegex = new Regex(@"^\d+(\.\d+){2,}$");
        Regex IdentifierRegex = new Regex(@"^[A-Za-z][A-Za-z0-9]*$");
        Regex StringRegex = new Regex("^\"([A-Za-z0-9\\s\\+\\-\\*/]*)\"$");
        Regex UnclosedStringRegex = new Regex("^\"[^\"\\n]*$");
        Regex CommentRegex = new Regex(@"^/\*.*\*/$", RegexOptions.Singleline);
        Regex UnclosedCommentRegex = new Regex(@"^/\*([^*]|\*+[^/])*$", RegexOptions.Singleline);
        Regex InvalidSymbolRegex = new Regex(@"[^A-Za-z0-9\s\+\-\*/=<>\|\&\:\;\,\(\)\{\}\""']");

        public void StartScanning(string SourceCode)
        {
            Tokens.Clear();
            Errors.Clear();

            int line = 1;
            int column = 1;

            // 🔹 Detect unclosed comment
            if (SourceCode.Contains("/*") && !SourceCode.Contains("*/"))
            {
                Errors.Add($"[Line {line}, Col {column}] Unclosed comment found");
                // Optional: remove the comment part so the rest of code can still be scanned
                int start = SourceCode.IndexOf("/*");
                SourceCode = SourceCode.Remove(start);
            }

            // Split code normally
            string pattern = @"(\s+|:=|<>|&&|\|\||[+\-*/=<>;,\(\)\{\}])";
            string[] lexemes = Regex.Split(SourceCode, pattern);

            foreach (string raw in lexemes)
            {
                string lex = raw;
                if (string.IsNullOrWhiteSpace(lex))
                {
                    if (lex.Contains("\n"))
                    {
                        int newLines = lex.Count(c => c == '\n');
                        line += newLines;
                        column = 1;
                    }
                    else
                        column += lex.Length;
                    continue;
                }

                FindTokenClass(lex.Trim(), line, column);
                column += lex.Length;
            }
        }

        void FindTokenClass(string lex, int line, int column)
        {
            Token token = new Token { Lexeme = lex };

            // Error checks
            if (InvalidFloatRegex.IsMatch(lex))
            {
                Errors.Add($"[Line {line}, Col {column}] Invalid float number: {lex}");
                token.Type = Token_Class.Undefined;
            }
            else if (UnclosedCommentRegex.IsMatch(lex))
            {
                Errors.Add($"[Line {line}, Col {column}] Unclosed comment starting here");
                token.Type = Token_Class.Undefined;
            }
            else if (UnclosedStringRegex.IsMatch(lex))
            {
                Errors.Add($"[Line {line}, Col {column}] Unclosed string literal");
                token.Type = Token_Class.Undefined;
            }
            else if (InvalidSymbolRegex.IsMatch(lex))
            {
                foreach (Match m in InvalidSymbolRegex.Matches(lex))
                    Errors.Add($"[Line {line}, Col {column}] Unrecognized symbol: '{m.Value}'");
                token.Type = Token_Class.Undefined;
            }

            // Valid tokens
            else if (CommentRegex.IsMatch(lex))
                token.Type = Token_Class.Comment;

            else if (ReservedWords.ContainsKey(lex))
                token.Type = ReservedWords[lex];

            else if (Operators.ContainsKey(lex))
                token.Type = Operators[lex];

            else if (StringRegex.IsMatch(lex))
                token.Type = Token_Class.StringLiteral;

            else if (NumberRegex.IsMatch(lex))
                token.Type = Token_Class.Number;

            else if (IdentifierRegex.IsMatch(lex))
                token.Type = Token_Class.Identifier;

            else
            {
                token.Type = Token_Class.Undefined;
                Errors.Add($"[Line {line}, Col {column}] Unrecognized token: {lex}");
            }

            Tokens.Add(token);
        }
    }
}