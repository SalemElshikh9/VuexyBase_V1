using System;

namespace VuexyBase.Domain.Common.Examples
{
    /// <summary>
    /// Example class demonstrating how to use the DocumentationGenerator
    /// </summary>
    public class DocumentationExample
    {
        /// <summary>
        /// Example method showing how to generate documentation
        /// </summary>
        public static void GenerateExampleDocumentation()
        {
            // Generate basic parameter table
            var basicTable = DocumentationGenerator.GenerateParameterTable<ExampleDto>();
            Console.WriteLine("Basic Parameter Table:");
            Console.WriteLine(basicTable);
            Console.WriteLine();

            // Generate with custom header
            var customHeaderTable = DocumentationGenerator.GenerateParameterTable<ExampleDto>(
                "/// API Parameters Documentation");
            Console.WriteLine("Custom Header Table:");
            Console.WriteLine(customHeaderTable);
            Console.WriteLine();

            // Generate with region wrapper
            var regionTable = DocumentationGenerator.GenerateParameterTableWithRegion<ExampleDto>("API Documentation");
            Console.WriteLine("Region Wrapped Table:");
            Console.WriteLine(regionTable);
        }

        /// <summary>
        /// Example of the generated documentation output
        /// </summary>
        public static string GetExampleOutput()
        {
            return DocumentationGenerator.GenerateParameterTable<ExampleDto>();
        }
    }
}
