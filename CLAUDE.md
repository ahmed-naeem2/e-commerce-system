# E-Commerce System

## Git workflow — follow for every change
1. **Branch**: never commit directly to `main`. Create a new branch for each change, named after what the change does: `<type>/<short-description>` (lowercase, kebab-case).
   - `feature/` — new functionality (e.g. `feature/order-tracking`)
   - `fix/` — bug fix (e.g. `fix/cart-total-calculation`)
   - `hotfix/` — urgent fix for production
   - `refactor/` — code restructuring without behavior change
   - `docs/` — documentation only
   - `chore/` — tooling, dependencies, config
   - `test/` — adding or updating tests
2. **Commit**: write a descriptive commit message.
   - Subject line: imperative, specific, under ~72 characters (e.g. `Add order tracking endpoint to OrderController`, not `update` or `fix`).
   - Body: explain what changed and why (the problem it solves).
3. **Pull request**: push the branch and open a PR to `main` with `gh pr create` for every change.
   - Title: clear summary of the change.
   - Description: a Summary (what and why) and a Test plan (how it was verified).
