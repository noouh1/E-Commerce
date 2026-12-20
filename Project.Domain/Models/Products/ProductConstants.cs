namespace Project.Domain.Models.Products;

public class ProductConstants
{
    public const int ProductNameMaxLengthValue = 100;
    public const string ProductNameMaxLengthMessage = "Product name cannot exceed 100 characters.";

    public const int ProductImageUrlMaxLengthValue = 400;
    public const string ProductImageUrlMaxLengthMessage = "Product image URL cannot exceed 400 characters.";

    public const int ProductDescriptionMaxLengthValue = 1000;
    public const string ProductDescriptionMaxLengthMessage = "Product description cannot exceed 1000 characters.";
}
