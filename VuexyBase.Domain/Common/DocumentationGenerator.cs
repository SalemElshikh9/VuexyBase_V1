using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace VuexyBase.Domain.Common
{
    /// <summary>
    /// Generator for creating parameter documentation tables from DTOs
    /// </summary>
    public static class DocumentationGenerator
    {
        /// <summary>
        /// Generates a parameter documentation table from a DTO class
        /// </summary>
        /// <typeparam name="T">The DTO type</typeparam>
        /// <returns>Formatted documentation table as string</returns>
        public static string GenerateParameterTable<T>()
        {
            return GenerateParameterTable(typeof(T));
        }

        /// <summary>
        /// Generates a parameter documentation table from a DTO class type
        /// </summary>
        /// <param name="dtoType">The DTO type</param>
        /// <returns>Formatted documentation table as string</returns>
        public static string GenerateParameterTable(Type dtoType)
        {
            var properties = dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var tableRows = new List<string>();

            // Add table header
            tableRows.Add("/// | Parameter | Type | Required | Description | Example |");
            tableRows.Add("/// |-----------|------|----------|-------------|---------|");

            foreach (var property in properties)
            {
                var docAttribute = property.GetCustomAttribute<DocAttribute>();
                var isRequired = IsPropertyRequired(property, docAttribute);
                var typeName = GetFriendlyTypeName(property.PropertyType);
                var description = docAttribute?.Description ?? string.Empty;
                var example = docAttribute?.Example ?? string.Empty;

                // Format the row
                var requiredMark = isRequired ? "✅" : "❌";
                var row = $"/// | **{property.Name}** | `{typeName}` | {requiredMark} | {description} | `{example}` |";
                tableRows.Add(row);
            }

            return string.Join(Environment.NewLine, tableRows);
        }

        /// <summary>
        /// Generates a parameter documentation table with custom header
        /// </summary>
        /// <typeparam name="T">The DTO type</typeparam>
        /// <param name="customHeader">Custom header for the documentation</param>
        /// <returns>Formatted documentation table as string</returns>
        public static string GenerateParameterTable<T>(string customHeader)
        {
            var table = GenerateParameterTable<T>();
            return $"{customHeader}{Environment.NewLine}{table}";
        }

        /// <summary>
        /// Generates a parameter documentation table with region wrapper
        /// </summary>
        /// <typeparam name="T">The DTO type</typeparam>
        /// <param name="regionName">Name of the region (default: "Documentation")</param>
        /// <returns>Formatted documentation table with region wrapper</returns>
        public static string GenerateParameterTableWithRegion<T>(string regionName = "Documentation")
        {
            var table = GenerateParameterTable<T>();
            return $"#region {regionName}{Environment.NewLine}{table}{Environment.NewLine}#endregion";
        }

        /// <summary>
        /// Determines if a property is required based on attributes and type
        /// </summary>
        /// <param name="property">The property info</param>
        /// <param name="docAttribute">The documentation attribute</param>
        /// <returns>True if the property is required</returns>
        private static bool IsPropertyRequired(PropertyInfo property, DocAttribute docAttribute)
        {
            // Check if explicitly set in DocAttribute
            if (docAttribute != null)
            {
                return docAttribute.IsRequired;
            }

            // Check for Required attribute
            var requiredAttribute = property.GetCustomAttribute<System.ComponentModel.DataAnnotations.RequiredAttribute>();
            if (requiredAttribute != null)
            {
                return true;
            }

            // Check if it's a non-nullable value type
            if (property.PropertyType.IsValueType && !IsNullable(property.PropertyType))
            {
                return true;
            }

            // Check if it's a string and not nullable
            if (property.PropertyType == typeof(string))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets a friendly type name for display
        /// </summary>
        /// <param name="type">The type</param>
        /// <returns>Friendly type name</returns>
        private static string GetFriendlyTypeName(Type type)
        {
            // Handle nullable types
            if (IsNullable(type))
            {
                var underlyingType = Nullable.GetUnderlyingType(type);
                return $"{GetFriendlyTypeName(underlyingType)}?";
            }

            // Handle generic types
            if (type.IsGenericType)
            {
                var genericTypeName = type.Name.Split('`')[0];
                var genericArguments = type.GetGenericArguments()
                    .Select(GetFriendlyTypeName)
                    .ToArray();
                return $"{genericTypeName}<{string.Join(", ", genericArguments)}>";
            }

            // Handle arrays
            if (type.IsArray)
            {
                var elementType = type.GetElementType();
                return $"{GetFriendlyTypeName(elementType)}[]";
            }

            // Handle specific types
            switch (type.Name)
            {
                case "String":
                    return "string";
                case "Int32":
                    return "int";
                case "Int64":
                    return "long";
                case "Double":
                    return "double";
                case "Decimal":
                    return "decimal";
                case "Boolean":
                    return "bool";
                case "DateTime":
                    return "DateTime";
                case "IFormFile":
                    return "IFormFile";
                default:
                    return type.Name;
            }
        }

        /// <summary>
        /// Checks if a type is nullable
        /// </summary>
        /// <param name="type">The type to check</param>
        /// <returns>True if the type is nullable</returns>
        private static bool IsNullable(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
        }
    }
}
