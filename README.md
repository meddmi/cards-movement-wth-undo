# Solitaire Undo Prototype

## What I built

I built a cards movement between decks mechanic with undo logic in Unity with:

- three card stacks
- draggable top cards
- drop-to-reassign behavior between stacks
- snap-back when a card is released outside a valid stack
- undo for the last move

The implementation based on the template project structure developed by me early and based on bootstrapper, service locator, factory, and state machine.

Technically, the solution includes:

- a data-oriented `GameModel`
- command-based move/undo flow
- prefab-based card and deck instantiation through `GameFactory` and `AssetsProvider`
- world-space card interaction using `SpriteRenderer`, `Collider2D`, and Unity pointer drag interfaces

## What I would improve with more time

- add move validation rules closer to real Solitaire rules
- support multi-step undo history visualization and redo
- replace runtime positioning constants with serialized layout/config data
- improve feedback: deck highlighting, drop previews, snap/drop animation
- separate interaction/presentation/application logic more cleanly
- add automated tests for command execution and undo behavior
- formalize card definitions instead of hardcoded sample setup

## Which parts were ai-assisted, and how I prompted/used

I used AI assistance as an implementation and refactoring partner.

I used it to:

- review the existing architecture and propose an implementation plan
- implement the initial undo prototype
- refactor the solution to use the command pattern
- move business logic out of `GameModel`
- change presentation from UI/canvas-driven cards to world-space `SpriteRenderer` cards
- move runtime object creation to prefab instantiation via `GameFactory` and `AssetsProvider`
- generate and refine this README

My prompts were iterative and concrete. I steered the work by giving direct architecture and design corrections.

I treated the assistant as a coding tool, then reviewed and redirected the design as the implementation evolved.
