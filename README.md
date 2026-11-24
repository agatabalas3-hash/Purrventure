# Purrventure

A 2D side-scrolling platformer made in Unity, with a cat as the player character.

- **Engine:** Unity 6 (6000.0.85f2)
- **Large files:** sprites and audio are stored with Git LFS. Install it before cloning: `git lfs install`.

## AI usage disclosure

I use [Claude Code](https://claude.com/claude-code), Anthropic's AI coding assistant, for this repository. Its role is limited to:

- **Repository management:** setting up git, writing commit messages, making commits and pushing.
- **Automated tests:** writing and maintaining test code (planned).

Claude has **no part in the game itself**. I design and write all of these myself:

- game code (for example `Assets/Scripts/`)
- scenes, prefabs, animations and other game assets
- game design and level design

Commits made through Claude carry a `Co-Authored-By: Claude` line, which is why Claude shows up as a co-author on GitHub. That line means Claude ran the git operation. It does not mean Claude wrote the game content in that commit.
