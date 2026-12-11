#!/usr/bin/env bash
# Starts llama.cpp's OpenAI-compatible server for the ERP assistant.
# Light and fast: 4-bit weights, 2048 context, 2 threads per core capped at 4, no mmap tricks.
set -euo pipefail
MODEL=${MODEL:-./models/qwen2.5-1.5b-instruct-q4_k_m.gguf}
PORT=${PORT:-8081}

llama-server \
  --model "$MODEL" \
  --host 0.0.0.0 --port "$PORT" \
  --ctx-size 2048 \
  --threads "${THREADS:-4}" \
  --batch-size 256 \
  --parallel 1 \
  --no-warmup \
  --jinja
