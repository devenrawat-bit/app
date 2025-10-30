using System;
using System.Linq;
using System.Reflection;

namespace Utility
{//i want a common extension method which is used to convert viewmodel to dto and dto to viewmodel
    public static class ObjectExtensions
    {
        //auto mapper 
        // Convert ViewModel to DTO
        public static TDestination ToDto<TDestination>(this object source)
            where TDestination : new()
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            var destination = new TDestination();
            var sourceProperties = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var destProperties = typeof(TDestination).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var sourceProp in sourceProperties)
            {
                var destProp = destProperties.FirstOrDefault(p => p.Name == sourceProp.Name && p.PropertyType == sourceProp.PropertyType);
                if (destProp != null && destProp.CanWrite)
                {
                    var value = sourceProp.GetValue(source);
                    destProp.SetValue(destination, value);
                }
            }

            return destination;
        }

        // Convert DTO to ViewModel
        public static TDestination ToViewModel<TDestination>(this object source)
            where TDestination : new()
        {
            // Just re-use the same logic
            return source.ToDto<TDestination>();
        }
    }
}

