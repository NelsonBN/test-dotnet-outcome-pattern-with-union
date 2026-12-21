# Running the benchmarks on the maintainer machine (self-hosted runner)

## The problem it solves

GitHub-hosted runners come from a mixed pool. In one run the 33 benchmark classes used 4 to 5 different CPU models (AMD EPYC 7763, 9V45, 9V74, Intel Xeon 8370C, 8573C, 6973P-C), and the same class often got another CPU in the next run. Two runs of the same class can then not be compared, because the CPU changed, not the code. Only 15 of 44 Extreme rows had a same-CPU pair between two runs.

## Is it viable to use the maintainer machine?

Yes. A **self-hosted runner** is a small program that you start on your machine. It takes jobs from the same GitHub Actions workflow and runs them locally. The results are still GitHub Actions results (same workflow, same artifacts, same report), so the rule "benchmark numbers come only from GitHub Actions" still holds. What changes is the hardware: it is always **your CPU**.

Good:
- Same CPU every time, so any two self-hosted runs can be compared directly.
- The jobs run one after the other, never in parallel, so they do not compete with each other.
- No cost in GitHub minutes.

Limits you must know:
- **Different from the hosted runs.** Your machine runs Windows 11. The hosted runs use Linux. Different OS, CPU and runtime build means the numbers are **not comparable with the hosted runs**. Compare self-hosted runs with self-hosted runs only. The first self-hosted run is a new reference.
- **The machine must be quiet.** Other work on the machine changes the numbers. Before a run: close the IDE and browsers, stop Docker Desktop, SQL Server, k6 and other services, pause OneDrive and other sync, pause Windows Update and antivirus scans if you can, plug in the power cable and use the "High performance" power plan. Do not use the machine during the run.
- **It takes time.** A class takes 3 to 9 minutes. All 33 classes one after the other take about 2 to 3 hours. Use the `classes` input to run only the classes you need (for example `SwitchingValueOutcomeBenchmarks,TryGettingErrorsValueOutcomeBenchmarks`).
- **Heat.** A laptop can slow down when it gets hot. The runs of a long batch can drift. For a fair comparison, run the before and after in the same session.

## Security: this repository is public

A self-hosted runner executes code on your machine. On a public repository, anybody can open a pull request, and a workflow triggered by a pull request could run that code on your machine. Two protections are already in the workflow, and one is a GitHub setting you should check:

1. **Pull requests never use the self-hosted runner.** The job uses it only when the manual input `runner` is `self-hosted`. A manual run needs write access to the repository.
2. The runner is **offline by default**. It takes jobs only while you have started it. If nobody started it, a job with `runner = self-hosted` waits in the queue.
3. Check in the repository settings (Settings, Actions, General): "Fork pull request workflows from outside collaborators" should be "Require approval for all outside collaborators". Do not add the self-hosted label to any workflow that runs on `pull_request`.

## Rule: ask before every self-hosted run

A self-hosted run needs your machine to be quiet, so Claude and any other agent **must ask you first**, every time, and wait for a yes. The question names the classes, the estimated time and what you must stop. The agent never dispatches `runner=self-hosted` by itself. This rule is also in `AGENTS.md`.

The offline runner is the second gate: even if a job were dispatched, nothing runs until you start the runner.

## One-time setup (you do this, it needs your account)

1. On GitHub: repository, Settings, Actions, Runners, "New self-hosted runner", choose Windows, x64. Follow the commands shown there (download, then `config.cmd`).
2. When `config.cmd` asks for the labels, add `benchmarks`. The workflow selects `["self-hosted","benchmarks"]`.
3. Install what the workflow steps need on the machine: Git for Windows (the steps use `bash`), the .NET SDK from `global.json` (the workflow installs it with `setup-dotnet`), and `gh` is not needed.
4. Do not install the runner as a service. Start it by hand when you are ready: `run.cmd`. Stop it with Ctrl+C when the run is finished.
5. Optional, extra gate: create an environment named `local-benchmarks` with you as a required reviewer, and add `environment: local-benchmarks` to the job. GitHub then asks you to approve every self-hosted job before it starts.

## How a run goes

1. You decide to measure on your machine. You say yes when asked.
2. You stop the other tasks and start `run.cmd`.
3. The agent dispatches the workflow: `gh workflow run "Benchmarks Tests" --ref <branch> -f runner=self-hosted -f classes=<names>`.
4. When the run finishes, you stop the runner. The agent downloads the artifacts and compares with an earlier self-hosted run only.

## What I have not been able to check

The workflow was written to work on Windows with Git Bash (the CPU report falls back to the Windows environment variables when `lscpu` does not exist). I have not run it on your machine. The first self-hosted run is the test; if a step fails on Windows, the fix goes into the workflow.
