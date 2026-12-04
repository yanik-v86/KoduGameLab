// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Boku
{
    /// <summary>
    /// Главный класс игры Kodu Game Lab (Linux-порт).
    /// Наследуется от Microsoft.Xna.Framework.Game (MonoGame).
    /// На Этапе 2 — минимальная заготовка: открывает пустое окно MonoGame.
    /// </summary>
    public class BokuGame : Game
    {
        private readonly GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public BokuGame()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Размер окна по умолчанию (минимальный для Kodu — 800x600)
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
        }

        protected override void Initialize()
        {
            // TODO: Добавьте логику инициализации здесь.
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: загрузите контент (текстуры, шрифты, модели и т.д.)
        }

        protected override void Update(GameTime gameTime)
        {
            // TODO: добавьте логику обновления игры здесь.
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: отрисовка игры.
            base.Draw(gameTime);
        }
    }
}