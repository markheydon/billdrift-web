# Security

## Reporting a vulnerability

Please report security issues privately via [GitHub Security Advisories](https://github.com/markheydon/catalog-core/security/advisories/new) for this repository. Do not open a public issue for exploit details.

## Secrets

Do not commit Stripe API keys, connection strings, customer identifiers, or other secrets. Use environment variables, user secrets locally, or [Solo Dev Vault](https://github.com/markheydon/solo-dev-vault) with `solo-vault.json` and `sv run` in development (see Dev Container feature in [`.devcontainer/devcontainer.json`](.devcontainer/devcontainer.json)).

## Scope

CatalogCore handles financial reconciliation data. Treat uploaded supplier files and Stripe credentials as sensitive in all environments.