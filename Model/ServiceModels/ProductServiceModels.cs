using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.DomainModels;

namespace Model.ServiceModels
{
    public class ProductServiceModel
    {

        #region [- CRUD -]
        //Select ==> ok
        //Insert
        //Update
        //Delete 
        #endregion

        #region [- SelectAll() -]
        public List<Product> SelectAll()
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    var p = context.Product.ToList();
                    return p;
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion

        #region [- Insert() -]
        public void Insert(Product product)
        {
            using (var context = new FinalProjectDbContext())
            {
                try
                {
                    context.Add(product);
                    context.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }
        #endregion
    }
}
