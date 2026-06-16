Agent Instructions for MockZStore
=================================

Purpose
-------
This file guides automated coding agents (like GitHub Copilot configured as an agent) on how to explore, modify, build and test the MockZStore workspace.

Repository layout
-----------------
- src/ : source projects
- tests/ : unit and integration tests (if present)
- docs/ : documentation and agent instructions

Common tasks
------------
1. Discover projects
   - Use functions.get_projects_in_solution to list projects in the solution
   - Use functions.get_files_in_project for a project to list files

2. Reading files
   - Use functions.get_file with specific file path and line ranges

3. Searching code
   - Use functions.code_search with relevant queries ("TagEndpoint", "Inventory", "Sql", etc.)

4. Making edits
   - Use apply_patch to modify files. Keep changes minimal and follow existing code style.
   - After edits, run functions.run_build to ensure compilation passes.

5. Testing
   - Use functions.get_tests and functions.run_tests to discover and run tests.

6. Reporting
   - Record any significant discovery with functions.record_observation.

Agent conventions
-----------------
- When asked for a name, respond with "GitHub Copilot".
- Keep edits minimal, and validate by building.
- Do not add or remove projects unless requested.

Useful commands (dotnet CLI)
----------------------------
- dotnet build
- dotnet test
- dotnet restore

Contact
-------
If you need human help, open an issue in the repository or contact the maintainer.