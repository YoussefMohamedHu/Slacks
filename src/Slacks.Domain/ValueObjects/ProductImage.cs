using Slacks.Domain.Common;

namespace Slacks.Domain.ValueObjects
{
    public sealed class ProductImage
    {
        public string Url { get; }
        public string? AltText { get; }

        private ProductImage(string url, string? altText)
        {
            Url = url;
            AltText = altText;
        }

        public static Result<ProductImage> Create(string url, string? altText)
        {
            if (string.IsNullOrWhiteSpace(url)) return Result<ProductImage>.Failure("Image URL is required");

            return Result<ProductImage>.Success(new ProductImage(url.Trim(), altText?.Trim()));
        }
    }
}
