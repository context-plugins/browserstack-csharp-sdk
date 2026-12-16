<!-- Generated file — do not edit; regenerated with the SDK. -->

# Browsers — operations

Accessor: `client.Browsers` · Source: `src/Browserstack/Api/Browsers.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetBrowsers

- **Auth**: `options.BasicAuth`
- **Signature**: `GetBrowsers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Browser>`
- **Result**: `Task<ApiResult<IReadOnlyList<Browser>, RawError>> GetBrowsersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Browser` | `src/Browserstack/Models/Browser.cs` |

