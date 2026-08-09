using System.Linq;
using Microsoft.Extensions.Logging;
using Umbraco.Automate.Core.Actions;
using Umbraco.Automate.Core.Security;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Entities;
using Umbraco.Cms.Core.Models.Membership;
using Umbraco.Cms.Core.Scoping;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;

namespace SA.Automate.Brickset.Actions;

/// <summary>
/// Umbraco Automate action that writes fields from a Brickset set lookup onto a content item's
/// properties (a draft save). Property aliases are hardcoded below; a field with a supplied
/// value is silently skipped if the target content type doesn't have that property, so callers
/// only need the properties for the fields they actually use — combine with a Publish Content
/// step in a subsequent step to publish the result.
/// </summary>
[Action("brickset.SaveSetToContent", "Save Set To Content",
    Description = "Writes fields from a Brickset set lookup onto a content item's properties (draft save)",
    Group = "LEGO",
    Icon = "icon-document",
    RequiredSections = ["content"],
    RequiredPermissions = ["Umb.Document.Update"])]
public sealed class SaveSetToContentAction : ActionBase<SaveSetToContentSettings, SaveSetToContentOutput>, ICmsAction
{
    /// <summary>
    /// Outcome emitted when the content item does not exist.
    /// </summary>
    public const string OutcomeNotFound = "notFound";

    // Hardcoded Umbraco property aliases the fields below are written to. A field with a
    // supplied value is skipped (not a failure) if the content type doesn't have the matching
    // property - rename these constants' values to match your content type if they differ.
    private const string PropertyAliasSetId = "bricksetSetId"; // Assumed property alias for Brickset's internal numeric set ID
    private const string PropertyAliasName = "bricksetName"; // Assumed property alias for the set's display name
    private const string PropertyAliasSetNumber = "bricksetSetNumber"; // Assumed property alias for the LEGO set number, e.g. "71043-1"
    private const string PropertyAliasYear = "bricksetYear"; // Assumed property alias for the release year
    private const string PropertyAliasTheme = "bricksetTheme"; // Assumed property alias for the theme, e.g. "Star Wars"
    private const string PropertyAliasSubtheme = "bricksetSubtheme"; // Assumed property alias for the subtheme
    private const string PropertyAliasPieces = "bricksetPieces"; // Assumed property alias for the piece count
    private const string PropertyAliasMinifigs = "bricksetMinifigs"; // Assumed property alias for the minifig count
    private const string PropertyAliasImageUrl = "bricksetImageUrl"; // Assumed property alias for the full-size image URL
    private const string PropertyAliasThumbnailUrl = "bricksetThumbnailUrl"; // Assumed property alias for the thumbnail image URL
    private const string PropertyAliasBricksetUrl = "bricksetUrl"; // Assumed property alias for the set's Brickset page URL
    private const string PropertyAliasRating = "bricksetRating"; // Assumed property alias for the average user rating
    private const string PropertyAliasReviewCount = "bricksetReviewCount"; // Assumed property alias for the review count
    private const string PropertyAliasPackagingType = "bricksetPackagingType"; // Assumed property alias for the packaging type, e.g. "Box"
    private const string PropertyAliasAvailability = "bricksetAvailability"; // Assumed property alias for the availability, e.g. "Retail"
    private const string PropertyAliasInstructionsCount = "bricksetInstructionsCount"; // Assumed property alias for the instructions count
    private const string PropertyAliasAgeMin = "bricksetAgeMin"; // Assumed property alias for the minimum recommended age
    private const string PropertyAliasAgeMax = "bricksetAgeMax"; // Assumed property alias for the maximum recommended age
    private const string PropertyAliasDimensionsHeight = "bricksetDimensionsHeight"; // Assumed property alias for the packaging height (cm)
    private const string PropertyAliasDimensionsWidth = "bricksetDimensionsWidth"; // Assumed property alias for the packaging width (cm)
    private const string PropertyAliasDimensionsDepth = "bricksetDimensionsDepth"; // Assumed property alias for the packaging depth (cm)
    private const string PropertyAliasDimensionsWeight = "bricksetDimensionsWeight"; // Assumed property alias for the packaging weight (g)
    private const string PropertyAliasEan = "bricksetEan"; // Assumed property alias for the EAN barcode
    private const string PropertyAliasUpc = "bricksetUpc"; // Assumed property alias for the UPC barcode
    private const string PropertyAliasRetailPriceUs = "bricksetRetailPriceUs"; // Assumed property alias for the US retail price (USD)
    private const string PropertyAliasRetailPriceUk = "bricksetRetailPriceUk"; // Assumed property alias for the UK retail price (GBP)
    private const string PropertyAliasRetailPriceCa = "bricksetRetailPriceCa"; // Assumed property alias for the Canadian retail price (CAD)
    private const string PropertyAliasRetailPriceDe = "bricksetRetailPriceDe"; // Assumed property alias for the German retail price (EUR)
    private const string PropertyAliasLastUpdated = "bricksetLastUpdated"; // Assumed property alias for Brickset's last-updated timestamp
    private const string PropertyAliasProductDescription = "bricksetProductDescription"; // Assumed rich-text-editor property alias for the composed product description

