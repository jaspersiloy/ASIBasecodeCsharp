using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using ASI.Basecode.Services.Interfaces;
using ASI.Basecode.Services.ServiceModels;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ASI.Basecode.Services.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public IEnumerable<ProductViewModel> GetAllProducts()
        {
            var products = _repository.GetProducts().ToList();
            return _mapper.Map<IEnumerable<ProductViewModel>>(products);
        }

        public ProductViewModel GetProductById(int id)
        {
            var product = _repository.GetProductById(id);
            return _mapper.Map<ProductViewModel>(product);
        }

        public void AddProduct(ProductViewModel model)
        {
            if (_repository.ProductExists(model.ProductCode))
            {
                throw new InvalidDataException("Product with this code already exists");
            }

            var product = _mapper.Map<Product>(model);
            product.CreatedTime = DateTime.Now;
            product.UpdatedTime = DateTime.Now;
            product.CreatedBy = Environment.UserName;
            product.UpdatedBy = Environment.UserName;

            _repository.AddProduct(product);
        }

        public void UpdateProduct(ProductViewModel model)
        {
            var existingProduct = _repository.GetProductById(model.Id);
            if (existingProduct == null)
            {
                throw new InvalidDataException("Product not found");
            }

            // Check if product code is being changed and if it already exists
            if (existingProduct.ProductCode != model.ProductCode &&
                _repository.ProductExists(model.ProductCode))
            {
                throw new InvalidDataException("Product with this code already exists");
            }

            _mapper.Map(model, existingProduct);
            existingProduct.UpdatedTime = DateTime.Now;
            existingProduct.UpdatedBy = Environment.UserName;

            _repository.UpdateProduct(existingProduct);
        }

        public void DeleteProduct(int id)
        {
            var product = _repository.GetProductById(id);
            if (product == null)
            {
                throw new InvalidDataException("Product not found");
            }

            _repository.DeleteProduct(product);
        }

        public bool ProductExists(string productCode, int? excludeId = null)
        {
            var products = _repository.GetProducts()
                .Where(x => x.ProductCode == productCode);

            if (excludeId.HasValue)
            {
                products = products.Where(x => x.Id != excludeId.Value);
            }

            return products.Any();
        }
    }
}
