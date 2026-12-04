<!-- Generated file — do not edit; regenerated with the SDK. -->

# Enrichment — operations

Accessor: `client.Enrichment` · Source: `src/Sense6/Api/Enrichment.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompanyFirmographics

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.ApiKey`
- **Signature**: `CompanyFirmographics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScribeEnrichmentResponse`
- **Error**: `ApiException<CompanyFirmographicsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScribeEnrichmentResponse` | `src/Sense6/Models/ScribeEnrichmentResponse.cs` |
| `CompanyFirmographicsError` | `src/Sense6/Errors/CompanyFirmographicsError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

### EnrichPeople

- **Server group**: `Default6SenseEnrichmentApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `EnrichPeople(EnrichPeopleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `EnrichmentResponse`
- **Error**: `ApiException<EnrichPeopleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnrichPeopleRequest` | `src/Sense6/Requests/Enrichment/EnrichPeopleRequest.cs` |
| `EnrichmentRequest` | `src/Sense6/Models/EnrichmentRequest.cs` |
| `EnrichmentResponse` | `src/Sense6/Models/EnrichmentResponse.cs` |
| `EnrichPeopleError` | `src/Sense6/Errors/EnrichPeopleError.cs` |

