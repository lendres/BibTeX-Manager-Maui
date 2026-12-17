using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui;
using BibTeXLibrary;
using BibTeXManager.ViewModels;
using CommunityToolkit.Maui.Views;
using DigitalProduction.Maui.ComponentModel;

namespace BibTeXManager.Views;

public partial class TemplatesEditView : ContentPage
{
	#region Fields

	readonly TemplatesEditViewModel		_viewModel;

	#endregion

	#region Construction

	public TemplatesEditView(TemplatesEditViewModel viewModel)
	{
		InitializeComponent();
		_viewModel		= viewModel;
		BindingContext	= viewModel;

		if (_templatePicker.SelectedIndex < 0 && _templatePicker.Items.Count > -1)
		{
			_templatePicker.SelectedIndex = 0;
		}
	}

	#endregion

	#region Page Button Events

	async private void OnSaveAndReturn(object? sender, EventArgs eventArgs)
	{
		_viewModel.Save();
		Dictionary<string, object?> navigationParameter = new()
		{
			{ "NavigationCommand",  "Do Nothing" },
			{ "NavigationObject",   null }
		};
		await Shell.Current.GoToAsync("../", true, navigationParameter);
	}

	async private void OnCancel(object? sender, EventArgs eventArgs)
	{
		// Navigate back with a result.
		Dictionary<string, object?> navigationParameter = new()
		{
			{ "NavigationCommand",  "Do Nothing" },
			{ "NavigationObject",   null }
		};
		await Shell.Current.GoToAsync("../", true, navigationParameter);
	}

	#endregion

	#region Name Map Button Events

	private async void OnNewNameMap(object? sender, EventArgs eventArgs)
	{
		TypeToTemplateViewModel viewModel	= new(_viewModel.Initializer.TypeNames);
		TypeToTemplateView		view		= new(viewModel);
		IPopupResult<bool>					result		= await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			_viewModel.Insert(viewModel.NameMap);
		}
	}

	private async void OnEditNameMap(object? sender, EventArgs eventArgs)
	{
		NameMap					nameMap		= new(_viewModel.SelectedItem!);
		TypeToTemplateViewModel	viewModel	= new(nameMap, _viewModel.Initializer.TypeNames);
		TypeToTemplateView		view		= new(viewModel);
		IPopupResult<bool> result = await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			_viewModel.ReplaceSelected(viewModel.NameMap);
		}
	}

	async void OnDeleteNameMap(object? sender, EventArgs eventArgs)
	{
		bool result = await DisplayAlertAsync("Delete", "Delete the selected item, do you wish to continue?", "Yes", "No");

		if (result)
		{
			_viewModel.Delete();
		}
	}

	#endregion

	#region Template Editting Button Events

	#region Templates

	private async void OnNewTemplate(object? sender, EventArgs eventArgs)
	{
		GetNameViewModel	viewModel	= new(_viewModel.TemplateNames!.ToList());
		GetNameView			view		= new(viewModel);
		IPopupResult<bool>				result		= await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			_viewModel.NewTemplate(viewModel.Name);
		}
	}

	private async void OnRenameTemplate(object? sender, EventArgs eventArgs)
	{
		GetNameViewModel	viewModel	= new(_viewModel.SelectedTemplate!, _viewModel.TemplateNames!.ToList());
		GetNameView			view		= new(viewModel);
		IPopupResult<bool>				result		= await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			_viewModel.RenameTemplate(_viewModel.SelectedTemplate!, viewModel.Name);
		}
	}

	private async void OnDeleteTemplate(object? sender, EventArgs eventArgs)
	{
		if (_viewModel.IsCurrentTemplateInUse())
		{
			await DisplayAlertAsync("Delete", "The selected template is in use. Select a new template for any types mapped to this template before attempting to delete it..", "OK");
			return;
		}

		bool result = await DisplayAlertAsync("Delete", "Delete the selected item, do you wish to continue?", "Yes", "No");

		if (result)
		{
			_viewModel.DeleteTemplate(_viewModel.SelectedTemplate!);
		}
	}

	#endregion

	#region Fields

	private void ButtonPressed(object? sender, EventArgs e)
	{
		_viewModel.BeginButtonPress();
	}

	private void EntryFocused(object? sender, FocusEventArgs e)
	{
		if (sender is not Entry entry)
		{
			return;
		}

		_viewModel.SelectedField = entry.BindingContext as ObservableString;
	}

	private void EntryUnfocused(object? sender, FocusEventArgs e)
	{
		if (_viewModel.ShouldIgnoreUnfocus())
		{
			return;
		}

		_viewModel.SelectedField = null;
	}

	#endregion

	#endregion
}