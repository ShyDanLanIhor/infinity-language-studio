namespace Shyryi.UI.MVVM.Base.Drafts;

// Static factory, so view models create drafts without reflection or Activator (AOT-safe).
public interface IDtoDraftFactory<TDto, TDraft>
    where TDto : class
    where TDraft : IDtoDraft<TDto>, IDtoDraftFactory<TDto, TDraft>
{
    public static abstract TDraft Create(TDto original);
}
