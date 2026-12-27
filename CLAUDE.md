# Вася в сити

An original game built on the SanAndreasUnity engine. Unity 2020.3.26f1, C#, Built-in Render Pipeline.

## Skills

`.claude/skills` holds the skills of Claude Code Game Studios (MIT, see
`.claude/LICENSE-claude-code-game-studios`). They are a toolbox, not a process:

- Use a skill only when the task needs what it does, or when the person names it.
  Ordinary code changes, fixes and questions need none of them.
- Do not start stages, sprints, epics, stories, design documents or `team-*` runs
  because a skill or a document in `.claude/docs` suggests it.
- The agents in `.claude/agents` are there for the skills that call them.
- `/prototype` and the `web` engine files make browser games. This game is Unity.

## Unity 2020.3

- Before using a Unity API, check that it exists in 2020.3. Limits and the state of
  this project: `docs/engine-reference/unity/VERSION.md`. It wins over the general
  Unity advice in the skills and agents, which is written for Unity 6.
- Do not hand-edit `.unity`, `.prefab` or `.asset` files while the Unity Editor has
  the project open. Never invent a GUID, and commit every `.meta` with its asset.
