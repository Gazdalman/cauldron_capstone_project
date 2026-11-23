using Cauldron.Models.ResultPatterns;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Cauldron.State;

public class UserSessionState
{
  private const string StorageKey = "cauldron.user-session";
  private readonly ProtectedLocalStorage _localStorage;

  public UserSessionState(ProtectedLocalStorage localStorage)
  {
    _localStorage = localStorage;
  }

  public int? CurrentUserId { get; private set; }
  public string? CurrentUserName { get; private set; }
  public bool IsLoggedIn => CurrentUserId.HasValue;
  public bool IsInitialized { get; private set; }

  public event Action? OnChange;

  public async Task InitializeAsync()
  {
    if (IsInitialized)
    {
      return;
    }

    var storedSession = await _localStorage.GetAsync<LogInResult>(StorageKey);
    if (storedSession.Success && storedSession.Value is not null)
    {
      CurrentUserId = storedSession.Value.UserId;
      CurrentUserName = storedSession.Value.UserName;
    }

    IsInitialized = true;
    NotifyStateChanged();
  }

  public async Task LoginAsync(int userId, string username)
  {
    await _localStorage.SetAsync(StorageKey, new LogInResult
    {
      UserId = userId,
      UserName = username
    });

    CurrentUserId = userId;
    CurrentUserName = username;
    NotifyStateChanged();
  }

  public async Task LogoutAsync()
  {
    await _localStorage.DeleteAsync(StorageKey);

    CurrentUserId = null;
    CurrentUserName = null;
    NotifyStateChanged();
  }

  private void NotifyStateChanged() => OnChange?.Invoke();
}
