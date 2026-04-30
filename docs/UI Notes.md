# HasIconAttribute
Only works in conjuction with the `WorldObjectUIPanelAttribute` which is defined client side only. Meaning the client will
look for an icon with the same name as the class `CreateComponentTabLoc` is on no matter which way you try to define `IconName`.
That's because in `WorldObjectUtils.cs:217` it passes externally modded details with `null` as the iconName. Thus, the
default behavior right now when IconName is null is to look for an icon with the same name as the class' name.

Externally for modding, in the unity editor some object must be added to the scene with either the tag `ModImage` or have
its name end in `Image`. Source: `ModBundlerManager.cs`.

In Unity, this game object must have an `Image` component, the `sprite` field (aka _Source Image_ in Unity) set,
be tagged with `ModImage`, and be named the exact same as the class. It can be anywhere in the scene, but I like to put
icons on a blank, root game object called `Icons`.

For example, the name `LogisticComponent` works for the following:
```c#
[Serialized, CreateComponentTabLoc("Logistics", true), HasIcon("LogisticComponentImage")]

public class LogisticComponent: WorldObjectComponent
{
    [SyncToView, Autogen]
    public string Content { get; set; } = "Hello";
}
```
---
