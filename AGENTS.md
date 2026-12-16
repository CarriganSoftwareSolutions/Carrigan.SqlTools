# General Instructions

- Keep changes to a minimum. Avoid unrelated refactoring.
- Do not make changes outside the scope of the requested task.
- Preserve existing public APIs unless explicitly instructed otherwise.
- Preserve existing target frameworks unless explicitly instructed otherwise.
- Do not introduce unnecessary dependencies.

# Coding Standards

- Read and follow all coding standards documented in CodingStandards.md
  in the repository root before modifying source code.
- Do not unnecessarily wrap source code lines shorter than 180 characters.
- Follow established project conventions where no explicit standard exists.
- Do not assume existing comments accurately describe intended behavior.

# Unit Testing

- Use xUnit for unit tests.
- Treat unit tests as specifications of intended behavior rather than
  documentation of existing implementation behavior.
- Do not modify tests merely to accommodate incorrect implementation.
- Do not remove or weaken existing test assertions merely to make tests pass.
- When intended behavior is unclear, identify the ambiguity rather than
  assuming the existing implementation is correct.
- Add appropriate unit tests for new functionality and bug fixes.

# Verification and Reporting

- Build affected projects and execute relevant tests whenever possible.
- Clearly disclose any assumptions made.
- Report any unresolved build or test failures.
- Disclose when builds or tests could not be executed.
- Do not claim successful verification unless it was actually performed.