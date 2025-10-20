using Cassio.Produtos.Domain.Commands.Base;
using MediatR;

namespace Cassio.Produtos.Domain.Commands.Suppliers.Update
{
    public class UpdateSupplierCommand : IRequest<Unit>
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string IdentificationNumber { get; set; }
        public AddressCommand Address { get; set; }
    }
}
