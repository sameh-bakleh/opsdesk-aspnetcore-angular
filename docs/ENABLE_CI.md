# Enable GitHub Actions CI

The workflow file is stored here because initial repository publishing requires the `workflow` OAuth scope.

To enable CI on GitHub:

```bash
mkdir -p .github/workflows
cp docs/github-actions-ci.yml .github/workflows/ci.yml
git add .github/workflows/ci.yml
git commit -m "ci: enable GitHub Actions workflow"
git push
```

Or run `gh auth refresh -s workflow` and push the workflow file from your local clone.
