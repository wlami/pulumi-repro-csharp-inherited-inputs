using System.Collections.Generic;
using Pulumi;

// Base class with shared properties
public abstract class MyBaseComponentArgs : ResourceArgs
{
    [Input("baseProp")]
    public Input<string>? BaseProp { get; set; }

    [Input("sharedTag")]
    public Input<string>? SharedTag { get; set; }
}

// Derived class adding more properties
public sealed class MyComponentArgs : MyBaseComponentArgs
{
    [Input("childProp")]
    public Input<string>? ChildProp { get; set; }
}

public class MyComponent : ComponentResource
{
    [Output("resultBaseProp")]
    public Output<string> ResultBaseProp { get; private set; } = null!;

    [Output("resultChildProp")]
    public Output<string> ResultChildProp { get; private set; } = null!;

    public MyComponent(string name, MyComponentArgs args, ComponentResourceOptions? opts = null)
        : base("csharp-1:index:MyComponent", name, args, opts)
    {
        ResultBaseProp = args.BaseProp?.Apply(v => v ?? "default-base") ?? Output.Create("default-base");
        ResultChildProp = args.ChildProp?.Apply(v => v ?? "default-child") ?? Output.Create("default-child");

        RegisterOutputs(new Dictionary<string, object?>
        {
            ["resultBaseProp"] = ResultBaseProp,
            ["resultChildProp"] = ResultChildProp,
        });
    }
}
