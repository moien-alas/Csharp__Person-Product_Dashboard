using Model.ServiceModels;
using Service.Dtos;

namespace Service
{
    public class ProductApplicationService
    {
        private readonly ProductServiceModel _productServiceModel;

        public ProductApplicationService()
        {
            _productServiceModel = new ProductServiceModel();
        }


        #region  [- GetAllProduct() -]
        public List<GetProductDto> GetAllProduct()
        {
            var p = _productServiceModel.SelectAll();
            var getProductDtos = new List<GetProductDto>();
            foreach (var item in p)
            {
                var getProductDto = new GetProductDto()
                {
                    Id = item.Id,
                    Title = item.Title,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                };
                getProductDtos.Add(getProductDto);
            }
            return getProductDtos;
        } 
        #endregion


    }
}