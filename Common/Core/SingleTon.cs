using System;

namespace Common.Core
{
    public class SingleTon<T> where T : class
    {
        private static readonly Lazy<T> Lazy = new Lazy<T>(Activator.CreateInstance<T>);

        public static T Instance => Lazy.Value;
    }
}