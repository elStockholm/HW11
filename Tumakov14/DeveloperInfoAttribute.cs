using System;

namespace HW11
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class DeveloperInfoAttribute : Attribute
    {
        public string Name { get; }
        public string DevelopmentDate { get; set; }

        public DeveloperInfoAttribute(string name)
        {
            this.Name = name;
        }
    }
}
