<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scoring — operations

Accessor: `client.Scoring` · Source: `src/Sense6/Api/Scoring.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Score

- **Server group**: `DefaultScribeScoringApi`
- **Auth**: `options.TokenAuth`
- **Signature**: `Score(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ScribeResponse`
- **Error**: `ApiException<ScoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 402, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ScribeResponse` | `src/Sense6/Models/ScribeResponse.cs` |
| `ScoreError` | `src/Sense6/Errors/ScoreError.cs` |
| `ErrorResponseModel` | `src/Sense6/Models/ErrorResponseModel.cs` |

