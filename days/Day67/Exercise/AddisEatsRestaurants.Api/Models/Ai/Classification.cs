namespace AddisEatsRestaurants.Api.Models.Ai;

    public record Classification(
        ComplaintCategory Category,
        double Confidence
);