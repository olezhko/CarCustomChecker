using CarCustomChecker.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace CarCustomChecker.ViewModels;

public class ElectronicQueueViewModel : BaseViewModel
{
	private IDataService dataService = DependencyService.Get<IDataService>();

	public ElectronicQueueViewModel()
	{
        Items = new ObservableCollection<ElectronicQueue>();
		RefreshCommand = new Command(Refresh);
		OpenZoneCommand = new Command<ElectronicQueue>(async zone => await OpenZoneAsync(zone));
    }

	private static async Task OpenZoneAsync(ElectronicQueue zone)
	{
		if (string.IsNullOrEmpty(zone?.Id))
		{
			return;
		}

		await Shell.Current.GoToAsync($"{nameof(Views.ZoneDetails)}?id={Uri.EscapeDataString(zone.Id)}");
	}

	private async void Refresh()
	{
		await LoadDataAsync();
		IsRefreshing = false;
	}

	public async Task LoadDataAsync()
	{
		EmptyMessage = string.Empty;
		IsBusy = true;

		// The service returns null when the request fails.
		ElectronicQueueResult data = await dataService.GetElectronicQueueResult();
		if (data?.Result != null)
		{
			Items = new ObservableCollection<ElectronicQueue>(data.Result);
			OnPropertyChanged(nameof(Items));
			updatedAt = DateTime.Now;
			StatusText = $"Обновлено в {updatedAt:HH:mm}";
			EmptyMessage = Items.Count == 0 ? "Нет данных об очередях" : string.Empty;
		}
		else if (Items.Count > 0)
		{
			// Keep the previous data on screen, but say that it is stale.
			StatusText = $"Не удалось обновить. Данные на {updatedAt:HH:mm}";
		}
		else
		{
			StatusText = string.Empty;
			EmptyMessage = "Не удалось загрузить данные";
		}

		IsBusy = false;
	}

    #region Properties
    
	public ObservableCollection<ElectronicQueue> Items { get; set; }
    
	private DateTime updatedAt;

	private string statusText = string.Empty;
	/// <summary>Freshness of the shown data, or a note that the last update failed.</summary>
	public string StatusText { get => statusText; set => SetProperty(ref statusText, value); }

	private string emptyMessage = string.Empty;
	/// <summary>Shown with a retry button when there is nothing to list; empty when hidden.</summary>
	public string EmptyMessage { get => emptyMessage; set => SetProperty(ref emptyMessage, value); }

	public ICommand RefreshCommand { get; set; }

	public ICommand OpenZoneCommand { get; }
	#endregion
}