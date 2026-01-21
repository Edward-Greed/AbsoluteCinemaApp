namespace AbsoluteCinemaApp.Models
{
    public class CategoryModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public ICollection<ProductModel> Products { get; set; }
    }
}