    private readonly IContentService _contentService;
    private readonly IUserIdKeyResolver _userIdKeyResolver;
    private readonly IBackOfficeSecurityAccessor _backOfficeSecurityAccessor;
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly ICoreScopeProvider _scopeProvider;
    private readonly IAutomationActionAuthorizer _authorizer;
    private readonly ILogger<SaveSetToContentAction> _logger;

    public SaveSetToContentAction(
        ActionInfrastructure infrastructure,
        IContentService contentService,
        IUserIdKeyResolver userIdKeyResolver,
        IBackOfficeSecurityAccessor backOfficeSecurityAccessor,
        IUmbracoContextFactory umbracoContextFactory,
        ICoreScopeProvider scopeProvider,
        IAutomationActionAuthorizer authorizer,
        ILogger<SaveSetToContentAction> logger)
        : base(infrastructure)
    {
        _contentService = contentService;
        _userIdKeyResolver = userIdKeyResolver;
        _backOfficeSecurityAccessor = backOfficeSecurityAccessor;
        _umbracoContextFactory = umbracoContextFactory;
        _scopeProvider = scopeProvider;
        _authorizer = authorizer;
        _logger = logger;
    }

    /// <summary>
    /// Executes the action by writing every supplied field onto the target content item's
    /// properties (and optionally its node name), then saving the item as a draft.
    /// </summary>
    public override async Task<ActionResult> ExecuteAsync(
        ActionContext context,
        CancellationToken cancellationToken)
    {
        var settings = context.GetSettings<SaveSetToContentSettings>();

        if (string.IsNullOrWhiteSpace(settings.ContentKey) || !Guid.TryParse(settings.ContentKey, out var contentKey))
        {
            return ActionResult.Failed(
                new ArgumentException($"Invalid or missing content key: '{settings.ContentKey}'."),
                StepRunErrorCategory.Validation);
        }

        var authorizationFailure = await _authorizer.AuthorizeContentOrFailAsync(contentKey, RequiredPermissions, cancellationToken);
        if (authorizationFailure is not null)
        {
            return authorizationFailure;
        }

        // Resolve the saving user before opening the content scope below, so nothing is awaited
        // while that scope is open - awaiting mid-scope risks the ambient scope not flowing back
        // correctly if the continuation resumes on a different thread (see the scope nesting
        // note further down).
        var backOfficeSecurity = _backOfficeSecurityAccessor.BackOfficeSecurity;
        var savingUserKey = backOfficeSecurity?.CurrentUser?.Key
            ?? (context.ExecutionContext ?? throw new InvalidOperationException(
                "No backoffice identity available. Ensure the automation is running within a workspace with a valid service account."))
                .ServiceAccountKey;
        var savingUserId = await _userIdKeyResolver.GetAsync(savingUserKey);

        // Actions can run outside a normal HTTP request (e.g. dispatched by the workflow engine
        // on its own background thread), where there is no ambient scope for GetById/Save to
        // implicitly join. Umbraco's own background jobs (e.g. ScheduledPublishingJob) nest an
        // explicit ICoreScopeProvider scope inside EnsureUmbracoContext() for exactly this
        // reason, rather than relying on each content-service call to open/close its own scope -
        // letting them do so independently is what produces "ambient scope" / stale-transaction
        // errors when no scope was already ambient.
        using var umbracoContextReference = _umbracoContextFactory.EnsureUmbracoContext();
        using var scope = _scopeProvider.CreateCoreScope();

        // Cast through IContentServiceBase<IContent> rather than calling GetById(Guid) directly
        // on IContentService: newer Umbraco versions dropped the direct redeclaration from
        // IContentService, leaving it only on the base interface, which breaks a direct call at
        // runtime against hosts newer than the Umbraco.Cms.Core version this was built against.
        var content = ((IContentServiceBase<IContent>)_contentService).GetById(contentKey);

        if (content is null)
        {
            _logger.LogDebug("Automation {AutomationId} / Run {RunId}: Content {ContentKey} not found.",
                context.AutomationId, context.RunId, contentKey);

            return SuccessWithOutcome(OutcomeNotFound, new SaveSetToContentOutput
            {
                ContentKey = contentKey,
                Culture = settings.Culture,
                Segment = settings.Segment,
            });
        }

        var culture = NormaliseCulture(settings.Culture, content);
        var segment = string.IsNullOrWhiteSpace(settings.Segment) ? null : settings.Segment;

        var nodeNameUpdated = false;
        if (!string.IsNullOrWhiteSpace(settings.NodeName))
        {
            content.SetCultureName(settings.NodeName, culture);
            nodeNameUpdated = true;
        }

        var updatedAliases = new List<string>();
        var skippedAliases = new List<string>();
        var anyValueSupplied = false;

        // Values are written as strings and left for the target property editor to coerce (e.g.
        // a Number editor parses "1234" itself), since only string settings fields support
        // ${ binding } expressions - see SaveSetToContentSettings. Not every content type will
        // have every hardcoded property alias, so a field with a supplied value is skipped
        // (rather than failing the whole action) when the content type doesn't have that
        // property - callers only need to add the properties for the fields they actually use.
        void SetIfNotBlank(string propertyAlias, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            anyValueSupplied = true;

            if (!content.HasProperty(propertyAlias))
            {
                _logger.LogDebug("Automation {AutomationId} / Run {RunId}: Property {PropertyAlias} not found on {ContentTypeAlias}; skipping.",
                    context.AutomationId, context.RunId, propertyAlias, content.ContentType.Alias);
                skippedAliases.Add(propertyAlias);
                return;
            }

            content.SetValue(propertyAlias, value, culture, segment);
            updatedAliases.Add(propertyAlias);
        }

        SetIfNotBlank(PropertyAliasSetId, settings.SetId);
        SetIfNotBlank(PropertyAliasName, settings.Name);
        SetIfNotBlank(PropertyAliasSetNumber, settings.SetNumber);
        SetIfNotBlank(PropertyAliasYear, settings.Year);
        SetIfNotBlank(PropertyAliasTheme, settings.Theme);
        SetIfNotBlank(PropertyAliasSubtheme, settings.Subtheme);
        SetIfNotBlank(PropertyAliasPieces, settings.Pieces);
        SetIfNotBlank(PropertyAliasMinifigs, settings.Minifigs);
        SetIfNotBlank(PropertyAliasImageUrl, settings.ImageUrl);
        SetIfNotBlank(PropertyAliasThumbnailUrl, settings.ThumbnailUrl);
        SetIfNotBlank(PropertyAliasBricksetUrl, settings.BricksetUrl);
        SetIfNotBlank(PropertyAliasRating, settings.Rating);
        SetIfNotBlank(PropertyAliasReviewCount, settings.ReviewCount);
        SetIfNotBlank(PropertyAliasPackagingType, settings.PackagingType);
        SetIfNotBlank(PropertyAliasAvailability, settings.Availability);
        SetIfNotBlank(PropertyAliasInstructionsCount, settings.InstructionsCount);
        SetIfNotBlank(PropertyAliasAgeMin, settings.AgeMin);
        SetIfNotBlank(PropertyAliasAgeMax, settings.AgeMax);
        SetIfNotBlank(PropertyAliasDimensionsHeight, settings.DimensionsHeight);
        SetIfNotBlank(PropertyAliasDimensionsWidth, settings.DimensionsWidth);
        SetIfNotBlank(PropertyAliasDimensionsDepth, settings.DimensionsDepth);
        SetIfNotBlank(PropertyAliasDimensionsWeight, settings.DimensionsWeight);
        SetIfNotBlank(PropertyAliasEan, settings.Ean);
        SetIfNotBlank(PropertyAliasUpc, settings.Upc);
        SetIfNotBlank(PropertyAliasRetailPriceUs, settings.RetailPriceUs);
        SetIfNotBlank(PropertyAliasRetailPriceUk, settings.RetailPriceUk);
        SetIfNotBlank(PropertyAliasRetailPriceCa, settings.RetailPriceCa);
        SetIfNotBlank(PropertyAliasRetailPriceDe, settings.RetailPriceDe);
        SetIfNotBlank(PropertyAliasLastUpdated, settings.LastUpdated);
        SetIfNotBlank(PropertyAliasProductDescription, settings.ProductDescription);

        if (updatedAliases.Count == 0 && !nodeNameUpdated)
        {
            var message = anyValueSupplied
                ? "None of the supplied fields correspond to a property on this content type."
                : "At least one field value must be provided.";

            return ActionResult.Failed(new ArgumentException(message), StepRunErrorCategory.Validation);
        }

        var saveResult = _contentService.Save(content, savingUserId, null);

        if (!saveResult.Success)
        {
            return ActionResult.Failed(
                new InvalidOperationException($"Failed to save content '{contentKey}': {saveResult.Result}"),
                MapErrorCategory(saveResult.Result));
        }

        scope.Complete();

        _logger.LogInformation("Automation {AutomationId} / Run {RunId}: Updated {PropertyCount} propert{Suffix} on content {ContentKey}.",
            context.AutomationId, context.RunId, updatedAliases.Count, updatedAliases.Count == 1 ? "y" : "ies", contentKey);

        return Success(new SaveSetToContentOutput
        {
            ContentKey = contentKey,
            Culture = culture,
            Segment = segment,
            UpdatedPropertyAliases = updatedAliases,
            SkippedPropertyAliases = skippedAliases,
            NodeNameUpdated = nodeNameUpdated,
        });
    }

    private static string? NormaliseCulture(string? requested, IContent content)
    {
        if (!content.ContentType.Variations.HasFlag(ContentVariation.Culture))
        {
            return null;
        }

        return string.IsNullOrWhiteSpace(requested)
            ? content.AvailableCultures.FirstOrDefault()
            : requested;
    }

    private static StepRunErrorCategory MapErrorCategory(OperationResultType status) => status switch
    {
        OperationResultType.FailedCannot => StepRunErrorCategory.Validation,
        OperationResultType.FailedCancelledByEvent => StepRunErrorCategory.Cancelled,
        OperationResultType.FailedExceptionThrown => StepRunErrorCategory.Unknown,
        _ => StepRunErrorCategory.Unknown,
    };
}
