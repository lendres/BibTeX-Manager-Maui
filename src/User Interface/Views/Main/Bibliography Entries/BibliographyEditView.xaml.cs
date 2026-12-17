using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui;
using BibTeXLibrary;
using BibTeXManager.ViewModels;
using CommunityToolkit.Maui.Views;
using System.ComponentModel;

namespace BibTeXManager.Views;

public partial class BibliographyEditView : BibliographyPartDataGridView<BibliographyEditViewModel, BibEntry>
{
	#region Construction

	public BibliographyEditView() :
		base(MauiProgram.Services.GetRequiredService<BibliographyEditViewModel>())
	{
		InitializeComponent();
		_mainGrid.BindingContext	= ViewModel;
		DataGrid					= _dataGrid;
	}

	#endregion

	#region Properties
	#endregion

	#region Button Events

	public override async void OnNewEntry(object? sender, EventArgs eventArgs)
	{
		await Shell.Current.GoToAsync(nameof(EditRawBibEntryForm), true, new Dictionary<string, object>
		{
			{ "AddMode",  true }
		});
	}

	public async void OnNewBibEntryFromTemplate(object? sender, EventArgs eventArgs)
	{
		TemplateSelectionViewModel	viewModel	= new();
		TemplateSelectionView		view		= new(viewModel);
		IPopupResult<bool> result = await Shell.Current.ShowPopupAsync<bool>(view, new PopupOptions { CanBeDismissedByTappingOutsideOfPopup = false, Shape = null, Shadow = null });

		if (!result.WasDismissedByTappingOutsideOfPopup && result.Result)
		{
			BibEntry entry = BibEntry.NewBibEntryFromTemplate(ViewModel.Project.BibEntryInitialization, viewModel.Type);

			await Shell.Current.GoToAsync(nameof(EditRawBibEntryForm), true, new Dictionary<string, object>
			{
				{ "AddMode",  true },
				{ "BibEntry", entry }
			});
		}
	}

	public override async void OnEditEntry(object? sender, EventArgs eventArgs)
	{
		await Shell.Current.GoToAsync(nameof(EditRawBibEntryForm), true, new Dictionary<string, object>
		{
			{ "AddMode",  false },
			{ "BibEntry", ViewModel.SelectedItem! }
		});
	}

	#endregion
}