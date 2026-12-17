using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TichuCounter.Util;

#region Common Part

public class ODataOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Parameters ??= [];

        if (context.ApiDescription.ActionDescriptor is ControllerActionDescriptor descriptor &&
            descriptor.FilterDescriptors.Any(filter => filter.Filter is EnableQueryAttribute) &&
            descriptor.AttributeRouteInfo is { Template: not null } && !descriptor.AttributeRouteInfo.Template.Contains("$count"))
        {
            operation.Parameters.Add(CreateStringQueryParameter("$select", "Returns only the selected properties."));
            operation.Parameters.Add(CreateStringQueryParameter("$filter", "Filter the response with OData filter queries."));
            operation.Parameters.Add(CreateStringQueryParameter("$top", "Number of objects to return."));
            operation.Parameters.Add(CreateStringQueryParameter("$skip", "Number of objects to skip in the current order."));
            operation.Parameters.Add(CreateStringQueryParameter("$orderby", "Define the order by one or more fields."));
            operation.Parameters.Add(CreateStringQueryParameter("$expand", "Expand to related entities."));
        }
    }

    private static OpenApiParameter CreateStringQueryParameter(string name, string description)
    {
        return new OpenApiParameter
        {
            Name = name,
            In = ParameterLocation.Query,
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
            },
            Description = description,
            Required = false
        };
    }
}

#endregion // Common Part
