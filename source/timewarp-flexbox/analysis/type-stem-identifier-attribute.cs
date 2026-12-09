#region Purpose
// Opt-out marker for TWA0023 (identifier ends with its type stem). The analyzer matches the
// attribute by simple name and needs a non-empty reason.
#endregion

#region Design
// The library keeps the public member names of the Yoga API it ports (Style.FlexGrow,
// FloatOptional.Undefined, YGValue.Auto, Node.Layout). Renaming those to end with their type
// stem would break every consumer, so each such public property or field carries this attribute
// with its reason. Internal names, locals, and parameters follow the rule instead.
// The type is internal: the analyzer reads the attribute from source, so no consumer sees it.
#endregion

namespace TimeWarp.Flexbox;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
internal sealed class TypeStemIdentifierAttribute : Attribute
{
  public TypeStemIdentifierAttribute(string reason)
  {
    Reason = reason;
  }

  public string Reason { get; }
}
