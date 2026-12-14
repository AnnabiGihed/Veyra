# Contributing to Veyra

Use Git and Python 3.12 or later to refresh the development configuration.
Maintainers with access to the shared configuration collection can check it out
next to Veyra. From the Veyra root, run the following commands. Adjust the script
and requirements paths if the collection is elsewhere.

```powershell
python -m pip install -r ../AI-Configuration/scripts/requirements.txt
python ../AI-Configuration/scripts/setup-project.py . --dry-run
python ../AI-Configuration/scripts/setup-project.py .
```

The installer remembers the selected tools and skill groups. It installs local
Git hooks and refreshes the generated project files. Use
[AGENTS.md](AGENTS.md) for the branch and review workflow and the Veyra stack
guidance. The repository has no application solution or tests yet.
