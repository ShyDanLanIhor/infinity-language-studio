using System;

namespace Shyryi.Outres.Gen.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public class PatchIgnoreAttribute : Attribute { }
