<!-- Generated file — do not edit; regenerated with the SDK. -->

# CompanyApi — operations

Accessor: `client.CompanyApi` · Source: `src/Sense6/Api/CompanyApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAccountsList

- **Auth**: `options.ApiKey`
- **Signature**: `GetAccountsList(GetAccountsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Returns**: `SegmentAccountsResponse`
- **Error**: `ApiException<GetAccountsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountsListRequest` | `src/Sense6/Requests/CompanyApi/GetAccountsListRequest.cs` |
| `SegmentAccountsResponse` | `src/Sense6/Models/SegmentAccountsResponse.cs` |
| `GetAccountsListError` | `src/Sense6/Errors/GetAccountsListError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetAccountsList1

- **Auth**: `options.ApiKey`
- **Signature**: `GetAccountsList1(GetAccountsList1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SegmentId`
- **Returns**: `SegmentAccountsResponse`
- **Error**: `ApiException<GetAccountsList1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountsList1Request` | `src/Sense6/Requests/CompanyApi/GetAccountsList1Request.cs` |
| `SegmentAccountsResponse` | `src/Sense6/Models/SegmentAccountsResponse.cs` |
| `GetAccountsList1Error` | `src/Sense6/Errors/GetAccountsList1Error.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetCompanyDetails

- **Auth**: `options.TokenAuth`
- **Signature**: `GetCompanyDetails(GetCompanyDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ip`
- **Query params (wire ← C#)**: `ip` ← `Ip`
- **Returns**: `CompanyDetailsResponse`
- **Error**: `ApiException<GetCompanyDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCompanyDetailsRequest` | `src/Sense6/Requests/CompanyApi/GetCompanyDetailsRequest.cs` |
| `CompanyDetailsResponse` | `src/Sense6/Models/CompanyDetailsResponse.cs` |
| `GetCompanyDetailsError` | `src/Sense6/Errors/GetCompanyDetailsError.cs` |

### GetProductsList

- **Auth**: `options.ApiKey`
- **Signature**: `GetProductsList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ProductResponse`
- **Error**: `ApiException<GetProductsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProductResponse` | `src/Sense6/Models/ProductResponse.cs` |
| `GetProductsListError` | `src/Sense6/Errors/GetProductsListError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetSegments

- **Auth**: `options.ApiKey`
- **Signature**: `GetSegments(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `OrgToSegmentsResponse`
- **Error**: `ApiException<GetSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrgToSegmentsResponse` | `src/Sense6/Models/OrgToSegmentsResponse.cs` |
| `GetSegmentsError` | `src/Sense6/Errors/GetSegmentsError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetSegments1

- **Auth**: `options.ApiKey`
- **Signature**: `GetSegments1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `OrgToSegmentsResponse`
- **Error**: `ApiException<GetSegments1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OrgToSegmentsResponse` | `src/Sense6/Models/OrgToSegmentsResponse.cs` |
| `GetSegments1Error` | `src/Sense6/Errors/GetSegments1Error.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### ValidateSegment

- **Auth**: `options.ApiKey`
- **Signature**: `ValidateSegment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ValidateSegmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateSegmentError` | `src/Sense6/Errors/ValidateSegmentError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

