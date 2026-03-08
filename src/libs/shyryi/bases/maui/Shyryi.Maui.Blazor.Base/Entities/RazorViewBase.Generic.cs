using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Shyryi.Maui.Blazor.Base.Interfaces;
using System.Reflection;

namespace Shyryi.Maui.Blazor.Base.Entities;

public abstract partial class RazorViewBase<TViewModel> :
    RazorViewBase,
    IComponent,
    IHandleEvent,
    IHandleAfterRender
    where TViewModel : RazorViewModelBase, new()
{
    public TViewModel ViewModel { get; set; } = new();

    private readonly RenderFragment _renderFragment;
    private RenderHandle _renderHandle;
    private bool _initialized;
    private bool _hasNeverRendered = true;
    private bool _hasPendingQueuedRender;
    private bool _hasCalledOnAfterRender;

    private IRazorViewConfiguration _config;

    /// <summary>
    /// Constructs an instance of <see cref="Microsoft.AspNetCore.Components.ComponentBase"/>.
    /// </summary>
    public RazorViewBase()
    {
        _config = InitializeConfiguration();

        _renderFragment = builder =>
        {
            _hasPendingQueuedRender = false;
            _hasNeverRendered = false;
            BuildRenderTreeInternal(builder);
        };
    }

    private void BuildRenderTreeInternal(RenderTreeBuilder builder)
    {
        BuildRenderTree(builder);
    }

    private void OnInitializedInternal()
    {
        Configure(_config);

        ViewModel.Initialize();

        OnInitialized();
    }

    private async Task OnInitializedInternalAsync()
    {
        await ConfigureAsync(_config);

        await ViewModel.InitializeAsync();

        await OnInitializedAsync();
    }

    public override Task SetParametersAsync(ParameterView parameters)
    {
        parameters.SetParameterProperties(this);
        if (!_initialized)
        {
            _initialized = true;

            return RunInitAndSetParametersAsync();
        }
        else
        {
            return CallOnParametersSetAsync();
        }
    }

    private async Task RunInitAndSetParametersAsync()
    {
        try
        {
            OnInitializedInternal();
            var task = OnInitializedInternalAsync();

            await task;

            StateHasChanged();
        }
        catch (Exception e)
        {
            var selfType = GetType();

            var baseType = typeof(RazorViewBase);

            var onInitializedFailedMethod = selfType.GetMethod(nameof(OnInitializedFailed), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (onInitializedFailedMethod?.DeclaringType == baseType)
            {
                onInitializedFailedMethod.Invoke(this, new[] { e });

                return;
            }

            var onInitializedFailedAsyncMethod = selfType.GetMethod(nameof(OnInitializedFailedAsync), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (onInitializedFailedAsyncMethod?.DeclaringType == baseType)
            {
                var result = (Task)onInitializedFailedAsyncMethod.Invoke(this, new[] { e })!;

                await result;

                return;
            }

            OnInitializedFailed(e);

            return;
        }

        await CallOnParametersSetAsync();
    }

    private Task CallOnParametersSetAsync()
    {
        OnParametersSet();
        var task = OnParametersSetAsync();
        // If no async work is to be performed, i.e. the task has already ran to completion
        // or was canceled by the time we got to inspect it, avoid going async and re-invoking
        // StateHasChanged at the culmination of the async work.
        var shouldAwaitTask = task.Status != TaskStatus.RanToCompletion &&
            task.Status != TaskStatus.Canceled;

        // We always call StateHasChanged here as we want to trigger a rerender after OnParametersSet and
        // the synchronous part of OnParametersSetAsync has run.
        StateHasChanged();

        return shouldAwaitTask ?
            CallStateHasChangedOnAsyncCompletion(task) :
            Task.CompletedTask;
    }

    private async Task CallStateHasChangedOnAsyncCompletion(Task task)
    {
        try
        {
            await task;
        }
        catch // avoiding exception filters for AOT runtime support
        {
            // Ignore exceptions from task cancellations, but don't bother issuing a state change.
            if (task.IsCanceled)
            {
                return;
            }

            throw;
        }

        StateHasChanged();
    }
}
