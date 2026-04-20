using System;
using System.Collections.Generic;
using System.Linq;

namespace Compilador
{
    internal class AnalizadorSintactico
    {
        private List<Token> _tokens;
        private int _posicionActual;
        private Token _tokenActual;

        public List<string> Errores = new List<string>();

        // TOKENS
        private const int TKN_ID = 101;
        private const int TKN_PROGRAM = 102;
        private const int TKN_VAR = 103;
        private const int TKN_BEGIN = 105;
        private const int TKN_END = 106;
        private const int TKN_INT = 107;
        private const int TKN_FLOAT = 108;

        // MÉTODO PRINCIPAL
        public void Parse(List<Token> tokensTotales)
        {
            _tokens = tokensTotales.Where(t => int.Parse(t.Tipo) != 400).ToList();
            _posicionActual = 0;
            Errores.Clear();

            Avanzar();
            Programa();

            if (_tokenActual != null)
            {
                ReportarError("Se encontraron tokens después del fin del programa");
            }
        }

        // CONTROL DE TOKENS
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
                Avanzar(); // evitar bloqueo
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
                Avanzar(); // evitar bloqueo
            }
        }

        private void ReportarError(string mensaje)
        {
            string info = _tokenActual != null
                ? $"encontrado '{_tokenActual.Lexema}' en línea {_tokenActual.Linea}"
                : "fin de archivo";

            Errores.Add($"ERROR SINTÁCTICO: {mensaje}. Se ha {info}.");
        }

        // GRAMÁTICA
        private void Programa()
        {
            MatchTipo(TKN_PROGRAM, "Se esperaba 'PROGRAM'");
            MatchTipo(TKN_ID, "Se esperaba el nombre del programa");
            MatchLexema(";", "Se esperaba ';'");

            if (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_VAR)
            {
                SeccionVar();
            }

            Bloque();

            MatchLexema(".", "El programa debe terminar con '.'");
        }

        private void SeccionVar()
        {
            MatchTipo(TKN_VAR, "Se esperaba 'VAR'");

            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) == TKN_ID)
            {
                ListaIds();

                MatchLexema(":", "Se esperaba ':'");

                if (_tokenActual != null &&
                    (int.Parse(_tokenActual.Tipo) == TKN_INT ||
                     int.Parse(_tokenActual.Tipo) == TKN_FLOAT))
                {
                    Avanzar();
                }
                else
                {
                    ReportarError("Se esperaba tipo de dato (INT o FLOAT)");
                }

                MatchLexema(";", "Se esperaba ';'");
            }
        }

        private void ListaIds()
        {
            MatchTipo(TKN_ID, "Se esperaba identificador");

            while (_tokenActual != null && _tokenActual.Lexema == ",")
            {
                Avanzar();
                MatchTipo(TKN_ID, "Se esperaba identificador después de ','");
            }
        }

        private void Bloque()
        {
            MatchTipo(TKN_BEGIN, "Se esperaba 'BEGIN'");

            while (_tokenActual != null && int.Parse(_tokenActual.Tipo) != TKN_END)
            {
                Sentencia();
            }

            MatchTipo(TKN_END, "Se esperaba 'END'");
        }

        // SENTENCIAS
        private void Sentencia()
        {
            if (_tokenActual == null) return;

            if (int.Parse(_tokenActual.Tipo) == TKN_ID)
            {
                Asignacion();
            }
            else if (_tokenActual.Lexema.ToUpper() == "BEGIN")
            {
                Bloque(); // bloque anidado
            }
            else
            {
                ReportarError("Sentencia no válida");
                Avanzar();
            }
        }

        private void Asignacion()
        {
            MatchTipo(TKN_ID, "Se esperaba identificador");

            MatchLexema(":=", "Se esperaba ':='");

            Expresion();

            MatchLexema(";", "Se esperaba ';' al final de la asignación");
        }

        // EXPRESIONES
        private void Expresion()
        {
            Termino();

            while (_tokenActual != null &&
                  (_tokenActual.Lexema == "+" || _tokenActual.Lexema == "-"))
            {
                Avanzar();
                Termino();
            }
        }

        private void Termino()
        {
            Factor();

            while (_tokenActual != null &&
                  (_tokenActual.Lexema == "*" || _tokenActual.Lexema == "/"))
            {
                Avanzar();
                Factor();
            }
        }

        private void Factor()
        {
            if (_tokenActual == null) return;

            if (int.Parse(_tokenActual.Tipo) == TKN_ID)
            {
                Avanzar();
            }
            else if (_tokenActual.Lexema == "(")
            {
                Avanzar();
                Expresion();
                MatchLexema(")", "Se esperaba ')'");
            }
            else
            {
                ReportarError("Factor inválido");
                Avanzar();
            }
        }
    }
}