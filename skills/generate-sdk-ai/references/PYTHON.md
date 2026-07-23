# Python

## Model specification
Every model file (that is not an enum) must contain the following:
- Docstrings for every field and method, forcing required fields to be set (like the `odata_type`)
- Kiota imports from `kiota_abstractions.serialization`
- Class inheritance from `Parsable` and other parent classes if needed (ex: `AdditionalDataHolder` for `additional_data` field)
- Override `GetFieldDeserializers` to pass the model class to the object value and `Serialize`
- A `CreateFromDiscriminatorValue` factory method on every subtype generated.
Example:

```python
from dataclasses import dataclass, field
from kiota_abstractions.serialization import AdditionalDataHolder, Parsable, ParseNode, SerializationWriter
from typing import Any, Optional, Union

@dataclass
class Event(OutlookItem, Parsable):

    # The OdataType property
    odata_type: Optional[str] = "#microsoft.graph.event"

    @staticmethod
    def create_from_discriminator_value(parse_node: ParseNode) -> Event:
        if parse_node is None:
            raise TypeError("parse_node cannot be null.")
        return Event()

    def get_field_deserializers(self,) -> dict[str, Callable[[ParseNode], None]]:
        from .attachment import Attachment
        fields: dict[str, Callable[[Any], None]] = {
            "attachments": lambda n : setattr(self, 'attachments', n.get_collection_of_object_values(Attachment))}
        super_fields = super().get_field_deserializers()
        fields.update(super_fields)
        return fields

    def serialize(self,writer: SerializationWriter) -> None:
        if writer is None:
            raise TypeError("writer cannot be null.")
        super().serialize(writer)
        writer.write_collection_of_object_values("attachments", self.attachments)
```

## Graph Service Client specification
- Register the serialization and desearialization factories
```python
from kiota_abstractions.api_client_builder import (
    enable_backing_store_for_serialization_writer_factory,
    register_default_deserializer,
    register_default_serializer,
)
from kiota_serialization_json.json_parse_node_factory import JsonParseNodeFactory
from kiota_serialization_json.json_serialization_writer_factory import JsonSerializationWriterFactory

class GraphServiceClient:
    @property
    def users(self) -> UsersRequestBuilder:
        return UsersRequestBuilder(self.request_adapter, self.path_parameters)
    
    def __init__(self, request_adapter: RequestAdapter, base_url: str = GRAPH_BASE_URL) -> None:
        self.path_parameters: dict[str, Any] = {"baseurl": base_url}
        self.request_adapter: RequestAdapter = request_adapter
        request_adapter.base_url = base_url
        register_default_serializer(JsonSerializationWriterFactory)
        register_default_deserializer(JsonParseNodeFactory)
```

## Request Builder Specification
Every request builder must contain the following:
- Docstrings for every field and method
- Constructor that inherits from `BaseRequestBuilder`
- Async method that sends the request and catches `"XXX"` to `ODataError`
- RequestInformation that builds the request
- WithUrl is optional - include only for endpoints that return `@odata.nextLink` collections
```python
from dataclasses import dataclass, field
from kiota_abstractions.base_request_builder import BaseRequestBuilder
from kiota_abstractions.base_request_configuration import RequestConfiguration
from kiota_abstractions.default_query_parameters import QueryParameters
from kiota_abstractions.get_path_parameters import get_path_parameters
from kiota_abstractions.method import Method
from kiota_abstractions.request_adapter import RequestAdapter
from kiota_abstractions.request_information import RequestInformation
from kiota_abstractions.request_option import RequestOption
from kiota_abstractions.serialization import Parsable, ParsableFactory
from typing import Any, Optional, Union

class UsersRequestBuilder(BaseRequestBuilder):
    def __init__(self,request_adapter: RequestAdapter, path_parameters: Union[str, dict[str, Any]]) -> None:
        super().__init__(request_adapter, "{+baseurl}/users{?%24count,%24expand,%24filter,%24orderby,%24search,%24select,%24top}", path_parameters)
    
    async def get(self,request_configuration: Optional[RequestConfiguration[UsersRequestBuilderGetQueryParameters]] = None) -> Optional[UserCollectionResponse]:
        request_info = self.to_get_request_information(
            request_configuration
        )
        from ..models.o_data_errors.o_data_error import ODataError

        error_mapping: dict[str, type[ParsableFactory]] = {
            "XXX": ODataError,
        }
        if not self.request_adapter:
            raise Exception("Http core is null") 
        from ..models.user_collection_response import UserCollectionResponse
        return await self.request_adapter.send_async(request_info, UserCollectionResponse, error_mapping)

    def to_get_request_information(self,request_configuration: Optional[RequestConfiguration[UsersRequestBuilderGetQueryParameters]] = None) -> RequestInformation:
        request_info = RequestInformation(Method.GET, self.url_template, self.path_parameters)
        request_info.configure(request_configuration)
        request_info.headers.try_add("Accept", "application/json")
        return request_info

    def with_url(self,raw_url: str) -> UsersRequestBuilder:
        if raw_url is None:
            raise TypeError("raw_url cannot be null.")
        return UsersRequestBuilder(self.request_adapter, raw_url)

    @dataclass
    class UsersRequestBuilderGetQueryParameters():
        count: Optional[bool] = None
```
