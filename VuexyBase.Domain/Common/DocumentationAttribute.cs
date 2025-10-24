using System;

namespace VuexyBase.Domain.Common
{
    /// <summary>
    /// Custom attribute for documenting DTO parameters with description and example
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class DocAttribute : Attribute
    {
        /// <summary>
        /// Description of the parameter
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Example value for the parameter
        /// </summary>
        public string Example { get; }

        /// <summary>
        /// Whether the parameter is required
        /// </summary>
        public bool IsRequired { get; set; } = false;

        /// <summary>
        /// Initializes a new instance of the DocAttribute
        /// </summary>
        /// <param name="description">Description of the parameter</param>
        /// <param name="example">Example value for the parameter</param>
        public DocAttribute(string description, string example)
        {
            Description = description ?? string.Empty;
            Example = example ?? string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the DocAttribute with required flag
        /// </summary>
        /// <param name="description">Description of the parameter</param>
        /// <param name="example">Example value for the parameter</param>
        /// <param name="isRequired">Whether the parameter is required</param>
        public DocAttribute(string description, string example, bool isRequired)
        {
            Description = description ?? string.Empty;
            Example = example ?? string.Empty;
            IsRequired = isRequired;
        }
    }
}
