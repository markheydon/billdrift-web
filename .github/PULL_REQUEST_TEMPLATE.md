## Summary

Describe what changed and why.

## Type of Change

- [ ] Documentation
- [ ] Workflow or automation
- [ ] Script update
- [ ] Agent skill or Cursor rule update
- [ ] Product code
- [ ] Other

## Checklist

- [ ] I reviewed related docs and updated them where needed
- [ ] I kept changes scoped and avoided unrelated edits
- [ ] I preserved label strategy alignment with [plan/LABEL_STRATEGY.md](plan/LABEL_STRATEGY.md)
- [ ] `bash scripts/verify-no-em-dash.sh` passes (or I deleted `.github/workflows/no-em-dash.yml` if this repo does not use that rule)
- [ ] `dotnet format BillDrift.slnx --verify-no-changes` passes (or I ran `dotnet format` and committed the result)
- [ ] `dotnet restore` → `build` → `test --no-build` passes for `BillDrift.slnx` (Azurite running if integration tests apply)
- [ ] I did not commit API keys or live account identifiers
- [ ] PR title and labels follow [plan/PULL_REQUEST_POLICY.md](plan/PULL_REQUEST_POLICY.md)

## Related Issues

Link related issues here (e.g. Closes #123)
