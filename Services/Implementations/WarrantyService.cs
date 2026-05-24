using AutoMapper;
using Data.Entities;
using Repository.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Services.Implementations
{
    public class WarrantyService : IWarrantyService
    {
        private readonly IWarrantyRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<WarrantyService> _logger;

        public WarrantyService(
            IWarrantyRepository repository,
            IMapper mapper,
            ILogger<WarrantyService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<WarrantyDto>> GetAllAsync()
        {
            _logger.LogInformation("Получение всех гарантий");
            var warranties = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<WarrantyDto>>(warranties);
        }

        public async Task<WarrantyDto?> GetByIdAsync(int id)
        {
            var warranty = await _repository.GetByIdAsync(id);
            return warranty == null ? null : _mapper.Map<WarrantyDto>(warranty);
        }

        public async Task<IEnumerable<WarrantyDto>> GetByStatusAsync(string status)
        {
            var warranties = await _repository.GetByStatusAsync(status);
            return _mapper.Map<IEnumerable<WarrantyDto>>(warranties);
        }

        public async Task<IEnumerable<WarrantyDto>> GetExpiringSoonAsync(int days)
        {
            var warranties = await _repository.GetExpiringSoonAsync(days);
            return _mapper.Map<IEnumerable<WarrantyDto>>(warranties);
        }

        public async Task<WarrantyDto> CreateAsync(CreateWarrantyDto dto)
        {
            _logger.LogInformation("Создание новой гарантии");
            var warranty = _mapper.Map<Warranty>(dto);
            var result = await _repository.CreateAsync(warranty);
            return _mapper.Map<WarrantyDto>(result);
        }

        public async Task<WarrantyDto> UpdateAsync(int id, UpdateWarrantyDto dto)
        {
            var warranty = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Гарантия с ID {id} не найдена");

            _mapper.Map(dto, warranty);
            await _repository.UpdateAsync(warranty);
            return _mapper.Map<WarrantyDto>(warranty);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}