# NGame.Contracts

The stable contracts that NGame, its plugins, its tooling and the NGame editor
agree on.

Everything here is deliberately small and boring: the marker types and attributes
that identify an asset or a component, the names and shapes that appear in asset
files, the transform composition those files describe, and the hook through which
an assembly hands over its JSON serialization metadata.

Nothing in this package references the engine, so a tool can depend on it alone
and still understand a project built against a different NGame version.
