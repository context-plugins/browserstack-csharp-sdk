<!-- Generated file — do not edit; regenerated with the SDK. -->

# Projects — operations

Accessor: `client.Projects` · Source: `src/Browserstack/Api/Projects.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteProject

- **Auth**: `options.BasicAuth`
- **Signature**: `DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Returns**: `StatusMessage`
- **Result**: `Task<ApiResult<StatusMessage, RawError>> DeleteProjectAsResult(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteProjectRequest` | `src/Browserstack/Requests/Projects/DeleteProjectRequest.cs` |
| `StatusMessage` | `src/Browserstack/Models/StatusMessage.cs` |

### GetProject

- **Auth**: `options.BasicAuth`
- **Signature**: `GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Returns**: `ProjectDetail`
- **Result**: `Task<ApiResult<ProjectDetail, RawError>> GetProjectAsResult(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetProjectRequest` | `src/Browserstack/Requests/Projects/GetProjectRequest.cs` |
| `ProjectDetail` | `src/Browserstack/Models/ProjectDetail.cs` |

### GetProjectBadgeKey

- **Auth**: `options.BasicAuth`
- **Signature**: `GetProjectBadgeKey(GetProjectBadgeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, RawError>> GetProjectBadgeKeyAsResult(GetProjectBadgeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetProjectBadgeKeyRequest` | `src/Browserstack/Requests/Projects/GetProjectBadgeKeyRequest.cs` |

### ListProjects

- **Auth**: `options.BasicAuth`
- **Signature**: `ListProjects(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Project>`
- **Result**: `Task<ApiResult<IReadOnlyList<Project>, RawError>> ListProjectsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `Project` | `src/Browserstack/Models/Project.cs` |

### UpdateProject

- **Auth**: `options.BasicAuth`
- **Signature**: `UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProjectId`, `Body`
- **Returns**: `Project`
- **Result**: `Task<ApiResult<Project, RawError>> UpdateProjectAsResult(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `UpdateProjectRequest` | `src/Browserstack/Requests/Projects/UpdateProjectRequest.cs` |
| `AutomateProjectsJsonRequest` | `src/Browserstack/Models/AutomateProjectsJsonRequest.cs` |
| `Project` | `src/Browserstack/Models/Project.cs` |

