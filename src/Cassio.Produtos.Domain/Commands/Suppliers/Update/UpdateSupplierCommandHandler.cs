using Cassio.Produtos.Domain.ValueObjects;
using Cassio.Produtos.Infra.Data.Respositories;
using MediatR;

namespace Cassio.Produtos.Domain.Commands.Suppliers.Update
{
    public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, Unit>
    {
        private readonly ISupplierRepository _supplierRepository;

        public UpdateSupplierCommandHandler(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        public async Task<Unit> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _supplierRepository.GetByIdAsync(request.Id);

            if (supplier == null)
            {
                throw new ArgumentException($"Supplier with ID {request.Id} not found.");
            }

            var address = new Address(request.Address.City,
                                      request.Address.State,
                                      request.Address.Neighborhood,
                                      request.Address.Number,
                                      request.Address.Country,
                                      request.Address.Complement);

            var identification = new Identification(request.IdentificationNumber);

            supplier.Update(request.Name, address, identification);

            await _supplierRepository.UpdateSupplierAsync(supplier);

            return Unit.Value;
        }
    }
}
