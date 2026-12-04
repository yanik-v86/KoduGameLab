// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

using System;

namespace Boku
{
    /// <summary>
    /// Точка входа в игру Kodu Game Lab (Linux-порт).
    /// MonoGame-эквивалент: заменяет WinForms MainForm/Game.Run.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            using (var game = new BokuGame())
            {
                game.Run();
            }
        }
    }
}