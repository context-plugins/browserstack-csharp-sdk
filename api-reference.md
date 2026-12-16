# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [BrowserstackClient](src/Browserstack/BrowserstackClient.cs)

## AccessKey

> Source: [AccessKey](src/Browserstack/Api/AccessKey.cs)

<details>
<summary><code>Task&lt;AutomateRecycleKeyJsonResponse&gt; RecycleAccessKey(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a new access key, invalidating the old one.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessKey.RecycleAccessKey();
    // TODO: Handle 'response' of type AutomateRecycleKeyJsonResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessKey.RecycleAccessKeyAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AutomateRecycleKeyJsonResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AutomateRecycleKeyJsonResponse](src/Browserstack/Models/AutomateRecycleKeyJsonResponse.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AutomateRecycleKeyJsonResponse, RawError&gt;&gt; RecycleAccessKeyAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Browsers

> Source: [Browsers](src/Browserstack/Api/Browsers.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Browser&gt;&gt; GetBrowsers(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of operating systems, browsers, and real mobile devices supported by Automate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Browsers.GetBrowsers();
    // TODO: Handle 'response' of type IReadOnlyList<Browser>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Browsers.GetBrowsersAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Browser>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Browser](src/Browserstack/Models/Browser.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Browser&gt;, RawError&gt;&gt; GetBrowsersAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Builds

> Source: [Builds](src/Browserstack/Api/Builds.cs)

<details>
<summary><code>Task&lt;StatusMessage&gt; DeleteBuild(DeleteBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Builds.DeleteBuild(new DeleteBuildRequest { BuildId = "some example string" });
    // TODO: Handle 'response' of type StatusMessage
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Builds.DeleteBuildAsResult(new DeleteBuildRequest { BuildId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StatusMessage
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBuildRequest](src/Browserstack/Requests/Builds/DeleteBuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StatusMessage](src/Browserstack/Models/StatusMessage.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StatusMessage, RawError&gt;&gt; DeleteBuildAsResult(DeleteBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Build&gt;&gt; ListBuilds(ListBuildsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Builds.ListBuilds(new ListBuildsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Build>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Builds.ListBuildsAsResult(new ListBuildsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Build>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBuildsRequest](src/Browserstack/Requests/Builds/ListBuildsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Build](src/Browserstack/Models/Build.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Build&gt;, RawError&gt;&gt; ListBuildsAsResult(ListBuildsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Build&gt; UpdateBuild(UpdateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Builds.UpdateBuild(new UpdateBuildRequest
    {
        BuildId = "some example string",
        Body = new AutomateBuildsJsonRequest(),
    });
    // TODO: Handle 'response' of type Build
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Builds.UpdateBuildAsResult(new UpdateBuildRequest
{
    BuildId = "some example string",
    Body = new AutomateBuildsJsonRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Build
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateBuildRequest](src/Browserstack/Requests/Builds/UpdateBuildRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Build](src/Browserstack/Models/Build.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Build, RawError&gt;&gt; UpdateBuildAsResult(UpdateBuildRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PlanApi

> Source: [PlanApi](src/Browserstack/Api/PlanApi.cs)

<details>
<summary><code>Task&lt;Plan&gt; GetPlan(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details of the current Automate subscription plan including parallel session capacity and current usage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PlanApi.GetPlan();
    // TODO: Handle 'response' of type Plan
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PlanApi.GetPlanAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Plan
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Plan](src/Browserstack/Models/Plan.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Plan, RawError&gt;&gt; GetPlanAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Projects

> Source: [Projects](src/Browserstack/Api/Projects.cs)

<details>
<summary><code>Task&lt;StatusMessage&gt; DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Automate project. The project must be empty of builds and sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.DeleteProject(new DeleteProjectRequest { ProjectId = 1 });
    // TODO: Handle 'response' of type StatusMessage
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.DeleteProjectAsResult(new DeleteProjectRequest { ProjectId = 1 });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StatusMessage
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectRequest](src/Browserstack/Requests/Projects/DeleteProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StatusMessage](src/Browserstack/Models/StatusMessage.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StatusMessage, RawError&gt;&gt; DeleteProjectAsResult(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProjectDetail&gt; GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.GetProject(new GetProjectRequest { ProjectId = 1 });
    // TODO: Handle 'response' of type ProjectDetail
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.GetProjectAsResult(new GetProjectRequest { ProjectId = 1 });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProjectDetail
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProjectRequest](src/Browserstack/Requests/Projects/GetProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProjectDetail](src/Browserstack/Models/ProjectDetail.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProjectDetail, RawError&gt;&gt; GetProjectAsResult(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GetProjectBadgeKey(GetProjectBadgeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.GetProjectBadgeKey(new GetProjectBadgeKeyRequest { ProjectId = 1 });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.GetProjectBadgeKeyAsResult(new GetProjectBadgeKeyRequest { ProjectId = 1 });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProjectBadgeKeyRequest](src/Browserstack/Requests/Projects/GetProjectBadgeKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, RawError&gt;&gt; GetProjectBadgeKeyAsResult(GetProjectBadgeKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Project&gt;&gt; ListProjects(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.ListProjects();
    // TODO: Handle 'response' of type IReadOnlyList<Project>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.ListProjectsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Project>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Project](src/Browserstack/Models/Project.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Project&gt;, RawError&gt;&gt; ListProjectsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Project&gt; UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Projects.UpdateProject(new UpdateProjectRequest
    {
        ProjectId = 1,
        Body = new AutomateProjectsJsonRequest(),
    });
    // TODO: Handle 'response' of type Project
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Projects.UpdateProjectAsResult(new UpdateProjectRequest
{
    ProjectId = 1,
    Body = new AutomateProjectsJsonRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Project
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectRequest](src/Browserstack/Requests/Projects/UpdateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Project](src/Browserstack/Models/Project.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Project, RawError&gt;&gt; UpdateProjectAsResult(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sessions

> Source: [Sessions](src/Browserstack/Api/Sessions.cs)

<details>
<summary><code>Task&lt;StatusMessage&gt; DeleteSession(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.DeleteSession(new DeleteSessionRequest { SessionId = "some example string" });
    // TODO: Handle 'response' of type StatusMessage
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.DeleteSessionAsResult(new DeleteSessionRequest
{
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StatusMessage
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSessionRequest](src/Browserstack/Requests/Sessions/DeleteSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StatusMessage](src/Browserstack/Models/StatusMessage.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StatusMessage, RawError&gt;&gt; DeleteSessionAsResult(DeleteSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Session&gt; GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetSession(new GetSessionRequest { SessionId = "some example string" });
    // TODO: Handle 'response' of type Session
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.GetSessionAsResult(new GetSessionRequest { SessionId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Session
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionRequest](src/Browserstack/Requests/Sessions/GetSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Session](src/Browserstack/Models/Session.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Session, RawError&gt;&gt; GetSessionAsResult(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GetSessionConsoleLogs(GetSessionConsoleLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetSessionConsoleLogs(new GetSessionConsoleLogsRequest
    {
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.GetSessionConsoleLogsAsResult(new GetSessionConsoleLogsRequest
{
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionConsoleLogsRequest](src/Browserstack/Requests/Sessions/GetSessionConsoleLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, RawError&gt;&gt; GetSessionConsoleLogsAsResult(GetSessionConsoleLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; GetSessionLogs(GetSessionLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetSessionLogs(new GetSessionLogsRequest
    {
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.GetSessionLogsAsResult(new GetSessionLogsRequest
{
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionLogsRequest](src/Browserstack/Requests/Sessions/GetSessionLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, RawError&gt;&gt; GetSessionLogsAsResult(GetSessionLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSessionNetworkLogs(GetSessionNetworkLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.GetSessionNetworkLogs(new GetSessionNetworkLogsRequest
    {
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.GetSessionNetworkLogsAsResult(new GetSessionNetworkLogsRequest
{
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSessionNetworkLogsRequest](src/Browserstack/Requests/Sessions/GetSessionNetworkLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, RawError&gt;&gt; GetSessionNetworkLogsAsResult(GetSessionNetworkLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Session&gt;&gt; ListBuildSessions(ListBuildSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.ListBuildSessions(new ListBuildSessionsRequest
    {
        BuildId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Session>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.ListBuildSessionsAsResult(new ListBuildSessionsRequest
{
    BuildId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyList<Session>
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBuildSessionsRequest](src/Browserstack/Requests/Sessions/ListBuildSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Session](src/Browserstack/Models/Session.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyList&lt;Session&gt;, RawError&gt;&gt; ListBuildSessionsAsResult(ListBuildSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Session&gt; UpdateSession(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sessions.UpdateSession(new UpdateSessionRequest
    {
        SessionId = "some example string",
        Body = new AutomateSessionsJsonRequest(),
    });
    // TODO: Handle 'response' of type Session
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sessions.UpdateSessionAsResult(new UpdateSessionRequest
{
    SessionId = "some example string",
    Body = new AutomateSessionsJsonRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Session
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSessionRequest](src/Browserstack/Requests/Sessions/UpdateSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Session](src/Browserstack/Models/Session.cs)</code>

**OnError**: <code>[ApiException](src/Browserstack/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Browserstack/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Session, RawError&gt;&gt; UpdateSessionAsResult(UpdateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

