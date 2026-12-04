namespace SalesInventory.Web.Services;

public enum ToastLevel { Success, Error, Warning }

public record ToastMessage(Guid Id, ToastLevel Level, string Text);

/// <summary>Per-circuit notifications; ToastContainer (in MainLayout) renders them and hides them after 4 s.</summary>
public class ToastService
{
    public event Action<ToastMessage>? Shown;

    public void ShowSuccess(string message) => Show(ToastLevel.Success, message);
    public void ShowError(string message) => Show(ToastLevel.Error, message);
    public void ShowWarning(string message) => Show(ToastLevel.Warning, message);

    private void Show(ToastLevel level, string message) => Shown?.Invoke(new ToastMessage(Guid.NewGuid(), level, message));
}
