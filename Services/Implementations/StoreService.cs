using AutoMapper;
using Data.Entities;
using Repository.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations
{
    public class StoreService : IStoreService
    {
        private readonly IStoreRepository _repository;
        private readonly IMapper _mapper;

        public StoreService(IStoreRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StoreDto>> GetAllAsync()
        {
            var stores = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<StoreDto>>(stores);
        }

        public async Task<StoreDto?> GetByIdAsync(int id)
        {
            var store = await _repository.GetByIdAsync(id);
            return store == null ? null : _mapper.Map<StoreDto>(store);
        }

        public async Task<StoreDto> CreateAsync(CreateStoreDto dto)
        {
            var store = _mapper.Map<Store>(dto);
            var result = await _repository.CreateAsync(store);
            return _mapper.Map<StoreDto>(result);
        }
    }
}