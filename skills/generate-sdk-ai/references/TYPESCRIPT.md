# Typescript

## Model specification
Two files for models: `oDataErrors/index.js` and the rest go into `index.js`
- Docstrings for every field and method, forcing required fields to be set
- Kiota helper imports from `@microsoft/kiota-abstractions`
- Interface inheritance from `Parsable` and other parent classes if needed (ex: `AdditionalDataHolder` for `AdditionalData` field)
- Every interface has a serialize, deserializeInto, and createFromDiscriminatorValue function

```typescript
import { type AdditionalDataHolder, type DateOnly, type Parsable, type ParseNode, type SerializationWriter } from '@microsoft/kiota-abstractions';

export interface Attachment extends Entity, Parsable {
    contentType?: string | null;
}

// @ts-ignore
export function serializeAttachment(writer: SerializationWriter, attachment: Partial<Attachment> | undefined | null = {}, isSerializingDerivedType: boolean = false) : void {
    serializeEntity(writer, attachment, isSerializingDerivedType)
    writer.writeStringValue("contentType", attachment.contentType);
    switch (attachment.odataType) {
        case "#microsoft.graph.fileAttachment":
            serializeFileAttachment(writer, attachment, true);
        break;
    }
}

// @ts-ignore
export function createAttachmentFromDiscriminatorValue(parseNode: ParseNode | undefined) : ((instance?: Parsable) => Record<string, (node: ParseNode) => void>) {
    const mappingValueNode = parseNode?.getChildNode("@odata.type");
    if (mappingValueNode) {
        const mappingValue = mappingValueNode.getStringValue();
        if (mappingValue) {
            switch (mappingValue) {
                case "#microsoft.graph.fileAttachment":
                    return deserializeIntoFileAttachment;
            }
        }
    }
    return deserializeIntoAttachment;
}

// @ts-ignore
export function deserializeIntoAttachment(attachment: Partial<Attachment> | undefined = {}) : Record<string, (node: ParseNode) => void> {
    return {
        ...deserializeIntoEntity(attachment),
        "contentType": n => { attachment.contentType = n.getStringValue(); },
    }
}
```

## Graph Service Client specification
- Register the serialization and deserialization factories
```typescript
// @ts-ignore
import { apiClientProxifier, ParseNodeFactoryRegistry, SerializationWriterFactoryRegistry, type BaseRequestBuilder, type KeysToExcludeForNavigationMetadata, type NavigationMetadata, type RequestAdapter } from '@microsoft/kiota-abstractions';
// @ts-ignore
import { FormParseNodeFactory, FormSerializationWriterFactory } from '@microsoft/kiota-serialization-form';
// @ts-ignore
import { JsonParseNodeFactory, JsonSerializationWriterFactory } from '@microsoft/kiota-serialization-json';
// @ts-ignore
import { MultipartSerializationWriterFactory } from '@microsoft/kiota-serialization-multipart';
// @ts-ignore
import { TextParseNodeFactory, TextSerializationWriterFactory } from '@microsoft/kiota-serialization-text';
if (parseNodeFactoryRegistry.registerDefaultDeserializer) {
    parseNodeFactoryRegistry.registerDefaultDeserializer(JsonParseNodeFactory, backingStoreFactory);
    parseNodeFactoryRegistry.registerDefaultDeserializer(TextParseNodeFactory, backingStoreFactory);
    parseNodeFactoryRegistry.registerDefaultDeserializer(FormParseNodeFactory, backingStoreFactory);
}
    
if (serializationWriterFactory.registerDefaultSerializer) {
    serializationWriterFactory.registerDefaultSerializer(JsonSerializationWriterFactory);
    serializationWriterFactory.registerDefaultSerializer(TextSerializationWriterFactory);
    serializationWriterFactory.registerDefaultSerializer(FormSerializationWriterFactory);
    serializationWriterFactory.registerDefaultSerializer(MultipartSerializationWriterFactory);
}
```

## Request Builder Specification
For each endpoint include a request builder that contains:
- The request builder as an `interface` that extends `BaseRequestBuilder<TSelf>`
- Docstrings on every field and method
- A `RequestsMetadata` constant that wires each operation: `uriTemplate`, `responseBodyContentType`, `errorMappings` mapping `XXX` to `createODataErrorFromDiscriminatorValue`, and `adapterMethodName`. 
- WithUrl is optional - include only for endpoints that return `@odata.nextLink` collections
```typescript
// @ts-ignore
import { createODataErrorFromDiscriminatorValue, type ODataError } from '../../models/oDataErrors/index.js';
// @ts-ignore
import { createMessageFromDiscriminatorValue, serializeMessage, type Message } from '../../models/index.js';
// @ts-ignore
import { type AdditionalDataHolder, type BaseRequestBuilder, type Parsable, type ParsableFactory, type ParseNode, type RequestConfiguration, type RequestInformation, type RequestsMetadata, type SerializationWriter } from '@microsoft/kiota-abstractions';

export interface SendMailRequestBuilder extends BaseRequestBuilder<SendMailRequestBuilder> {
     post(body: SendMailPostRequestBody, requestConfiguration?: RequestConfiguration<object> | undefined) : Promise<void>;
     toPostRequestInformation(body: SendMailPostRequestBody, requestConfiguration?: RequestConfiguration<object> | undefined) : RequestInformation;
}

export const SendMailRequestBuilderRequestsMetadata: RequestsMetadata = {
    post: {
        uriTemplate: SendMailRequestBuilderUriTemplate,
        responseBodyContentType: "application/json",
        errorMappings: {
            XXX: createODataErrorFromDiscriminatorValue as ParsableFactory<Parsable>,
        },
        adapterMethodName: "sendNoResponseContent",
    },
};
```