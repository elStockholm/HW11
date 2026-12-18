using System;

namespace HW11
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class DeveloperOrganizationAttribute : Attribute
    {
        public string Name { get; }
        public string Organization { get; }

        public DeveloperOrganizationAttribute(string name, string organization)
        {
            this.Name = name;
            this.Organization = organization;
        }
    }
}
