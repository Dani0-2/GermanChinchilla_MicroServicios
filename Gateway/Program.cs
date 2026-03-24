using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

var routes = new[]
{
    new RouteConfig
    {
        RouteId = "productsRoute",
        ClusterId = "productsCluster",
        Match = new RouteMatch
        {
            Path = "/api/products/{**catch-all}"
        },
        Transforms = new[]
        {
            new Dictionary<string, string>
            {
                { "PathPattern", "/products/{**catch-all}" }
            }
        }
    },
    new RouteConfig
    {
        RouteId = "customersRoute",
        ClusterId = "customersCluster",
        Match = new RouteMatch
        {
            Path = "/api/customers/{**catch-all}"
        },
        Transforms = new[]
        {
            new Dictionary<string, string>
            {
                { "PathPattern", "/customers/{**catch-all}" }
            }
        }
    },
    new RouteConfig
    {
        RouteId = "ordersRoute",
        ClusterId = "ordersCluster",
        Match = new RouteMatch
        {
            Path = "/api/orders/{**catch-all}"
        },
        Transforms = new[]
        {
            new Dictionary<string, string>
            {
                { "PathPattern", "/orders/{**catch-all}" }
            }
        }
    }
};

var clusters = new[]
{
    new ClusterConfig
    {
        ClusterId = "productsCluster",
        Destinations = new Dictionary<string, DestinationConfig>
        {
            { "destination1", new DestinationConfig { Address = "http://productservice:8080/" } }
        }
    },
    new ClusterConfig
    {
        ClusterId = "customersCluster",
        Destinations = new Dictionary<string, DestinationConfig>
        {
            { "destination1", new DestinationConfig { Address = "http://customerservice:8080/" } }
        }
    },
    new ClusterConfig
    {
        ClusterId = "ordersCluster",
        Destinations = new Dictionary<string, DestinationConfig>
        {
            { "destination1", new DestinationConfig { Address = "http://orderservice:8080/" } }
        }
    }
};

builder.Services.AddReverseProxy()
    .LoadFromMemory(routes, clusters);

var app = builder.Build();

app.MapReverseProxy();

app.Run();