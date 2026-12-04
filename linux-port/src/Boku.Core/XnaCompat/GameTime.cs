// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.
// XNA-совместимый тип GameTime для Linux-порта.

using System;

namespace Microsoft.Xna.Framework
{
    /// <summary>
    /// Представляет снимок текущего времени игры (совместимость с XNA).
    /// </summary>
    public class GameTime
    {
        public TimeSpan TotalGameTime { get; set; }
        public TimeSpan ElapsedGameTime { get; set; }
        public bool IsRunningSlowly { get; set; }

        public GameTime()
        {
            TotalGameTime = TimeSpan.Zero;
            ElapsedGameTime = TimeSpan.Zero;
            IsRunningSlowly = false;
        }

        public GameTime(TimeSpan totalGameTime, TimeSpan elapsedGameTime)
        {
            TotalGameTime = totalGameTime;
            ElapsedGameTime = elapsedGameTime;
            IsRunningSlowly = false;
        }
    }
}