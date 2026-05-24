using AutoMapper;
using Data.Entities;
using Repository.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(
            ICustomerRepository repository,
            IMapper mapper,
            ILogger<CustomerService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            _logger.LogInformation("Получение всех клиентов");
            var customers = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CustomerDto>>(customers);
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);
            return customer == null ? null : _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
        {
            _logger.LogInformation("Создание нового клиента");
            var customer = _mapper.Map<Customer>(dto);
            var result = await _repository.CreateAsync(customer);
            return _mapper.Map<CustomerDto>(result);
        }

        public async Task<CustomerDto> UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Клиент с ID {id} не найден");

            _mapper.Map(dto, customer);
            await _repository.UpdateAsync(customer);
            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}