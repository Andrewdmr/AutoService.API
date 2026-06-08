using AutoService.API.CustomerManagement.Domain.Model.Aggregates;
using AutoService.API.CustomerManagement.Domain.Model.Commands;
using AutoService.API.CustomerManagement.Domain.Repositories;
using AutoService.API.Shared.Domain.Repositories;

namespace AutoService.API.CustomerManagement.Application.Internal.CommandServices;

public class CustomerCommandService : ICustomerCommandService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork; // Patrón para asegurar transacciones atómicas

    public CustomerCommandService(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Customer?> HandleAsync(CreateCustomerCommand command)
    {
        // 1. Crear la instancia del Agregado ejecutando las reglas de validación del Dominio
        var customer = new Customer(
            command.WorkshopId, 
            command.FullName, 
            command.Dni, 
            command.Email, 
            command.Phone
        );

        try
        {
            // 2. Persistir en el repositorio (en memoria de EF Core por ahora)
            await _customerRepository.AddAsync(customer);
            
            // 3. Confirmar los cambios en la Base de Datos real
            await _unitOfWork.CompleteAsync();
            
            return customer;
        }
        catch (Exception ex)
        {
            // Aquí podrías loggear el error
            throw new Exception($"Error al registrar el cliente: {ex.Message}");
        }
    }
    //REGISTER VEHICLE
    public async Task<Customer?> HandleAsync(RegisterVehicleCommand command)
    {
        // 1. Buscar al cliente existente incluyendo sus vehículos actuales
        var customer = await _customerRepository.GetByIdAsync(command.CustomerId);
        if (customer == null) throw new Exception("El cliente especificado no existe.");

        // 2. Ejecutar la lógica de negocio interna del Agregado
        try
        {
            customer.RegisterVehicle(
                command.Plate, 
                command.Brand, 
                command.Model, 
                command.Year, 
                command.Color, 
                command.Image
            );

            // 3. Persistir los cambios mediante la unidad de trabajo
            _customerRepository.Update(customer);
            await _unitOfWork.CompleteAsync();

            return customer;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al registrar el vehículo: {ex.Message}");
        }
    }
    //UPDATE CUSTOMER
    public async Task<Customer?> HandleAsync(UpdateCustomerCommand command)
    {
        // 1. Buscar el agregado
        var customer = await _customerRepository.GetByIdAsync(command.Id);
        if (customer == null) throw new Exception("Cliente no encontrado.");

        // 2. Modificar el estado a través del método de negocio
        customer.UpdateContactInfo(command.FullName, command.Email, command.Phone);

        // 3. Persistir cambios
        _customerRepository.Update(customer);
        await _unitOfWork.CompleteAsync();

        return customer;
    }
    
    //DELETE CUSTOMER 
    public async Task HandleAsync(DeleteCustomerCommand command)
    {
        // 1. Buscar el agregado
        var customer = await _customerRepository.GetByIdAsync(command.Id);
        if (customer == null) throw new Exception("Cliente no encontrado.");

        // 2. Remover del repositorio y confirmar
        _customerRepository.Delete(customer);
        await _unitOfWork.CompleteAsync();
    }
}