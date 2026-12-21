# CI/CD Training with Azure DevOps

A hands-on course that takes a small .NET 10 API from "runs on my machine" to
"built, tested and deployed automatically".

## Course outline

| Lesson | Topic | Status |
|--------|-------|--------|
| 1 | Project skeleton, tests, Git basics | Done |
| 2 | First CI workflow (`.github/workflows/ci.yml`): restore, build, test | In progress |
| 3 | Build a Docker image and publish it to GitHub Container Registry | In progress |
| 4 | Environments, approvals, variable groups, Key Vault | Planned |
| 5 | Templates, PR validation, branch policies | Planned |
| 6 | Infrastructure as Code with Bicep | Planned |

## Lesson 1: Run it locally

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download), Git.

```bash
# from the CICD folder
dotnet restore MyApi.sln
dotnet build MyApi.sln -c Release
dotnet test MyApi.sln -c Release
dotnet run --project src/MyApi
```

Then open `http://localhost:<port>/health` or `/api/greetings/George`.

Git:

```bash
git init
git add .
git commit -m "Lesson 1: API skeleton and tests"
```

Check that the tests pass before moving on. The CI workflow runs exactly these commands.

## Why this structure?

- `src/MyApi` is the application.
- `tests/MyApi.Tests` is the test project. The pipeline runs it on every push.
- `MyApi.sln` lets one command build and test everything.
- `.gitignore` keeps build output out of Git.

## Lesson 3: Build and publish a container image

The `publish-image` job builds the `Dockerfile` and pushes it to GitHub Container Registry (`ghcr.io`) after the tests pass on `main`.

Test the image locally:

```bash
docker build -t cicd-api .
docker run --rm -p 8080:8080 cicd-api
```

Then open `http://localhost:8080/health`.
