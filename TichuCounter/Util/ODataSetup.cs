using Microsoft.AspNetCore.OData;
using Microsoft.OData.ModelBuilder;
using TichuCounter.Model.Entity;

namespace TichuCounter.Util;

public static class ODataSetup
{
    public static Action<ODataOptions> Action()
    {
        var odataBuilder = new ODataConventionModelBuilder();

        odataBuilder.EntitySet<GameEntity>(TichuCounterConstant.Game);
        odataBuilder.EntitySet<RoundEntity>(TichuCounterConstant.Round);
        odataBuilder.EntitySet<SeatEntity>(TichuCounterConstant.Seat);
        odataBuilder.EntitySet<PlayerEntity>(TichuCounterConstant.Player);
        odataBuilder.EntitySet<GroupEntity>(TichuCounterConstant.Group);

        odataBuilder.EnableLowerCamelCase();

        var edmModel = odataBuilder.GetEdmModel();

        return options =>
        {
            options.TimeZone = TimeZoneInfo.Utc;
            options.Select().Filter().Count().OrderBy().Expand().SetMaxTop(100).AddRouteComponents(TichuCounterConstant.OData, edmModel);
        };
    }
}
