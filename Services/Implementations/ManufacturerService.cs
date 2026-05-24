using AutoMapper;
using Data.Entities;
using Repository.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations
{
    public class ManufacturerService : IManufacturerService
    {
        private readonly IManufacturerRepository _repository;
        private readonly IMapper _mapper;

        public ManufacturerService(IManufacturerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ManufacturerDto>> GetAllAsync()
        {
            var manufacturers = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ManufacturerDto>>(manufacturers);
        }

        public async Task<ManufacturerDto?> GetByIdAsync(int id)
        {
            var manufacturer = await _repository.GetByIdAsync(id);
            return manufacturer == null ? null : _mapper.Map<ManufacturerDto>(manufacturer);
        }

        public async Task<ManufacturerDto> CreateAsync(CreateManufacturerDto dto)
        {
            var manufacturer = _mapper.Map<Manufacturer>(dto);
            var result = await _repository.CreateAsync(manufacturer);
            return _mapper.Map<ManufacturerDto>(result);
        }
    }
}