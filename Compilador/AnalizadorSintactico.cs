using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    internal class AnalizadorSintactico
    {
        private List<Token> _tokens;
        private int _posicionActual;
        private Token _tokenActual;
        public List<string> Errores = new List<string>();

        // Constantes según PalabrasReservadas.cs y Actividad 12 
        private const int TKN_ID = 101;
        private const int TKN_PROGRAM = 102;
        private const int TKN_VAR = 103;
        private const int TKN_INT = 107;
        private const int TKN_FLOAT = 108;
        private const int TKN_BEGIN = 105;
        private const int TKN_END = 106;

        public void Parse(List<Token> tokensTotales)
        {
            _tokens = tokensTotales.Where(t => int.Parse(t.Tipo) != 400).ToList(); // Ignorar comentarios 
            _posicionActual = 0;
            Errores.Clear();
            Avanzar();

            Programa(); // Iniciar con la primera regla
        }

        private void Avanzar()
        {
            if (_posicionActual < _tokens.Count)
            {
                _tokenActual = _tokens[_posicionActual];
                _posicionActual++;
            }
            else
            {
                _tokenActual = null;
            }
        }

        private void MatchTipo(int tipoEsperado, string mensajeError)
        {
            if (_tokenActual != null && int.Parse(_tokenActual.Tipo) == tipoEsperado)
            {
                Avanzar();
            }
            else
            {
                ReportarError(mensajeError);
            }
        }

        private void MatchLexema(string lexemaEsperado, string mensajeError)
        {
            if (_tokenActual != null && _tokenActual.Lexema.ToUpper() == lexemaEsperado.ToUpper())
            {
                Avanzar();
            }
            else
            {
                ReportarError(mensajeError);
            }
        }

        private void ReportarError(string mensaje)
        {
            string info = _tokenActual != null ? $"encontrado '{_tokenActual.Lexema}' en línea {_tokenActual.Linea}" : "fin de archivo";
            Errores.Add($"ERROR SINTÁCTICO: {mensaje}. Se ha {info}.");
        }

        // --- REGLAS DE PRODUCCIÓN --- 

        private void Programa()
        {
            // Regla: PROGRAM <id> ; <seccion_var> <bloque> .
            MatchTipo(TKN_PROGRAM, "Se esperaba 'PROGRAM'");
            MatchTipo(TKN_ID, "Se esperaba el nombre del programa");
            MatchLexema(";", "Se esperaba ';'");

            if (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_VAR)
            {
                SeccionVar();
            }

            Bloque();
            MatchLexema(".", "El programa debe finalizar con '.'");
        }

        private void SeccionVar()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'VAR'");

            // Ciclo para procesar declaraciones como: x, y : INT;
            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_ID)
            {
                ListaIds();
                MatchLexema(":", "Se esperaba ':' después de la lista de variables");

                if (_tokenActual != null && (int.Parse(_tokenActual.Tipo) == TKN_INT || int.Parse(_tokenActual.Tipo) == TKN_FLOAT))
                {
                    Avanzar();
                }
                else
                {
                    ReportarError("Se esperaba un tipo de dato (INT o FLOAT)");
                }

                MatchLexema(";", "Se esperaba ';' al final de la declaración");
            }
        }

        private void ListaIds()
        {
            MatchTipo(TKN_ID, "Se esperaba un nombre de variable");
            while (_tokenActual != null && _tokenActual.Lexema == ",")
            {
                Avanzar();
                MatchTipo(TKN_ID, "Se esperaba un nombre de variable tras la coma");
            }
        }

        private void Bloque()
        {
            MatchTipo(TKN_BEGIN, "Se esperaba 'BEGIN'");

            // Consumir sentencias internas hasta llegar al END
            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) != TKN_END)
            {
                Avanzar();
            }

            MatchTipo(TKN_END, "Se esperaba 'END'");
        }
    }
}

