namespace DonationHub.Application.Common.Helpers
{
    public static class EnumFilterParser
    {
        public static TEnum? Parse<TEnum>(string? value)
            where TEnum : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var allowedName = Enum.GetNames<TEnum>()
                .FirstOrDefault(name => string.Equals(name, value.Trim(), 
                StringComparison.OrdinalIgnoreCase));

            return allowedName is null ? null : Enum.Parse<TEnum>(allowedName);
        }
    }
}
