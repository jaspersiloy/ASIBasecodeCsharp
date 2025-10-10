using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using Basecode.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Data.Repositories
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IQueryable<Product> GetProducts()
        {
            return this.GetDbSet<Product>();
        }

        public Product GetProductById(int id)
        {
            return this.GetDbSet<Product>().FirstOrDefault(x => x.Id == id);
        }

        public bool ProductExists(string productCode)
        {
            return this.GetDbSet<Product>().Any(x => x.ProductCode == productCode);
        }

        public void AddProduct(Product product)
        {
            this.GetDbSet<Product>().Add(product);
            UnitOfWork.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            SetEntityState(product, EntityState.Modified);
            UnitOfWork.SaveChanges();
        }

        public void DeleteProduct(Product product)
        {
            this.GetDbSet<Product>().Remove(product);
            UnitOfWork.SaveChanges();
        }
    }
}
