Repository Structure - MockZStore
=================================

High-level layout:

- src/
  - Modules/
	- Inventory/
	  - MockZStore.Modules.Inventory.*
  - API/
- tests/

Notes
-----
- Projects target .NET 10
- Follow folder names and namespaces when editing files

Recommended workflow for agents
--------------------------------
1. Start with functions.get_projects_in_solution to enumerate projects.
2. For a target project, call functions.get_files_in_project to list files.
3. Use functions.get_file to read files you will modify.
4. Apply minimal changes via apply_patch and run build.

Common file locations
- Endpoint definitions: src/Modules/**/Endpoints
- Domain models: src/Modules/**/Domain
- Data access: src/Modules/**/Data

Testing
-------
- Use dotnet test or functions.run_tests to execute test suites.