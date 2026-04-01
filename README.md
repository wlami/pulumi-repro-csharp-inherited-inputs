# Repro: Base class properties missing from generated schema

C# component provider where `[Input]` properties declared in a base class are not emitted in the generated SDK schema.

## The issue

When using inheritance on component args:

```csharp
public abstract class MyBaseComponentArgs : ResourceArgs
{
    [Input("baseProp")]
    public Input<string>? BaseProp { get; set; }

    [Input("sharedTag")]
    public Input<string>? SharedTag { get; set; }
}

public sealed class MyComponentArgs : MyBaseComponentArgs
{
    [Input("childProp")]
    public Input<string>? ChildProp { get; set; }
}
```

Only `childProp` appears in the generated schema. The base class properties (`baseProp`, `sharedTag`) are missing.

## Reproduce

```bash
dotnet build
pulumi package get-schema .
```

### Expected `inputProperties`

```json
{
  "baseProp": { "type": "string" },
  "sharedTag": { "type": "string" },
  "childProp": { "type": "string" }
}
```

### Actual `inputProperties`

```json
{
  "childProp": { "type": "string" }
}
```

## Environment

- Pulumi SDK: 3.x
- Runtime: dotnet (net8.0)
