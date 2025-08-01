using System;
using AvaloniaRoutingExample.UI.Views;
using AvaloniaRoutingExample.ViewModel;
using ReactiveUI;

namespace AvaloniaRoutingExample.UI;

public class AppViewLocator : IViewLocator
{
    public IViewFor ResolveView<T>(T viewModel, string contract = null) => viewModel switch
    {
        FirstViewModel context => new FirstView { DataContext = context },
        _ => throw new ArgumentOutOfRangeException(nameof(viewModel))
    };
}
