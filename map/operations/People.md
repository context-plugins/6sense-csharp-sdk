<!-- Generated file — do not edit; regenerated with the SDK. -->

# People — operations

Accessor: `client.People` · Source: `src/Sense6/Api/People.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEnrichment

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.ApiKey`
- **Signature**: `GetEnrichment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScribeEnrichmentResponse`
- **Error**: `ApiException<GetEnrichmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScribeEnrichmentResponse` | `src/Sense6/Models/ScribeEnrichmentResponse.cs` |
| `GetEnrichmentError` | `src/Sense6/Errors/GetEnrichmentError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetScore

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.ApiKey`
- **Signature**: `GetScore(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScribeScoreResponse`
- **Error**: `ApiException<GetScoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScribeScoreResponse` | `src/Sense6/Models/ScribeScoreResponse.cs` |
| `GetScoreError` | `src/Sense6/Errors/GetScoreError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetScoreAndEnrichment

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.ApiKey`
- **Signature**: `GetScoreAndEnrichment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScribeResponse`
- **Error**: `ApiException<GetScoreAndEnrichmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScribeResponse` | `src/Sense6/Models/ScribeResponse.cs` |
| `GetScoreAndEnrichmentError` | `src/Sense6/Errors/GetScoreAndEnrichmentError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### GetSearchDictionary

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `GetSearchDictionary(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

### ScoreV2

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.ApiKey`
- **Signature**: `ScoreV2(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScribeResponse`
- **Error**: `ApiException<ScoreV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScribeResponse` | `src/Sense6/Models/ScribeResponse.cs` |
| `ScoreV2Error` | `src/Sense6/Errors/ScoreV2Error.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### SearchPeople

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `SearchPeople(SearchPeopleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PeopleSearchResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `SearchPeopleRequest` | `src/Sense6/Requests/People/SearchPeopleRequest.cs` |
| `PeopleSearchRequest` | `src/Sense6/Models/PeopleSearchRequest.cs` |
| `PeopleSearchResponse` | `src/Sense6/Models/PeopleSearchResponse.cs` |

