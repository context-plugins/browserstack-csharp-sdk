<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessKey — operations

Accessor: `client.AccessKey` · Source: `src/Browserstack/Api/AccessKey.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### RecycleAccessKey

- **Auth**: `options.BasicAuth`
- **Signature**: `RecycleAccessKey(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AutomateRecycleKeyJsonResponse`
- **Result**: `Task<ApiResult<AutomateRecycleKeyJsonResponse, RawError>> RecycleAccessKeyAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `AutomateRecycleKeyJsonResponse` | `src/Browserstack/Models/AutomateRecycleKeyJsonResponse.cs` |

