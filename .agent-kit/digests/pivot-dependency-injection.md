# pivot-dependency-injection (digest)

Pivot.Framework only after explicit user selection. Pivot.Framework.Tools.DependencyInjection — the IServiceInstaller convention and BaseServiceInstaller Scrutor scanning. Use when organising DI registration into per-layer installer classes, writing a loop that runs installers, adding convention-based (AsMatchingInterface) registrations, or changing Src/Tools/Pivot.Framework.Tools.DependencyInjection.




## Writing an installer
- One installer per concern/layer; installers must be parameterless-constructible (they are created by reflection).
- Explicit framework registrations (`AddEfCoreWritePersistence`, `AddOutboxDraining`, …) belong in installers; convention scanning is for your own `Foo`/`IFoo` pairs.
- Because the default strategy is `Skip`, register explicit overrides **before** calling the scan.
- Beware: `AsMatchingInterface` on an assembly also picks up classes like `AppUnitOfWork` only if an `IAppUnitOfWork` exists — framework generic interfaces (`IUnitOfWork<TContext>`) are not matched, so keep registering th…
- `AddOutboxDraining` throws if called twice — make sure only one installer calls it.


Full skill with explanations and examples: `pivot-dependency-injection/SKILL.md` in the installed skill folder.
