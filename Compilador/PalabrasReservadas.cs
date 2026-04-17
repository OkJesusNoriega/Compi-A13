using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    internal class PalabrasReservadas
    {
        private readonly Dictionary<string, int> _mapa = new Dictionary<string, int>
        {
            // Palabras reservadas
           { "PROGRAM", 102 },
           { "VAR", 103 },
           { "PROCEDURE", 104 },
           { "BEGIN", 105 },
           { "END", 106 },
           { "INT", 107 },
           { "FLOAT", 108 },
           { "IF", 109 },
           { "THEN", 110 },
           { "ELSE", 111 },
           { "WHILE", 112 },
           { "DO", 113 },
           { "PRINT", 114 },
           { "WRITELN", 115 },
           { "WRITE", 116 },

           // Símbolos y Operadores
           { ";", 120 }, 
           { ":", 117 },
           { ",", 121 },
           { ".", 122 }

            /*
            // Palabras reservadas
               { "VAR", 102 },
               { "INT", 103 },
               { "FLOAT", 104 },
               { "PRINT", 123 },
               { "IF", 105 },
               { "THEN", 106 },
               { "ELSE", 107 },
               { "WHILE", 108 },

           // Operadores simples
               { "=", 304 },
               { ">", 306 },
               { "<", 308 },
               { "+", 112 },
               { "-", 113 },
               { "*", 114 },
               { "/", 111 },

           // Operadores compuestos
               { "==", 305 },
               { ">=", 307 },
               { "<=", 309 },
               { "'", 310 },

           // Símbolos
               { ";", 110 },
               { ":", 117 },
               { "{", 118 },
               { "}", 119 },
               { ",", 120 },
               { "(", 121 },
               { ")", 122 }
            */

        };


        // 101 será el token para ID, PALABRAS, IDENTIFICADORES, VARIABLES
        public int ObtenerToken(string lexema)
        {
            if (string.IsNullOrWhiteSpace(lexema))
                return 101;

            var clave = lexema.ToUpperInvariant();

            return _mapa.TryGetValue(clave, out int token)
            ? token
            : 101; // identificador
        }
    }
}


