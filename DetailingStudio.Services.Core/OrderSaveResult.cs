// Orders can have more errors than other entities, so we need a record instead of an enum.

namespace DetailingStudio.Services.Core
{
    public record OrderSaveResult(
        bool Succeeded,
        bool NotFound = false,
        string? Field = null,
        string? Message = null)
    {
        public static OrderSaveResult Success()
        {
            return new OrderSaveResult(true);
        }

        public static OrderSaveResult Missing()
        {
            return new OrderSaveResult(false, true);
        }

        public static OrderSaveResult Invalid(
            string field, string message)
        {
            return new OrderSaveResult(
                false, false, field, message);
        }
    }
}