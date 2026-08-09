using Microsoft.Extensions.DependencyInjection;
using SA.Automate.Brickset.Actions;
using SA.Automate.Brickset.Connection;
using Umbraco.Automate.Core.Actions;
using Umbraco.Automate.Core.Connections;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace SA.Automate.Brickset.Configuration;

/// <summary>
/// Registers all Brickset Automate services with the Umbraco dependency injection container.
/// This composer wires up the connection types and available actions.
/// </summary>
public class BricksetComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        // Register the Brickset connection type so it appears in Umbraco Automate connections
        builder.WithCollectionBuilder<ConnectionTypeCollectionBuilder>()
            .Add<BricksetConnectionType>();

        // Register the Get Set By Number, Search Sets, and Save Set To Content actions so they
        // are available in Umbraco Automate workflows
        builder.WithCollectionBuilder<ActionCollectionBuilder>()
            .Add<GetSetByNumberAction>()
            .Add<SearchSetsAction>()
            .Add<SaveSetToContentAction>();
    }
}
