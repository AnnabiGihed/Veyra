# pivot-readstore-mongodb (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Infrastructure.ReadStore.MongoDB — MongoDB-backed IReadModelRepository/IReadModelStore for CQRS read models. Use when storing projections/read models in MongoDB, registering AddMongoReadModelStore, writing ReadModelSpecifications that run on Mongo, mapping read-model Ids/BSON, or changing Src/Infrastructure/Pivot.Framework.Infrastructure.ReadStore.MongoDB.



## Collections and documents
- Collection name = `typeof(TReadModel).Name` (e.g. `OrderSummary`).
- Filter by id uses `Builders<T>.Filter.Eq(x => x.Id, id)` — make `Id` the BSON `_id`: a property named `Id` maps to `_id` by driver convention.
- `ReadModel<TId>` has a `protected set` on `Id`; whether the driver's auto class map populates it depends on the mapping conventions in use — verify with a round-trip, or simply implement `IReadModel<TId>` with `public`…
- Create indexes yourself (e.g. an `IHostedService` calling `collection.Indexes.CreateOneAsync`) — the framework creates none.

## Behaviour
| Method | Mongo operation |
|---|---|
| `GetByIdAsync(id)` | `Find(_id == id).FirstOrDefault` |
| `GetAllAsync(predicate?)` | `Find(predicate or Empty)` → list (unbounded — use specs for paging) |
| `ExistsAsync(predicate)` | `Find(predicate).Any` |
| `CountAsync(null)` | `EstimatedDocumentCountAsync` (metadata-based, approximate) |
| `CountAsync(predicate)` | `CountDocumentsAsync` (clamped to `int.MaxValue`) |
| `ListAsync(spec)` | LINQ over `AsQueryable()` via `MongoReadModelSpecificationEvaluator` |
| `UpsertAsync(model)` | `ReplaceOneAsync(_id, model, IsUpsert = true)` — whole-document replace, last write wins |
| `DeleteAsync(id)` | `DeleteOneAsync(_id)` |


Full skill with explanations and examples: `pivot-readstore-mongodb/SKILL.md` in the installed skill folder.
