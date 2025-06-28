using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// Base ViewModel providing common functionality
    /// </summary>
    public abstract partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string title = string.Empty;

        [ObservableProperty]
        private bool isRefreshing;

        /// <summary>
        /// Display error message
        /// </summary>
        protected async Task ShowErrorAsync(string message, string title = "Error")
        {
            await Application.Current!.MainPage!.DisplayAlert(title, message, "OK");
        }

        /// <summary>
        /// Display success message
        /// </summary>
        protected async Task ShowSuccessAsync(string message, string title = "Success")
        {
            await Application.Current!.MainPage!.DisplayAlert(title, message, "OK");
        }

        /// <summary>
        /// Display confirmation dialog
        /// </summary>
        protected async Task<bool> ShowConfirmAsync(string message, string title = "Confirm", string accept = "OK", string cancel = "Cancel")
        {
            return await Application.Current!.MainPage!.DisplayAlert(title, message, accept, cancel);
        }

        /// <summary>
        /// Safely execute async operation
        /// </summary>
        protected async Task SafeExecuteAsync(Func<Task> operation, bool showLoading = true)
        {
            try
            {
                if (showLoading)
                    IsBusy = true;

                await operation();
            }
            catch (Exception ex)
            {
                await ShowErrorAsync($"Operation failed: {ex.Message}");
            }
            finally
            {
                if (showLoading)
                    IsBusy = false;
            }
        }

        /// <summary>
        /// Safely execute async operation and return result
        /// </summary>
        protected async Task<T?> SafeExecuteAsync<T>(Func<Task<T>> operation, bool showLoading = true)
        {
            try
            {
                if (showLoading)
                    IsBusy = true;

                return await operation();
            }
            catch (Exception ex)
            {
                await ShowErrorAsync($"Operation failed: {ex.Message}");
                return default;
            }
            finally
            {
                if (showLoading)
                    IsBusy = false;
            }
        }
    }
}
