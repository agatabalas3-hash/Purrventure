# Purrventure

Purrventure is a 2D side-scrolling platformer made in Unity. The player character is a cat.

- **Engine:** Unity 6 (6000.0.85f2)
- **Large files:** sprites and audio are stored with Git LFS. Please install it before cloning: `git lfs install`.

## AI usage disclosure

I use [Claude Code](https://claude.com/claude-code), Anthropic's AI coding assistant, in this repository. Its role is limited to two areas.

**Repository management.** Claude sets up git, writes commit messages, makes commits and pushes them.

**Automated tests.** I create the tests together with Claude. Claude drafts test code and test cases, and I review them, change them and decide what is tested and how. The tests are still in progress, and the final decisions about them are mine.

**The game itself is my own work.** I design and write the game code (for example `Assets/Scripts/`), the scenes, prefabs, animations and other game assets. The game design and level design are also mine.

**Learning support.** Alongside the courses I take, I also use Claude as an additional tutor. Claude explains and advises, but it is not responsible for the game code. The code is written and maintained by me.

Commits made through Claude carry a `Co-Authored-By: Claude` line, so Claude shows up as a co-author on GitHub. In most commits, this line means that Claude ran the git operation. It does not mean that Claude wrote the game content in that commit. In commits with tests, it means that the tests were made together, as described above.
