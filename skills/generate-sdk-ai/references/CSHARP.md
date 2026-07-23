# CSharp 

## Model specification
Every model file (that is not an enum) must contain the following:
- Docstrings for every field and method, forcing required fields to be set
- Kiota helper imports `Kiota.Abstractions.Extensions` and `Kiota.Abstractions.Serialization`
- Class inheritance from `IParsable` and other parent classes if needed (ex: `IAdditionalDataHolder` for `AdditionalData` field)
- A constructor that inherits from `base()` and states the `OdataType` as the `#microsoft.graph` model
- override `GetFieldDeserializers` and `Serialize`
- A `CreateFromDiscriminatorValue` factory method on every subtype generated.
Example:
```csharp
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;
namespace CalendarApp.GraphClient.Models
{
    public partial class Event : CalendarApp.GraphClient.Models.OutlookItem, IParsable
    {
        public bool? AllowNewTimeProposals { get; set; }
    }

    public Event() : base()
    {
        OdataType = "#microsoft.graph.event";
    }

    public static Message CreateFromDiscriminatorValue(IParseNode parseNode)
    {
        _ = parseNode;
        var mappingValue = parseNode.GetChildNode("@odata.type")?.GetStringValue();
        return mappingValue switch
        {
            "#microsoft.graph.eventMessage" => new EventMessage(),
            _ => new Message(),
        };
    }

    public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers(){}

    public override void Serialize(ISerializationWriter writer){}
}
```

## Graph Service Client specification
- Register the serializer and deserializer
```csharp
using Microsoft.Kiota.Authentication.Azure;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Microsoft.Kiota.Serialization.Json;
using Microsoft.Kiota.Serialization.Text;
using Microsoft.Kiota.Serialization.Form;
using Microsoft.Kiota.Serialization.Multipart;
ApiClientBuilder.RegisterDefaultSerializer<JsonSerializationWriterFactory>();
ApiClientBuilder.RegisterDefaultSerializer<TextSerializationWriterFactory>();
ApiClientBuilder.RegisterDefaultSerializer<FormSerializationWriterFactory>();
ApiClientBuilder.RegisterDefaultSerializer<MultipartSerializationWriterFactory>();
ApiClientBuilder.RegisterDefaultDeserializer<JsonParseNodeFactory>();
ApiClientBuilder.RegisterDefaultDeserializer<TextParseNodeFactory>();
ApiClientBuilder.RegisterDefaultDeserializer<FormParseNodeFactory>();
```

## Request Builder specification
Every request builder must contain the following:
- Docstrings for every field and method
- Two constructors that inherit from `base`: one taking `Dictionary<string, object> pathParameters` for resolved path segments and one taking `string rawUrl` for paginated collections.
- Async method that sends the request and catches `"XXX"` to `ODataError.CreateFromDiscriminatorValue`
- RequestInformation that builds the request
- WithUrl is optional - include only for endpoints that return `@odata.nextLink` collections
```csharp
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions;
public partial class CreateUploadSessionRequestBuilder : BaseRequestBuilder
{
    public CreateUploadSessionRequestBuilder(Dictionary<string, object> pathParameters, IRequestAdapter requestAdapter) : base(requestAdapter, "{+baseurl}/me/messages/{message%2Did}/createUploadSession", pathParameters)
    {}

    public CreateUploadSessionRequestBuilder(string rawUrl, IRequestAdapter requestAdapter) : base(requestAdapter, "{+baseurl}/me/messages/{message%2Did}/createUploadSession", rawUrl)
    {} 

    public async Task<> PostAsync(CreateUploadSessionPostRequestBody body, Action<RequestConfiguration<DefaultQueryParameters>>? requestConfiguration = default, CancellationToken cancellationToken = default)
    {
        var requestInfo = ToPostRequestInformation(body, requestConfiguration);
        var errorMapping = new Dictionary<string, ParsableFactory<IParsable>>
        {
            { "XXX", ODataError.CreateFromDiscriminatorValue },
        };
        await RequestAdapter.SendNoContentAsync(requestInfo, errorMapping, cancellationToken).ConfigureAwait(false);
    }

    public RequestInformation ToPostRequestInformation(CreateUploadSessionPostRequestBody body, Action<RequestConfiguration<DefaultQueryParameters>>? requestConfiguration = default)
    {}

    public CreateUploadSessionRequestBuilder WithUrl(string rawUrl)
    {
        return new CreateUploadSessionRequestBuilder(rawUrl, RequestAdapter);
    }
}
```
