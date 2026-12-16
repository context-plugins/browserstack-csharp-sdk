<!-- Generated file — do not edit; regenerated with the SDK. -->

# Builds — operations

Accessor: `client.Builds` · Source: `src/Browserstack/Api/Builds.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteBuild

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteBuild(DeleteBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BuildId`
- **Returns**: `StatusMessage`
- **Result**: `Task<ApiResult<StatusMessage, RawError>> DeleteBuildAsResult(DeleteBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteBuildRequest` | `src/Browserstack/Requests/Builds/DeleteBuildRequest.cs` |
| `StatusMessage` | `src/Browserstack/Models/StatusMessage.cs` |

### ListBuilds

- **Auth**: `options.BasicAuth`
- **Signature**: `ListBuilds(ListBuildsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `status` ← `Status`
- **Returns**: `IReadOnlyList<Build>`
- **Result**: `Task<ApiResult<IReadOnlyList<Build>, RawError>> ListBuildsAsResult(ListBuildsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBuildsRequest` | `src/Browserstack/Requests/Builds/ListBuildsRequest.cs` |
| `Status` | `src/Browserstack/Models/Enums/Status.cs` |
| `Build` | `src/Browserstack/Models/Build.cs` |

### UpdateBuild

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateBuild(UpdateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BuildId`, `Body`
- **Returns**: `Build`
- **Result**: `Task<ApiResult<Build, RawError>> UpdateBuildAsResult(UpdateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateBuildRequest` | `src/Browserstack/Requests/Builds/UpdateBuildRequest.cs` |
| `AutomateBuildsJsonRequest` | `src/Browserstack/Models/AutomateBuildsJsonRequest.cs` |
| `Build` | `src/Browserstack/Models/Build.cs` |

