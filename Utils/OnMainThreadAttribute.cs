using System;

namespace MystiaExpansion;

[AttributeUsage(AttributeTargets.Method)]
public sealed class OnMainThreadAttribute : Attribute { }
