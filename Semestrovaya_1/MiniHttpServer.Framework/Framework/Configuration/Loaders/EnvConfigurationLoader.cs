using System.Reflection;
using MiniHttpServer.Framework.Framework.Configuration.Attributes;

namespace MiniHttpServer.Framework.Framework.Configuration.Loaders;

public static class EnvConfigurationLoader
{
    public static T Load<T>() where T : new()
    {
        var instance = new T();

        var propertyInfos = typeof(T)
            .GetProperties()
            .Where(
                p => p.CanWrite 
                     &&
                p.GetCustomAttribute<EnvironmentVariableAttribute>() != null)
            .ToArray();

        if (propertyInfos.Length == 0)
            throw new InvalidOperationException($"Тип {typeof(T).Name} не содержит свойств с атрибутом {nameof(EnvironmentVariableAttribute)}" +
                                                $"или нет свойств которые можно изменить");

        foreach (var prop in propertyInfos)
        {
            var attributeValue = prop.GetCustomAttribute<EnvironmentVariableAttribute>()?
                .Value;

            if (attributeValue == null)
                throw new InvalidOperationException($"У атрибута {nameof(EnvironmentVariableAttribute)}" +
                                                    $"свойства {prop.Name} не обнаружено значение");
            
            var propertyValue = Environment.GetEnvironmentVariable(attributeValue);
            
            if (propertyValue == null)
                throw new InvalidOperationException(
                    $"Переменная окружения '{attributeValue}' не найдена");
            
            var value = Convert.ChangeType(propertyValue, prop.PropertyType);
            
            prop.SetValue(instance, value);
        }
        return instance;
    }
}