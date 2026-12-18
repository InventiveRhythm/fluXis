using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using osu.Framework.Allocation;

namespace fluXis.Graphics.UserInterface.Menus;

public abstract partial class FluXisMenuGroup : IReadOnlyList<FluXisMenuItem>, IDependencyInjectionCandidate
{
    private FluXisMenuItem[] items;
    private FluXisMenuItem[] menuItems => items ??= CreateItems();

    protected IReadOnlyDependencyContainer Dependencies { get; }

    protected FluXisMenuGroup([CanBeNull] IReadOnlyDependencyContainer dependencies = null)
    {
        Dependencies = dependencies;
        dependencies?.Inject(this);
    }

    protected abstract FluXisMenuItem[] CreateItems();

    public IEnumerator<FluXisMenuItem> GetEnumerator() => ((IEnumerable<FluXisMenuItem>)menuItems).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int Count => menuItems.Length;

    public FluXisMenuItem this[int index] => menuItems[index];
}

public abstract partial class FluXisMenuGroup<TContext> : FluXisMenuGroup
{
    protected TContext Ctx { get; }

    protected FluXisMenuGroup(IReadOnlyDependencyContainer dependencies, TContext ctx)
        : base(dependencies)
    {
        Ctx = ctx;
    }
}
