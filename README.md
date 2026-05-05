# mbox2eml

CLI tool for converting a single `mbox` file into individual `.eml` files.

## Features

- Convert one input `mbox` file into separate `.eml` files.
- Recreate folder structure from `X-Gmail-Labels` header values.
- Progress logging during conversion.
- Runs without `appsettings.json` (uses built-in defaults).

## Run locally

Run from the repository root:

```sh
dotnet run --project src/mbox2eml -- --input "C:\mail\inbox.mbox" --output "C:\mail\out"
```

Arguments:

- `--input` / `-i`: source `mbox` file path (single mailbox file)
- `--output` / `-o`: output folder where `.eml` files are written
- `--gmail-folders` / `-g`: recreate folders from `X-Gmail-Labels` (default: `true`)
- `--recreate-label-folders`: legacy alias for `--gmail-folders`

When no `X-Gmail-Labels` header exists, messages are written directly to the output root.

## Logging and configuration

- The app logs conversion start, periodic progress, and completion.
- Default progress interval is every `100` messages.
- `appsettings.json` is optional; the app starts even when the file is missing.
- Optional config values under `mbox2eml`:
  - `FileNamePadding` (default `6`)
  - `ProgressLogInterval` (default `100`)

## Publish single-file executable

From repository root:

```cmd
publish.cmd
```

Output:

- `artifacts\publish\win-x64\mbox2eml.exe`

The publish profile is configured for:

- single-file
- trimmed (`partial`)
- self-contained (`win-x64`)

## Docker guide

This project includes a **Dockerfile** to build and run the application in a container.

## Build and Run Instructions

1. Open a terminal and change to the folder containing this `README.md`.
2. Build the Docker image (remove `wsl` if you are already on Linux or macOS):

   ```sh
   wsl docker build -t mbox2eml .
   ```

3. Run the container:

   ```sh
   wsl docker run -it --rm mbox2eml --input /data/inbox.mbox --output /data/out
   ```

---

Created from [JandaBox](https://github.com/Jandini/JandaBox)

