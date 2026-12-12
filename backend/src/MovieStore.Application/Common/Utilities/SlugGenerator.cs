using Slugify;
using System.Security.Cryptography;

namespace MovieStore.Application.Common.Utilities
{
    public static class SlugGenerator
    {
        private static readonly SlugHelper Helper = new();

        public static string GenerateSlug(string value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);

            var slug = Helper.GenerateSlug(value);
            var suffix = RandomNumberGenerator.GetInt32(100000, 1000000);

            return $"{slug}-{suffix}";
        }
    }
}
