using System;

namespace Lab41_44_Task2
{
    /// <summary>
    /// Геометрична фігура.
    /// </summary>
    public abstract class Shape // винеси в окреі файли
    {
        protected IRenderer _renderer;

        /// <summary>
        /// Назва фігури.
        /// </summary>
        public string Name { get; set; }

        public Shape(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public override string ToString()
        {
            return $"Drawing {Name} as {_renderer.WhatToRenderAs}";
        }
    }

    /// <summary>
    /// Трикутник.
    /// </summary>
    public class Triangle : Shape
    {
        /// <summary>
        /// Створює трикутник.
        /// </summary>
        public Triangle(IRenderer renderer) : base(renderer) 
        {
           Name = "Triangle";
        }
    }

    /// <summary>
    /// Квадрат.
    /// </summary>
    public class Square : Shape
    {
        /// <summary>
        /// Створює квадрат.
        /// </summary>
        public Square(IRenderer renderer) : base(renderer)
        {
            Name = "Square";
        }
    }

    public class VectorRenderer : IRenderer
    {
        public string WhatToRenderAs => "lines";
    }

    public class RasterRenderer : IRenderer
    {
        public string WhatToRenderAs => "pixels";
    }
}

