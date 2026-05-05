# mbox2eml

CLI tool for converting a single `mbox` file into individual `.eml` files.

## Local CLI usage

Run from the repository root:

```sh
dotnet run --project src/mbox2eml -- --input "C:\mail\inbox.mbox" --output "C:\mail\out"
```

Arguments:

- `--input` / `-i`: source `mbox` file path (single mailbox file)
- `--output` / `-o`: output folder where `.eml` files are written
- `--recreate-label-folders`: when `X-Gmail-Labels` exists, recreate those folders under output and place message files there (default: `true`)

When no `X-Gmail-Labels` header exists, messages are written directly to the output root.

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
