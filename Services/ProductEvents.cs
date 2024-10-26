
namespace FRONTEND_QuickAppHero.Services
{
    public record ProductAddedMessage(int RestaurantId);
    public record ProductDeletedMessage(int RestaurantId);
    public record ProductModifiedMessage(int idProduct);
}
