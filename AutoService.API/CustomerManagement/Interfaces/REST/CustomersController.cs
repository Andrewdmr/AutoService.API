using System.Net.Mime;
using AutoService.API.CustomerManagement.Application.Internal.CommandServices;
using AutoService.API.CustomerManagement.Application.Internal.QueryServices;
using AutoService.API.CustomerManagement.Domain.Model.Commands;
using AutoService.API.CustomerManagement.Domain.Model.Queries;
using AutoService.API.CustomerManagement.Interfaces.REST.Resources;
using AutoService.API.CustomerManagement.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;

namespace AutoService.API.CustomerManagement.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class CustomersController : ControllerBase
{
    private readonly ICustomerCommandService _customerCommandService;
    private readonly ICustomerQueryService _customerQueryService;

    public CustomersController(
        ICustomerCommandService customerCommandService, 
        ICustomerQueryService customerQueryService)
    {
        _customerCommandService = customerCommandService;
        _customerQueryService = customerQueryService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerResource resource)
    {
        var command = new CreateCustomerCommand(resource.WorkshopId, resource.FullName, resource.Dni, resource.Email, resource.Phone);
        var customer = await _customerCommandService.HandleAsync(command);
        if (customer == null) return BadRequest("No se pudo registrar el cliente.");
        
        var customerResource = CustomerResourceFromEntityAssembler.ToResourceFromEntity(customer);
        return CreatedAtAction(nameof(GetCustomerById), new { id = customerResource.Id }, customerResource);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCustomerById(int id)
    {
        var query = new GetCustomerByIdQuery(id);
        var customer = await _customerQueryService.HandleAsync(query);
        if (customer == null) return NotFound();

        var resource = CustomerResourceFromEntityAssembler.ToResourceFromEntity(customer);
        return Ok(resource);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCustomersByWorkshopId([FromQuery] string workshopId)
    {
        if (string.IsNullOrEmpty(workshopId)) 
            return BadRequest("El parámetro 'workshopId' es requerido para filtrar los clientes del taller.");

        var query = new GetAllCustomersByWorkshopIdQuery(workshopId);
        var customers = await _customerQueryService.HandleAsync(query);
        
        var resources = customers.Select(CustomerResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
    
    [HttpPost("{customerId:int}/vehicles")]
    public async Task<IActionResult> RegisterVehicle(int customerId, [FromBody] RegisterVehicleResource resource)
    {
        var command = new RegisterVehicleCommand(
            customerId,
            resource.WorkshopId,
            resource.Plate,
            resource.Brand,
            resource.Model,
            resource.Year,
            resource.Color,
            resource.Image
        );

        var customer = await _customerCommandService.HandleAsync(command);
        if (customer == null) return BadRequest("No se pudo registrar el vehículo.");

        // Retornamos el cliente actualizado que ahora contiene el vehículo en su lista
        var customerResource = CustomerResourceFromEntityAssembler.ToResourceFromEntity(customer);
        return Ok(customerResource);
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] UpdateCustomerResource resource)
    {
        try
        {
            var command = new UpdateCustomerCommand(id, resource.FullName, resource.Email, resource.Phone);
            var updatedCustomer = await _customerCommandService.HandleAsync(command);
        
            if (updatedCustomer == null) return NotFound();

            var customerResource = CustomerResourceFromEntityAssembler.ToResourceFromEntity(updatedCustomer);
            return Ok(customerResource);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        try
        {
            var command = new DeleteCustomerCommand(id);
            await _customerCommandService.HandleAsync(command);
        
            return NoContent(); // HTTP 204: Operación exitosa sin cuerpo de respuesta
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}