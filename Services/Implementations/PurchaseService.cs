using AutoMapper;
using Data.Entities;
using Repository.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Implementations
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _repository;
        private readonly IMapper _mapper;

        public PurchaseService(IPurchaseRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseDto>> GetAllAsync()
        {
            var purchases = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PurchaseDto>>(purchases);
        }

        public async Task<PurchaseDto?> GetByIdAsync(int id)
        {
            var purchase = await _repository.GetByIdAsync(id);
            return purchase == null ? null : _mapper.Map<PurchaseDto>(purchase);
        }

        public async Task<IEnumerable<PurchaseDto>> GetByCustomerIdAsync(int customerId)
        {
            var purchases = await _repository.GetByCustomerIdAsync(customerId);
            return _mapper.Map<IEnumerable<PurchaseDto>>(purchases);
        }

        public async Task<PurchaseDto> CreateAsync(CreatePurchaseDto dto)
        {
            var purchase = _mapper.Map<Purchase>(dto);
            var result = await _repository.CreateAsync(purchase);
            return _mapper.Map<PurchaseDto>(result);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}