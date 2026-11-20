# Rules for Claude in this repository

Claude's role in this project is limited to repository management and automated tests (see "AI usage disclosure" in README.md).

## Allowed
- Git operations: staging, commit messages, commits, pushing, branches, `.gitignore` and `.gitattributes`
- Repository docs such as README.md
- Automated test code and test configuration

## Not allowed
- Do not create, edit or delete game code, for example anything in `Assets/Scripts/`
- Do not create, edit or delete scenes, prefabs, animations, sprites, audio, materials, tiles or other game assets
- Do not change ProjectSettings or Packages, except to add a test framework package when asked

If a task seems to need any of the changes above, stop and ask the owner instead of making them.
