using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly IGenericRepository<City>? _cityRepo;
    private readonly IGenericRepository<PostalCode>? _postalCodeRepo;

    [ObservableProperty]
    public partial string SupplierName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ContactPerson { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AddressLine { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;

    public AddSupplierViewModel()
    {
        PageTitle = "Lägg till leverantör";
    }

    public AddSupplierViewModel(
        IGenericRepository<Supplier> supplierRepo,
        IGenericRepository<City> cityRepo,
        IGenericRepository<PostalCode> postalCodeRepo
    )
    {
        _supplierRepo = supplierRepo;
        _cityRepo = cityRepo;
        _postalCodeRepo = postalCodeRepo;

        PageTitle = "Lägg till leverantör";
    }

    [RelayCommand]
    private async Task Save()
    {
        if (_supplierRepo is null || _cityRepo is null || _postalCodeRepo is null)
            return;

        if (
            string.IsNullOrWhiteSpace(SupplierName)
            || string.IsNullOrWhiteSpace(ContactPerson)
            || string.IsNullOrWhiteSpace(Phone)
            || string.IsNullOrWhiteSpace(Email)
            || string.IsNullOrWhiteSpace(AddressLine)
            || string.IsNullOrWhiteSpace(PostalCode)
            || string.IsNullOrWhiteSpace(City)
        )
        {
            Console.WriteLine("Alla fält måste fyllas i.");
            return;
        }

        try
        {
            var cities = await _cityRepo.ListAllAsync();

            var city = cities.FirstOrDefault(x => x.CityName.ToLower() == City.Trim().ToLower());

            if (city is null)
            {
                city = new City { CityName = City.Trim() };
            }

            var postalCodes = await _postalCodeRepo.ListAllAsync();

            var postalCode = postalCodes.FirstOrDefault(x => x.Code == PostalCode.Trim());

            if (postalCode is null)
            {
                postalCode = new Core.Entities.PostalCode { Code = PostalCode.Trim(), City = city };
            }
            else if (city.Id != 0 && postalCode.CityId != city.Id)
            {
                Console.WriteLine("Postnumret tillhör en annan stad.");
                return;
            }

            Supplier supplier = new()
            {
                SupplierName = SupplierName.Trim(),
                ContactPerson = ContactPerson.Trim(),
                Phone = Phone.Trim(),
                Email = Email.Trim(),
                Address = new() { AddressLine = AddressLine.Trim(), PostalCode = postalCode },
            };

            _supplierRepo.Add(supplier);

            if (await _supplierRepo.SaveAllAsync())
            {
                Console.WriteLine("Leverantören sparades.");
                ClearData();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ClearData()
    {
        SupplierName = string.Empty;
        ContactPerson = string.Empty;
        Phone = string.Empty;
        Email = string.Empty;
        AddressLine = string.Empty;
        PostalCode = string.Empty;
        City = string.Empty;
    }
}
