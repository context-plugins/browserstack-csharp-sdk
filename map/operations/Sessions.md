<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sessions — operations

Accessor: `client.Sessions` · Source: `src/Browserstack/Api/Sessions.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSession

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteSession(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `StatusMessage`
- **Result**: `Task<ApiResult<StatusMessage, RawError>> DeleteSessionAsResult(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteSessionRequest` | `src/Browserstack/Requests/Sessions/DeleteSessionRequest.cs` |
| `StatusMessage` | `src/Browserstack/Models/StatusMessage.cs` |

### GetSession

- **Auth**: `options.BasicAuth`
- **Signature**: `GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `Session`
- **Result**: `Task<ApiResult<Session, RawError>> GetSessionAsResult(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSessionRequest` | `src/Browserstack/Requests/Sessions/GetSessionRequest.cs` |
| `Session` | `src/Browserstack/Models/Session.cs` |

### GetSessionConsoleLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `GetSessionConsoleLogs(GetSessionConsoleLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RawError>> GetSessionConsoleLogsAsResult(GetSessionConsoleLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSessionConsoleLogsRequest` | `src/Browserstack/Requests/Sessions/GetSessionConsoleLogsRequest.cs` |

### GetSessionLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `GetSessionLogs(GetSessionLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RawError>> GetSessionLogsAsResult(GetSessionLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSessionLogsRequest` | `src/Browserstack/Requests/Sessions/GetSessionLogsRequest.cs` |

### GetSessionNetworkLogs

- **Auth**: `options.BasicAuth`
- **Signature**: `GetSessionNetworkLogs(GetSessionNetworkLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, RawError>> GetSessionNetworkLogsAsResult(GetSessionNetworkLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetSessionNetworkLogsRequest` | `src/Browserstack/Requests/Sessions/GetSessionNetworkLogsRequest.cs` |

### ListBuildSessions

- **Auth**: `options.BasicAuth`
- **Signature**: `ListBuildSessions(ListBuildSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `BuildId`
- **Returns**: `IReadOnlyList<Session>`
- **Result**: `Task<ApiResult<IReadOnlyList<Session>, RawError>> ListBuildSessionsAsResult(ListBuildSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `ListBuildSessionsRequest` | `src/Browserstack/Requests/Sessions/ListBuildSessionsRequest.cs` |
| `Session` | `src/Browserstack/Models/Session.cs` |

### UpdateSession

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateSession(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`, `Body`
- **Returns**: `Session`
- **Result**: `Task<ApiResult<Session, RawError>> UpdateSessionAsResult(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateSessionRequest` | `src/Browserstack/Requests/Sessions/UpdateSessionRequest.cs` |
| `AutomateSessionsJsonRequest` | `src/Browserstack/Models/AutomateSessionsJsonRequest.cs` |
| `Session` | `src/Browserstack/Models/Session.cs` |

